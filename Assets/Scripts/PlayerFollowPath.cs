using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class PlayerFollowPath : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed         = 3f;
    public float waypointThreshold = 0.08f;

    [Header("Debug")]
    public bool debugLog = false;

    [Header("Events")]
    public UnityEvent onReachEnd;
    public UnityEvent onHitObstacle;

    [Header("References")]
    public PathDrawer pathDrawer;

    [Header("SFX")]
    public AudioClip sfxMoveLoop;
    public AudioClip sfxWin;
    public AudioClip sfxLose;

    private Rigidbody2D      _rb;
    private CircleCollider2D _circleCol;

    private bool      _isMoving = false;
    private bool      _isDead   = false;
    private bool      _hasWon   = false;
    private Coroutine _moveCoroutine;

    private AudioSource _moveAudio;
    private AudioSource _sfxOnce;

    // FIX: Cache obstacle colliders thay vì FindGameObjectsWithTag mỗi lần
    private Collider2D[] _obstacleColliders;

    // ─────────────────────────────────────────────────────────
    void Awake()
    {
        _rb        = GetComponent<Rigidbody2D>();
        _circleCol = GetComponent<CircleCollider2D>();
        InitKinematic();

        _moveAudio = gameObject.AddComponent<AudioSource>();
        _moveAudio.loop = true;
        _moveAudio.playOnAwake = false;
        _moveAudio.volume = 0.6f;
        _moveAudio.spatialBlend = 0f;

        _sfxOnce = gameObject.AddComponent<AudioSource>();
        _sfxOnce.playOnAwake = false;
        _sfxOnce.loop = false;
        _sfxOnce.spatialBlend = 0f;
        _sfxOnce.volume = 1f;
    }

    void InitKinematic()
    {
        _rb.bodyType                 = RigidbodyType2D.Kinematic;
        _rb.useFullKinematicContacts = true;
        _rb.gravityScale             = 0f;
        _rb.constraints              = RigidbodyConstraints2D.FreezeRotation;
        _rb.interpolation            = RigidbodyInterpolation2D.Interpolate;
        _rb.collisionDetectionMode   = CollisionDetectionMode2D.Continuous;
        _rb.velocity                 = Vector2.zero;
        _rb.angularVelocity          = 0f;
    }

    // ─────────────────────────────────────────────────────────
    public void SnapToStart(Vector2 startPos)
    {
        // FIX: Dừng coroutine TRƯỚC khi reset flag để tránh race condition
        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }

        // FIX: Reset flag trước để coroutine cũ (nếu chưa kịp dừng) sẽ yield break
        _isMoving = false;
        _isDead   = false;
        _hasWon   = false;

        InitKinematic();

        _rb.position       = startPos;
        transform.position = startPos;
        Physics2D.SyncTransforms();

        // FIX: Tắt collision SAU khi đã set position để đảm bảo đúng frame
        SetObstacleCollision(false);

        _moveAudio.Stop();

        if (debugLog) Debug.Log($"[Player] SnapToStart → {startPos}");
    }

    public void ResetPlayer()
    {
        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }

        _isMoving = false;
        _isDead   = false;
        _hasWon   = false;

        InitKinematic();
        SetObstacleCollision(false);
        _moveAudio.Stop();

        if (debugLog) Debug.Log("[Player] ResetPlayer (no position change)");
    }

    // ─────────────────────────────────────────────────────────
    // START FOLLOWING
    // ─────────────────────────────────────────────────────────
    public void StartFollowing()
    {
        if (_isMoving || _isDead || _hasWon) return;

        if (pathDrawer == null)
            pathDrawer = FindObjectOfType<PathDrawer>();

        if (pathDrawer == null) { Debug.LogWarning("[Player] PathDrawer not found!"); return; }

        List<Vector3> pts = pathDrawer.Points;
        if (pts == null || pts.Count < 2) { Debug.LogWarning("[Player] Path < 2 points."); return; }
        if (!pathDrawer.IsPathValid)      { Debug.LogWarning("[Player] Path invalid.");    return; }

        // FIX: Cache obstacle colliders tại thời điểm bắt đầu chạy,
        // đảm bảo SetObstacleCollision hoạt động đúng
        RefreshObstacleCache();
        SetObstacleCollision(true);

        _rb.position       = pts[0];
        transform.position = pts[0];
        Physics2D.SyncTransforms();

        if (debugLog) Debug.Log($"[Player] StartFollowing – snap to {pts[0]}");

        GameManager.Instance?.StartRunning();
        _isMoving = true;

        if (sfxMoveLoop != null)
        {
            _moveAudio.clip = sfxMoveLoop;
            _moveAudio.Play();
        }

        _moveCoroutine = StartCoroutine(MoveAlongPath(pts));
    }

    // ─────────────────────────────────────────────────────────
    // MOVE
    // ─────────────────────────────────────────────────────────
    private IEnumerator MoveAlongPath(List<Vector3> waypoints)
    {
        for (int i = 1; i < waypoints.Count; i++)
        {
            Vector2 target = waypoints[i];
            while (true)
            {
                if (_isDead || _hasWon)
                {
                    _moveAudio.Stop();
                    yield break;
                }

                Vector2 pos  = _rb.position;
                Vector2 dir  = target - pos;
                float   dist = dir.magnitude;

                if (dist <= waypointThreshold)
                {
                    _rb.MovePosition(target);
                    break;
                }

                Vector2 step = dir.normalized * moveSpeed * Time.fixedDeltaTime;
                if (step.magnitude > dist) step = dir;
                _rb.MovePosition(pos + step);

                yield return new WaitForFixedUpdate();
            }
        }

        // Hết path mà không chạm EndPoint → thua
        if (!_hasWon && !_isDead)
        {
            if (debugLog) Debug.Log("[Player] End of path, no EndPoint → Lose");
            _moveAudio.Stop();
            GameManager.Instance?.RestartLevel();
        }
    }

    // ─────────────────────────────────────────────────────────
    // WIN
    // ─────────────────────────────────────────────────────────
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDead || _hasWon) return;
        if (!other.CompareTag("EndPoint")) return;

        _hasWon   = true;
        _isMoving = false;

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }
        _rb.velocity = Vector2.zero;

        SetObstacleCollision(false);
        _moveAudio.Stop();

        if (sfxWin != null)
            _sfxOnce.PlayOneShot(sfxWin);

        if (debugLog) Debug.Log("[Player] Hit EndPoint → Win!");

        onReachEnd?.Invoke();
        GameManager.Instance?.TriggerWin();

        StartCoroutine(WinAnimation());
    }

    // ─────────────────────────────────────────────────────────
    // LOSE (Obstacle)
    // ─────────────────────────────────────────────────────────
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (_isDead || _hasWon) return;
        if (!_isMoving) return;
        if (!col.collider.CompareTag("Obstacle")) return;

        if (debugLog) Debug.Log($"[Player] Hit Obstacle: {col.gameObject.name}");
        Die();
    }

    private void Die()
    {
        if (_isDead) return;

        _isDead   = true;
        _isMoving = false;

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }

        SetObstacleCollision(false);
        _moveAudio.Stop();

        if (sfxLose != null)
            _sfxOnce.PlayOneShot(sfxLose);

        if (debugLog) Debug.Log("[Player] Die → Lose");

        onHitObstacle?.Invoke();
        GameManager.Instance?.TriggerLose();
    }

    // ─────────────────────────────────────────────────────────
    // OBSTACLE COLLISION — dùng cache thay vì FindGameObjectsWithTag
    // ─────────────────────────────────────────────────────────
    void RefreshObstacleCache()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Obstacle");
        _obstacleColliders = new Collider2D[objs.Length];
        for (int i = 0; i < objs.Length; i++)
            _obstacleColliders[i] = objs[i].GetComponent<Collider2D>();
    }

    void SetObstacleCollision(bool enable)
    {
        // FIX: Nếu cache chưa có, refresh lần đầu
        if (_obstacleColliders == null)
            RefreshObstacleCache();

        foreach (var col in _obstacleColliders)
        {
            if (col != null)
                Physics2D.IgnoreCollision(_circleCol, col, !enable);
        }
    }

    // ─────────────────────────────────────────────────────────
    // WIN ANIMATION
    // ─────────────────────────────────────────────────────────
    private IEnumerator WinAnimation()
    {
        Vector3 original = transform.localScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 4f;
            float s = 1f + Mathf.Sin(t * Mathf.PI) * 0.4f;
            transform.localScale = original * s;
            yield return null;
        }
        transform.localScale = original;
    }
}