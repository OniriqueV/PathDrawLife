using UnityEngine;

/// <summary>
/// LevelData – Component gắn vào Root của mỗi Level prefab.
/// Chứa tham chiếu đến StartPoint, EndPoint, PlayArea.
/// Gắn vào: Root GameObject của Level_XX.prefab.
/// </summary>
public class LevelData : MonoBehaviour
{
    [Header("Level Points")]
    public Transform startPoint;   // vị trí xuất phát player
    public Transform endPoint;     // vị trí đích (EndPoint)

    [Header("Player")]
    [Tooltip("Prefab player riêng cho màn này. Để trống = dùng defaultPlayerPrefab của LevelManager.")]
    public GameObject playerPrefab;

    [Header("Play Area")]
    [Tooltip("Kéo GameObject 'PlayArea' (có script PlayArea.cs) vào đây")]
    public PlayArea playArea;

    [Header("Story (Chapter 1)")]
    [Tooltip("Kéo LevelStory_XX ScriptableObject vào đây")]
    public LevelStoryData storyData;

    [Tooltip("Tất cả GoalPoint trong level này (tự động tìm nếu để trống)")]
    public GoalPoint[] goalPoints;

    [Header("Background")]
    public Sprite backgroundSprite;
    public Color  backgroundColor = Color.white;

    [Header("Background Brightness")]
    [Range(0f, 2f)]
    public float brightness = 1f;

    void Awake()
    {
        // Auto-find PlayArea nếu chưa gán
        if (playArea == null)
            playArea = GetComponentInChildren<PlayArea>(true);
        if (playArea == null)
        {
            GameObject boundary = GameObject.FindGameObjectWithTag("Boundary");
            if (boundary != null)
                playArea = boundary.GetComponent<PlayArea>();
        }
        if (playArea == null)
            Debug.LogWarning($"[LevelData] '{name}' không tìm thấy PlayArea!");

        // Auto-find GoalPoints nếu chưa gán
        if (goalPoints == null || goalPoints.Length == 0)
            goalPoints = GetComponentsInChildren<GoalPoint>(true);

        // Gắn choiceIndex tự động từ storyData nếu có
        if (storyData != null && goalPoints != null)
        {
            for (int i = 0; i < goalPoints.Length && i < storyData.choices.Length; i++)
            {
                goalPoints[i].choiceIndex = i;
                goalPoints[i].emoji       = storyData.choices[i].emoji;
                goalPoints[i].label       = storyData.choices[i].choiceName;
            }
        }
    }

    /// <summary>Trả về Bounds của PlayArea theo world space.</summary>
    public Bounds GetPlayAreaBounds()
    {
        if (playArea != null)
            return playArea.GetBounds();

        Camera cam = Camera.main;
        if (cam != null)
        {
            float h = cam.orthographicSize;
            float w = h * cam.aspect;
            return new Bounds(Vector3.zero, new Vector3(w * 2f, h * 2f, 100f));
        }
        return new Bounds(Vector3.zero, new Vector3(10f, 18f, 100f));
    }
}