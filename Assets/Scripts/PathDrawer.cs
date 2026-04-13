using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// PathDrawer – Xử lý input vẽ đường từ người chơi.
/// Gắn vào: GameObject "PathDrawer" trong Scene.
/// Requires: LineRenderer, EdgeCollider2D
/// </summary>
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(EdgeCollider2D))]
public class PathDrawer : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────
    [Header("Drawing Settings")]
    public float minPointDistance = 0.01f;
    public float maxPathLength    = 500f;

    [Header("Visual")]
    public float lineWidth    = 0.12f;
    public Color colorValid   = new Color(0.2f, 0.8f, 1f, 1f);
    public Color colorInvalid = new Color(1f, 0.25f, 0.25f, 1f);

    [Header("Draw Zone (vùng cho phép bắt đầu vẽ)")]
    [Tooltip("Tỉ lệ chiều cao màn hình tính từ dưới lên. 0.2 = 1/5 màn hình, 0.25 = 1/4, 0.5 = nửa màn hình.")]
    [Range(0.05f, 1f)]
    public float drawZoneHeightRatio = 0.2f;

    [Header("Obstacle Layer")]
    public LayerMask obstacleLayer;

    [Header("Debug")]
    public bool debugLog = true;

    // ── Runtime ───────────────────────────────────────────────────────────────
    private LineRenderer   _lr;
    private EdgeCollider2D _edge;
    private List<Vector3>  _worldPoints = new List<Vector3>();
    private List<Vector2>  _edgePoints  = new List<Vector2>();

    private bool  _isDrawing     = false;
    private float _currentLength = 0f;
    private bool  _pathBlocked   = false;

    // FIX: tách biệt flag UI cho mouse vs touch
    private bool _mouseStartedOnUI = false;

    private PlayArea _playArea;
    private bool     _boundsValid = false;
    private Bounds   _playBounds;

    // ── Properties ────────────────────────────────────────────────────────────
    public List<Vector3> Points      => _worldPoints;
    public bool          IsPathValid => _worldPoints.Count >= 2 && !_pathBlocked;

    // ── Unity ─────────────────────────────────────────────────────────────────
    void Awake()
    {
        _lr   = GetComponent<LineRenderer>();
        _edge = GetComponent<EdgeCollider2D>();

        _lr.startWidth    = lineWidth;
        _lr.endWidth      = lineWidth;
        _lr.positionCount = 0;
        _lr.useWorldSpace = true;
        _lr.sortingOrder  = 10;
        SetLineColor(colorValid);

        _edge.isTrigger = false;
        _edge.enabled   = false;
    }

    void Start()
    {
        FindPlayArea();
    }

    void Update()
    {
        HandleInput();
    }

    // ── Input ─────────────────────────────────────────────────────────────────
    void HandleInput()
    {
        if (GameManager.Instance != null)
        {
            var state = GameManager.Instance.State;
            if (state == GameManager.GameState.Running ||
                state == GameManager.GameState.Win     ||
                state == GameManager.GameState.Lose)
            {
                _isDrawing = false;
                return;
            }
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            _mouseStartedOnUI = EventSystem.current != null
                                && EventSystem.current.IsPointerOverGameObject();
            if (_mouseStartedOnUI) return;

            Vector3 wp = ScreenToWorld(Input.mousePosition);
            BeginDraw(wp);
            return;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (_mouseStartedOnUI) { _mouseStartedOnUI = false; return; }
            if (_isDrawing) EndDraw();
            return;
        }

        if (Input.GetMouseButton(0) && _isDrawing && !_mouseStartedOnUI)
            ContinueDraw(ScreenToWorld(Input.mousePosition));
#else
        // FIX: Dùng vòng lặp để handle đúng multi-touch nếu cần,
        // và thêm EventSystem check giống mouse
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            
            switch (t.phase)
            {
                case TouchPhase.Began:
                    // FIX: Check UI trước khi bắt đầu vẽ (giống mouse)
                    bool onUI = EventSystem.current != null
                                && EventSystem.current.IsPointerOverGameObject(t.fingerId);
                    if (onUI) break;
                    
                    BeginDraw(ScreenToWorld(t.position));
                    break;

                // FIX: Chỉ gọi ContinueDraw khi đang thực sự vẽ (_isDrawing guard)
                // Stationary bị loại bỏ vì không ổn định trên nhiều thiết bị
                case TouchPhase.Moved:
                    if (_isDrawing)
                        ContinueDraw(ScreenToWorld(t.position));
                    break;
                    
                case TouchPhase.Stationary:
                    // FIX: Stationary giữ nguyên điểm, không cần gọi ContinueDraw
                    // (minPointDistance sẽ lọc nếu thực sự muốn gọi)
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (_isDrawing) EndDraw();
                    break;
            }
        }
