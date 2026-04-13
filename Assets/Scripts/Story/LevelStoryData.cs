using UnityEngine;

/// <summary>
/// LevelStoryData – ScriptableObject chứa toàn bộ nội dung story của 1 level.
///
/// Tạo: Assets → Create → PathDraw → Level Story Data
/// Gắn vào: LevelData.storyData (kéo thả)
/// </summary>
[CreateAssetMenu(fileName = "LevelStory_01", menuName = "PathDraw/Level Story Data")]
public class LevelStoryData : ScriptableObject
{
    [Header("Thông tin level")]
    public int    levelIndex   = 0;
    public string levelTitle   = "Level 1";
    public string ageLabel     = "1 tuổi";
    public string scenarioName = "Món đồ đầu tiên";

    [Header("Intro (hiện trước khi vẽ)")]
    [TextArea(2, 4)]
    public string introText = "Bạn đang ở độ tuổi...";

    [Header("Các lựa chọn Goal (2-4 goal)")]
    public GoalChoice[] choices;
}

/// <summary>Dữ liệu 1 lựa chọn = 1 goal point trên map.</summary>
[System.Serializable]
public class GoalChoice
{
    [Header("Hiển thị")]
    public string emoji       = "🧸";
    public string choiceName  = "Gấu bông";
    public Color  goalColor   = Color.yellow;

    [Header("Story popup sau khi chọn")]
    [TextArea(2, 4)]
    public string popupText   = "Bạn bắt đầu nghiêng về...";

    [Header("Stat thay đổi")]
    public StatDelta statDelta;

    [Header("GoalPoint trong scene (kéo vào)")]
    [Tooltip("Kéo GoalPoint prefab instance tương ứng trên map vào đây")]
    public GoalPoint goalPointRef;
}