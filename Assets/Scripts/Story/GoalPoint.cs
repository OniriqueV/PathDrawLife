using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// GoalPoint – Mỗi level có thể có nhiều goal, mỗi goal = 1 lựa chọn cuộc sống.
///
/// Gắn vào: GoalPoint.prefab
/// Requires: BoxCollider2D (Is Trigger = true), SpriteRenderer
/// Tag: "EndPoint"
///
/// Cách hoạt động:
///   - Player chạm trigger → gọi StoryManager.RegisterChoice(choiceIndex)
///   - StoryManager cập nhật LifeStats, hiện popup, rồi load level tiếp
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class GoalPoint : MonoBehaviour
{
    [Header("Gắn với Story")]
    [Tooltip("Index trong LevelStoryData.choices[]")]
    public int choiceIndex = 0;

    [Header("Visual")]
    public string emoji     = "🧸";
    public string label     = "Gấu bông";

    // [Header("Idle Animation")]
    // public float bobAmplitude = 0.15f;
    // public float bobSpeed     = 2f;

    [Header("Events")]
    public UnityEvent onPlayerReach;

    // Runtime
    private Vector3        _originPos;
    private SpriteRenderer _sr;
    private BoxCollider2D  _col;
    private bool           _triggered = false;

    void Awake()
    {
        _sr  = GetComponent<SpriteRenderer>();
        _col = GetComponent<BoxCollider2D>();
        _col.isTrigger = true;
        gameObject.tag = "EndPoint";
        _originPos = transform.position;

        // Tự động fit collider theo sprite
        FitColliderToSprite();
    }

    void FitColliderToSprite()
    {
        if (_sr == null || _col == null) return;
        
        // Lấy size thật của sprite (đã tính scale)
        _col.size = _sr.sprite.bounds.size;
        _col.offset = Vector2.zero;
    }

    // void Update()
    // {
    //     // Bob animation nhẹ
    //     float y = _originPos.y + Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
    //     transform.position = new Vector3(_originPos.x, y, _originPos.z);
    // }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_triggered) return;
        if (!other.CompareTag("Player") && other.GetComponent<PlayerFollowPath>() == null) return;

        _triggered = true;
        onPlayerReach?.Invoke();

        // Báo cho StoryManager
        StoryManager.Instance?.OnPlayerReachedGoal(choiceIndex);
    }

    /// <summary>Reset để dùng lại (khi restart level).</summary>
    public void ResetGoal()
    {
        _triggered = false;
        _originPos = transform.position;
    }

    /// <summary>Highlight goal này (gợi ý cho người chơi).</summary>
    public void SetHighlight(bool on)
    {
        if (_sr == null) return;
        _sr.color = on ? Color.white : new Color(1f, 1f, 1f, 0.6f);
    }
}