using UnityEngine;

/// <summary>
/// PlayArea – Định nghĩa vùng hợp lệ để người chơi vẽ đường.
///
/// Gắn vào: GameObject "PlayArea" bên trong mỗi Level prefab.
/// Requires: BoxCollider2D (để PathDrawer raycast + clamp)
///
/// Tự động:
///   - Vẽ border bằng LineRenderer (4 cạnh rectangle)
///   - Điều chỉnh kích thước theo Camera nếu bật autoFitCamera
///   - Tag "Boundary" tự set trong Awake
///
/// Cách dùng:
///   Kéo component này vào LevelData.playArea (field BoxCollider2D)
///   PathDrawer sẽ đọc bounds từ LevelData.GetPlayAreaBounds()
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class PlayArea : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────
    [Header("Size")]
    [Tooltip("Bật để tự fit theo Camera (khuyến nghị cho mobile)")]
    public bool autoFitCamera = true;

    [Tooltip("Padding (world units) từ mép camera vào trong khi auto-fit")]
    public float paddingX = 0.3f;
    public float paddingY = 0.5f;

    [Tooltip("Nếu tắt autoFit, dùng kích thước cố định này (world units)")]
    public Vector2 fixedSize = new Vector2(9f, 16f);

    [Header("Border Visual")]
    public bool  showBorder     = true;
    public Color borderColor    = new Color(0.4f, 0.8f, 1f, 0.5f);
    public float borderWidth    = 0.06f;
    [Tooltip("Số đoạn cho góc bo tròn (4 = vuông, 8-16 = bo nhẹ)")]
    public int   cornerSegments = 6;
    public float cornerRadius   = 0.25f;

    [Header("Fill Visual (optional)")]
    [Tooltip("Hiện nền mờ bên trong PlayArea")]
    public bool  showFill    = false;
    public Color fillColor   = new Color(0f, 0.5f, 1f, 0.05f);

    public float topPadding = 1.3f;

    // ── Runtime ───────────────────────────────────────────────────────────────
    private BoxCollider2D _col;
    private LineRenderer  _borderLR;
    private LineRenderer  _fillLR;

    // Lấy _col an toàn mọi lúc, kể cả trước Awake
    BoxCollider2D Col
    {
        get
        {
            if (_col == null) _col = GetComponent<BoxCollider2D>();
            if (_col == null) _col = gameObject.AddComponent<BoxCollider2D>();
            return _col;
        }
    }

    // ── Unity ─────────────────────────────────────────────────────────────────
    void Awake()
    {
        _col = Col; // khởi tạo chắc chắn
        _col.isTrigger = false;
        gameObject.tag = "Boundary";
        SetupBorderRenderer();
        ApplySize();
    }

    void Start()
    {
        ApplySize();
        DrawBorder();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying) return;
        ApplySize();
        DrawBorder();
    }
#endif

    // ── Public ────────────────────────────────────────────────────────────────

    /// <summary>Trả về Bounds của PlayArea theo world space.</summary>
    public Bounds GetBounds() => Col.bounds;

    /// <summary>Kiểm tra 1 điểm có nằm trong PlayArea không.</summary>
    public bool Contains(Vector2 point) => Col.bounds.Contains(point);

    /// <summary>Clamp điểm vào trong PlayArea.</summary>
    public Vector2 Clamp(Vector2 point)
    {
        Bounds b = Col.bounds;
        return new Vector2(
            Mathf.Clamp(point.x, b.min.x, b.max.x),
            Mathf.Clamp(point.y, b.min.y, b.max.y)
        );
    }

    // ── Private ───────────────────────────────────────────────────────────────

    void ApplySize()
    {
        Vector2 size;
        Vector3 pos = Vector3.zero;

        if (autoFitCamera && Camera.main != null)
        {
            Camera cam = Camera.main;

            float h = cam.orthographicSize * 2f;
            float w = h * cam.aspect;

            // Giảm phần top
            float usableHeight = h - paddingY * 2f - topPadding;

            size = new Vector2(w - paddingX * 2f, usableHeight);

            // Di chuyển playArea xuống dưới 1 nửa topPadding
            pos = new Vector3(0f, -topPadding * 0.5f, 0f);
        }
        else
        {
            size = fixedSize;
            pos = Vector3.zero;
        }

        Col.size   = size;
        Col.offset = Vector2.zero;
        transform.position = pos;
    }

    void SetupBorderRenderer()
    {
        // Tìm hoặc tạo GameObject con cho border
        Transform child = transform.Find("__Border__");
        if (child == null)
        {
            child = new GameObject("__Border__").transform;
            child.SetParent(transform);
            child.localPosition = Vector3.zero;
        }

        _borderLR = child.GetComponent<LineRenderer>();
        if (_borderLR == null)
            _borderLR = child.gameObject.AddComponent<LineRenderer>();

        _borderLR.useWorldSpace   = true;
        _borderLR.loop            = true;
        _borderLR.startWidth      = borderWidth;
        _borderLR.endWidth        = borderWidth;
        _borderLR.startColor      = borderColor;
        _borderLR.endColor        = borderColor;
        _borderLR.sortingOrder    = 5;
        _borderLR.material        = GetOrCreateLineMaterial();
        _borderLR.enabled         = showBorder;
    }

    void DrawBorder()
    {
        if (_borderLR == null) return;
        _borderLR.enabled = showBorder;
        if (!showBorder) return;

        Bounds b = Col.bounds;
        float minX = b.min.x, maxX = b.max.x;
        float minY = b.min.y, maxY = b.max.y;
        float r    = Mathf.Min(cornerRadius,
                               (maxX - minX) * 0.4f,
                               (maxY - minY) * 0.4f);

        // Tạo các điểm bo góc
        System.Collections.Generic.List<Vector3> pts = new System.Collections.Generic.List<Vector3>();

        // Góc Bottom-Left
        AddCornerArc(pts, new Vector2(minX + r, minY + r), r, 180f, 270f);
        // Góc Bottom-Right
        AddCornerArc(pts, new Vector2(maxX - r, minY + r), r, 270f, 360f);
        // Góc Top-Right
        AddCornerArc(pts, new Vector2(maxX - r, maxY - r), r, 0f,   90f);
        // Góc Top-Left
        AddCornerArc(pts, new Vector2(minX + r, maxY - r), r, 90f,  180f);

        _borderLR.positionCount = pts.Count;
        _borderLR.SetPositions(pts.ToArray());
    }

    void AddCornerArc(System.Collections.Generic.List<Vector3> list,
                      Vector2 center, float radius, float startDeg, float endDeg)
    {
        int segs = Mathf.Max(2, cornerSegments);
        for (int i = 0; i <= segs; i++)
        {
            float angle = Mathf.Lerp(startDeg, endDeg, (float)i / segs) * Mathf.Deg2Rad;
            float x = center.x + Mathf.Cos(angle) * radius;
            float y = center.y + Mathf.Sin(angle) * radius;
            list.Add(new Vector3(x, y, 0f));
        }
    }

    Material GetOrCreateLineMaterial()
    {
        // Tìm material Unlit/Color cơ bản, không cần file asset
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended Premultiply");
        return new Material(shader);
    }
}