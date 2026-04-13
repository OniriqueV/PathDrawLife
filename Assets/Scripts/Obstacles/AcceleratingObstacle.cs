using UnityEngine;

/// <summary>
/// AcceleratingObstacle – Di chuyển ngang, tăng tốc dần rồi reset về đầu.
/// Dùng cho Level 9 – Chọn trường ĐH (áp lực tăng dần).
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class AcceleratingObstacle : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Tốc độ ban đầu")]
    public float startSpeed    = 1f;
    [Tooltip("Tốc độ tối đa")]
    public float maxSpeed      = 6f;
    [Tooltip("Gia tốc (units/s²)")]
    public float acceleration  = 1.5f;
    [Tooltip("Khoảng cách di chuyển trước khi reset")]
    public float travelDistance = 6f;
    [Tooltip("Hướng di chuyển: 1 = phải, -1 = trái")]
    public float direction     = 1f;

    private Vector3     _origin;
    private Rigidbody2D _rb;
    private float       _currentSpeed;
    private float       _traveledDistance;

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
        _origin           = transform.position;
        _currentSpeed     = startSpeed;
        _traveledDistance = 0f;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null)
        {
            var s = GameManager.Instance.State;
            if (s == GameManager.GameState.Win || s == GameManager.GameState.Lose) return;
        }

        // Tăng tốc
        _currentSpeed = Mathf.Min(_currentSpeed + acceleration * Time.fixedDeltaTime, maxSpeed);

        float step = _currentSpeed * Time.fixedDeltaTime;
        _traveledDistance += step;

        // Reset khi đi đủ quãng đường
        if (_traveledDistance >= travelDistance)
        {
            _traveledDistance = 0f;
            _currentSpeed     = startSpeed;
            _rb.MovePosition(_origin);
            return;
        }

        Vector3 newPos = _origin;
        newPos.x += direction * _traveledDistance;
        _rb.MovePosition(newPos);
    }
}