#endif
    }

    // ── Core ──────────────────────────────────────────────────────────────────

    void BeginDraw(Vector3 worldPos)
    {
        if (!_boundsValid) FindPlayArea();

        // Check vùng PlayArea
        if (_boundsValid && !IsInside(worldPos))
        {
            if (debugLog) Debug.Log("[PathDrawer] BeginDraw blocked: ngoài PlayArea");
            return;
        }

        // CHECK DRAW ZONE
        if (!IsInsideDrawZone(worldPos))
        {
            if (debugLog) Debug.Log($"[PathDrawer] BeginDraw blocked: ngoài DrawZone (cần chạm vùng dưới {drawZoneHeightRatio * 100:F0}% màn hình)");
            return;
        }

        _worldPoints.Clear();
        _edgePoints.Clear();
        _lr.positionCount = 0;
        _edge.enabled     = false;
        _currentLength    = 0f;
        _pathBlocked      = false;
        _isDrawing        = true;

        AddPoint(worldPos);
        if (debugLog) Debug.Log($"[PathDrawer] BeginDraw OK ✓ at ({worldPos.x:F2}, {worldPos.y:F2})");
    }

    /// <summary>
    /// Kiểm tra xem worldPos có nằm trong vùng draw zone không.
    /// Draw zone = toàn bộ chiều ngang, phần dưới của PlayArea theo tỉ lệ drawZoneHeightRatio.
    /// </summary>
    bool IsInsideDrawZone(Vector3 worldPos)
    {
        if (Camera.main == null) return true;

        float worldHalfH = Camera.main.orthographicSize;
        float worldFullH = worldHalfH * 2f;
        float camBottomY = Camera.main.transform.position.y - worldHalfH;
        float drawZoneTopY = camBottomY + worldFullH * drawZoneHeightRatio;

        bool inside = worldPos.y >= camBottomY && worldPos.y <= drawZoneTopY;

        if (debugLog)
            Debug.Log($"[PathDrawer] DrawZone Y: [{camBottomY:F2} → {drawZoneTopY:F2}] | touch Y={worldPos.y:F2} | inside={inside}");

        return inside;
    }

    void ContinueDraw(Vector3 worldPos)
    {
        if (!_isDrawing) return;

        if (_boundsValid) worldPos = ClampToBounds(worldPos);
        worldPos.z = 0f;

        if (_worldPoints.Count == 0) { AddPoint(worldPos); return; }

        Vector3 last = _worldPoints[_worldPoints.Count - 1];
        float dist   = Vector3.Distance(last, worldPos);

        if (dist < minPointDistance) return;

        if (_currentLength + dist > maxPathLength)
        {
            SetLineColor(colorInvalid);
            return;
        }

        if (obstacleLayer != 0 && IsBlockedByObstacle(last, worldPos))
        {
            _pathBlocked = true;
            SetLineColor(colorInvalid);
        }
        else
        {
            _pathBlocked = false;
            SetLineColor(colorValid);
        }

        _currentLength += dist;
        AddPoint(worldPos);
    }

    public void EndDraw()
    {
        if (!_isDrawing)
        {
            if (debugLog) Debug.Log("[PathDrawer] EndDraw skipped: không đang vẽ");
            return;
        }
        _isDrawing = false;

        if (_edgePoints.Count >= 2)
        {
            _edge.SetPoints(_edgePoints);
            _edge.enabled = true;
        }

        // Ép điểm đầu = StartPoint
        LevelData ld = FindObjectOfType<LevelData>();
        if (ld != null && ld.startPoint != null && _worldPoints.Count > 0)
        {
            _worldPoints[0] = ld.startPoint.position;
            if (debugLog) Debug.Log("[PathDrawer] Force first point = StartPoint");
        }

        SetLineColor(IsPathValid ? colorValid : colorInvalid);

        if (IsPathValid)
            GameManager.Instance?.NotifyDrawingEnd();

        if (debugLog) Debug.Log($"[PathDrawer] EndDraw DONE — points={_worldPoints.Count}, valid={IsPathValid}");
    }

    // ── Public ────────────────────────────────────────────────────────────────

    public void ClearPath()
    {
        _worldPoints.Clear();
        _edgePoints.Clear();
        _lr.positionCount = 0;
        _edge.enabled     = false;
        _currentLength    = 0f;
        _pathBlocked      = false;
        _isDrawing        = false;
        SetLineColor(colorValid);
    }

    public void RefreshPlayArea() => FindPlayArea();

    // ── Private ───────────────────────────────────────────────────────────────

    void AddPoint(Vector3 pos)
    {
        pos.z = 0f;
        _worldPoints.Add(pos);
        _edgePoints.Add(new Vector2(pos.x, pos.y));
        _lr.positionCount = _worldPoints.Count;
        _lr.SetPosition(_worldPoints.Count - 1, pos);
    }

    void SetLineColor(Color c) { _lr.startColor = c; _lr.endColor = c; }

    Vector3 ScreenToWorld(Vector2 screenPos)
    {
        if (Camera.main == null) return Vector3.zero;
        float depth = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 wp  = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        wp.z = 0f;
        return wp;
    }

    bool IsInside(Vector3 pos)
    {
        if (!_boundsValid) return true;
        return pos.x >= _playBounds.min.x && pos.x <= _playBounds.max.x &&
               pos.y >= _playBounds.min.y && pos.y <= _playBounds.max.y;
    }

    Vector3 ClampToBounds(Vector3 pos)
    {
        pos.x = Mathf.Clamp(pos.x, _playBounds.min.x, _playBounds.max.x);
        pos.y = Mathf.Clamp(pos.y, _playBounds.min.y, _playBounds.max.y);
        return pos;
    }

    bool IsBlockedByObstacle(Vector3 from, Vector3 to)
    {
        Vector2 dir = (Vector2)(to - from);
        RaycastHit2D hit = Physics2D.Raycast(from, dir.normalized, dir.magnitude, obstacleLayer);
        return hit.collider != null;
    }

    void FindPlayArea()
    {
        _playArea    = FindObjectOfType<PlayArea>();
        _boundsValid = _playArea != null;

        if (_boundsValid)
        {
            _playBounds = _playArea.GetBounds();
            if (debugLog) Debug.Log($"[PathDrawer] PlayArea OK → center={_playBounds.center} size={_playBounds.size}");
        }
        else
        {
            if (debugLog) Debug.Log("[PathDrawer] Không tìm thấy PlayArea → vẽ tự do.");
        }

        if (debugLog && Camera.main != null)
        {
            float worldH = Camera.main.orthographicSize * 2f;
            float worldW = worldH * Camera.main.aspect;
            Debug.Log($"[PathDrawer] Camera world size = {worldW:F4} x {worldH:F4} units.");
        }
    }
}