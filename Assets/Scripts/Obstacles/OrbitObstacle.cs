using UnityEngine;

/// <summary>
/// OrbitObstacle – Xoay tròn quanh điểm gốc (origin).
/// Dùng cho Level 8 – Ngã tư cuộc đời.
/// Có thể đặt nhiều OrbitObstacle cùng tâm với angleOffset khác nhau
/// để tạo hiệu ứng nhiều vật xoay cùng lúc.
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class OrbitObstacle : MonoBehaviour
{
    [Header("Orbit")]
    [Tooltip("Bán kính quỹ đạo (world units)")]
    public float radius      = 2f;
    [Tooltip("Tốc độ quay (độ/giây). Âm = ngược chiều kim đồng hồ.")]
    public float orbitSpeed  = 90f;
    [Tooltip("Góc bắt đầu (độ). Dùng để offset nhiều obstacle cùng tâm.")]
    public float startAngle  = 0f;
    [Tooltip("Tâm quay. Để trống = lấy vị trí spawn làm tâm.")]
    public Transform orbitCenter;

    private Vector3     _center;
    private float       _currentAngle;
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

    void Start()
    {
        _center       = orbitCenter != null ? orbitCenter.position : transform.position;
        _currentAngle = startAngle;

        // Đặt vị trí ban đầu đúng theo góc
        UpdatePosition();
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null)
        {
            var s = GameManager.Instance.State;
            if (s == GameManager.GameState.Win || s == GameManager.GameState.Lose) return;
        }

        _currentAngle += orbitSpeed * Time.fixedDeltaTime;
        if (_currentAngle >= 360f) _currentAngle -= 360f;
        if (_currentAngle < 0f)   _currentAngle += 360f;

        UpdatePosition();
    }

    void UpdatePosition()
    {
        float rad = _currentAngle * Mathf.Deg2Rad;
        Vector3 newPos = new Vector3(
            _center.x + Mathf.Cos(rad) * radius,
            _center.y + Mathf.Sin(rad) * radius,
            0f
        );
        _rb.MovePosition(newPos);
    }

    // Vẽ gizmo để dễ setup trong Editor
    void OnDrawGizmosSelected()
    {
        Vector3 c = orbitCenter != null ? orbitCenter.position : transform.position;
        Gizmos.color = Color.yellow;
        // Vẽ vòng tròn quỹ đạo bằng nhiều đoạn thẳng
        int segments = 36;
        Vector3 prev = c + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float angle = i * (360f / segments) * Mathf.Deg2Rad;
            Vector3 next = c + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}