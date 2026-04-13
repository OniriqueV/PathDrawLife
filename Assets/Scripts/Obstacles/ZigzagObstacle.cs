using UnityEngine;

/// <summary>
/// ZigzagObstacle – Di chuyển theo đường zigzag (ngang + dọc đồng thời, lệch pha).
/// Dùng cho Level 6 – Tình cảm (trái tim bay zigzag).
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ZigzagObstacle : MonoBehaviour
{
    [Header("Movement")]
    public float horizontalDistance = 2f;
    public float horizontalSpeed    = 1.5f;
    public float verticalDistance   = 1f;
    public float verticalSpeed      = 3f;   // tốc độ dọc nhanh hơn → tạo zigzag

    private Vector3     _origin;
    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType                 = RigidbodyType2D.Kinematic;
        _rb.useFullKinematicContacts = true;
        _rb.gravityScale             = 0f;
        _rb.constraints              = RigidbodyConstraints2D.FreezeRotation;
        _rb.interpolation            = RigidbodyInterpolation2D.Interpolate;
    }

    void Start() => _origin = transform.position;

    void FixedUpdate()
    {
        if (GameManager.Instance != null)
        {
            var s = GameManager.Instance.State;
            if (s == GameManager.GameState.Win || s == GameManager.GameState.Lose) return;
        }

        float t = Time.fixedTime;

        // X: sin thường
        float offsetX = Mathf.Sin(t * horizontalSpeed) * horizontalDistance;
        // Y: sin với tần số cao hơn + lệch pha 90° → tạo hình zigzag
        float offsetY = Mathf.Sin(t * verticalSpeed + Mathf.PI * 0.5f) * verticalDistance;

        Vector3 newPos = _origin;
        newPos.x += offsetX;
        newPos.y += offsetY;

        _rb.MovePosition(newPos);
    }
}