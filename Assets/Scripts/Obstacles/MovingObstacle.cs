using UnityEngine;

/// <summary>
/// MovingObstacle – Vật cản di chuyển qua lại theo trục X hoặc Y.
/// Dùng Rigidbody2D.MovePosition để đảm bảo collision detection đúng.
/// Tag: "Obstacle" | Layer: "Obstacle"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MovingObstacle : MonoBehaviour
{
    public enum Axis { Horizontal, Vertical }

    [Header("Movement")]
    public Axis  moveAxis = Axis.Horizontal;
    public float distance = 2f;
    public float speed    = 2f;

    private Vector3    _origin;
    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType               = RigidbodyType2D.Kinematic;
        _rb.useFullKinematicContacts = true;
        _rb.gravityScale           = 0f;
        _rb.constraints            = RigidbodyConstraints2D.FreezeRotation;
        _rb.interpolation          = RigidbodyInterpolation2D.Interpolate;
    }

    void Start()
    {
        _origin = transform.position;
    }

    void FixedUpdate()
    {
        // Chỉ di chuyển khi game đang Running (hoặc Idle để preview trong Editor)
        // Obstacle dừng lại khi Win/Lose để tránh đâm player sau khi kết thúc
        if (GameManager.Instance != null)
        {
            var state = GameManager.Instance.State;
            if (state == GameManager.GameState.Win || state == GameManager.GameState.Lose)
                return;
        }

        float offset = Mathf.Sin(Time.fixedTime * speed) * distance;
        Vector3 newPos = _origin;

        if (moveAxis == Axis.Horizontal)
            newPos.x += offset;
        else
            newPos.y += offset;

        _rb.MovePosition(newPos);
    }
}