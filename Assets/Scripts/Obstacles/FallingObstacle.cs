using UnityEngine;

/// <summary>
/// FallingObstacle – Rơi từ trên xuống rồi teleport về vị trí ban đầu.
/// Dùng cho Level 5 – Áp lực thi cử (sách rơi).
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class FallingObstacle : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Khoảng cách rơi xuống (world units)")]
    public float fallDistance = 8f;
    [Tooltip("Tốc độ rơi")]
    public float fallSpeed    = 3f;
    [Tooltip("Thời gian chờ ở trên trước khi rơi (giây)")]
    public float waitAtTop    = 0.5f;

    private Vector3     _origin;
    private Rigidbody2D _rb;
    private float       _currentY;
    private float       _waitTimer;
    private bool        _isWaiting = true;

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
        _origin    = transform.position;
        _currentY  = _origin.y;
        _waitTimer = waitAtTop;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null)
        {
            var s = GameManager.Instance.State;
            if (s == GameManager.GameState.Win || s == GameManager.GameState.Lose) return;
        }

        if (_isWaiting)
        {
            _waitTimer -= Time.fixedDeltaTime;
            if (_waitTimer <= 0f)
                _isWaiting = false;
            return;
        }

        // Rơi xuống
        _currentY -= fallSpeed * Time.fixedDeltaTime;

        // Khi rơi đủ khoảng → reset về trên
        if (_currentY <= _origin.y - fallDistance)
        {
            _currentY  = _origin.y;
            _isWaiting = true;
            _waitTimer = waitAtTop;
        }

        Vector3 newPos = _origin;
        newPos.y = _currentY;
        _rb.MovePosition(newPos);
    }
}