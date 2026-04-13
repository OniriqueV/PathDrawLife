using UnityEngine;

/// <summary>
/// BouncingObstacle – Nảy lên xuống như quả bóng (có ease in/out).
/// Dùng cho Level 4 – Sở thích buổi chiều.
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BouncingObstacle : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Chiều cao nảy lên (world units)")]
    public float bounceHeight = 2f;
    [Tooltip("Tốc độ nảy (lần/giây)")]
    public float bounceSpeed  = 2f;
    [Tooltip("Di chuyển ngang đồng thời")]
    public float horizontalDistance = 1.5f;
    public float horizontalSpeed    = 1f;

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

        // Bounce Y: dùng Abs(Sin) để có hiệu ứng nảy tự nhiên
        float t      = Time.fixedTime * bounceSpeed;
        float bounceY = Mathf.Abs(Mathf.Sin(t * Mathf.PI)) * bounceHeight;

        // Lắc ngang nhẹ
        float offsetX = Mathf.Sin(Time.fixedTime * horizontalSpeed) * horizontalDistance;

        Vector3 newPos = _origin;
        newPos.x += offsetX;
        newPos.y += bounceY;

        _rb.MovePosition(newPos);
    }
}