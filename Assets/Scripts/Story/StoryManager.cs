using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// StoryManager – Singleton quản lý story state toàn game.
///
/// Gắn vào: GameObject "StoryManager" (DontDestroyOnLoad).
///
/// Trách nhiệm:
///   - Giữ LifeStats hiện tại
///   - Lưu lịch sử lựa chọn
///   - Giao tiếp với StoryUIManager để hiện popup
///   - Trigger ChapterSummary khi hết chapter
/// </summary>
public class StoryManager : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────────────────────
    public static StoryManager Instance { get; private set; }

    // ── Data ──────────────────────────────────────────────────────────────────
    [Header("Chapter 1 – All Level Story Data")]
    [Tooltip("Kéo LevelStory_01 → LevelStory_10 vào đây theo thứ tự")]
    public LevelStoryData[] chapter1Levels;

    [Header("Chapter 2 – All Level Story Data")]  // THÊM
    public LevelStoryData[] chapter2Levels;

    [Header("Runtime Stats (readonly khi Play)")]
    public LifeStats lifeStats = new LifeStats();

    public HashSet<string> touchedStats = new HashSet<string>();

    // Lịch sử lựa chọn: levelIndex → choiceIndex
    private Dictionary<int, int> _choiceHistory = new Dictionary<int, int>();

    // Level story data đang active
    private LevelStoryData _currentStoryData;

    private LevelStoryData[] _activeChapterLevels;

    private LevelStoryData[] ActiveChapterLevels =>
        _activeChapterLevels ?? chapter1Levels;

    // ── Events ────────────────────────────────────────────────────────────────
    public System.Action<LevelStoryData>          onLevelStoryLoaded;
    public System.Action<GoalChoice, LifeStats>   onChoiceMade;
    public System.Action<LifeStats, List<string>> onChapterComplete;

    // ── Unity ─────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _activeChapterLevels = chapter1Levels;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>Gọi khi LevelManager load level mới, để lấy story data tương ứng.</summary>
    public void LoadStoryForLevel(int levelIndex)
    {
        var levels = ActiveChapterLevels;
        if (levels == null || levelIndex >= levels.Length)
        {
            _currentStoryData = null;
            return;
        }
        _currentStoryData = levels[levelIndex];
        onLevelStoryLoaded?.Invoke(_currentStoryData);
    }

    public void LoadChapterData(int chapter)
    {
        _activeChapterLevels = chapter == 2 ? chapter2Levels : chapter1Levels;
        _choiceHistory.Clear();
        touchedStats.Clear();  // THÊM
    }

    /// <summary>Gọi từ GoalPoint khi player đến đích.</summary>
    public void OnPlayerReachedGoal(int choiceIndex)
    {
        if (_currentStoryData == null)
        {
            // Không có story → chỉ win bình thường
            GameManager.Instance?.TriggerWin();
            return;
        }

        if (choiceIndex < 0 || choiceIndex >= _currentStoryData.choices.Length)
        {
            Debug.LogWarning($"[Story] choiceIndex {choiceIndex} không hợp lệ!");
            GameManager.Instance?.TriggerWin();
            return;
        }

        GoalChoice choice = _currentStoryData.choices[choiceIndex];

        // Lưu lịch sử
        int lvl = GameManager.Instance?.CurrentLevel ?? 0;
        _choiceHistory[lvl] = choiceIndex;

        // Cập nhật stats
        lifeStats.Apply(choice.statDelta);

        // Track stat nào đã bị tác động
        var d = choice.statDelta;
        if (d.caring   != 0) StoryManager.Instance.touchedStats.Add("caring");
        if (d.logic    != 0) StoryManager.Instance.touchedStats.Add("logic");
        if (d.brave    != 0) StoryManager.Instance.touchedStats.Add("brave");
        if (d.creative != 0) StoryManager.Instance.touchedStats.Add("creative");
        if (d.social   != 0) StoryManager.Instance.touchedStats.Add("social");
        if (d.stress   != 0) StoryManager.Instance.touchedStats.Add("stress");

        Debug.Log($"[Story] Choice: {choice.emoji} {choice.choiceName} | Stats: " +
                  $"C={lifeStats.caring} L={lifeStats.logic} B={lifeStats.brave} " +
                  $"Cr={lifeStats.creative} S={lifeStats.social} St={lifeStats.stress}");

        // Thông báo UI hiện popup
        onChoiceMade?.Invoke(choice, lifeStats);

        // Win game (StoryUIManager sẽ chặn lại để show popup trước)
        GameManager.Instance?.TriggerWin();
    }

    /// <summary>Gọi khi hết chapter 1 (sau level 10).</summary>
    public void TriggerChapterComplete()
    {
        var summary = BuildChoiceSummary();
        onChapterComplete?.Invoke(lifeStats, summary);
    }

    /// <summary>Trả về story data của level hiện tại.</summary>
    public LevelStoryData GetCurrentStoryData() => _currentStoryData;

    /// <summary>Trả về choice đã chọn ở level X (-1 nếu chưa chọn).</summary>
    public int GetChoiceAt(int levelIndex) =>
        _choiceHistory.TryGetValue(levelIndex, out int c) ? c : -1;

    // ── Private ───────────────────────────────────────────────────────────────

    List<string> BuildChoiceSummary()
    {
        var result = new List<string>();
        // SỬA: dùng _activeChapterLevels
        if (_activeChapterLevels == null) return result;

        for (int i = 0; i < _activeChapterLevels.Length; i++)
        {
            int ci = GetChoiceAt(i);
            if (ci < 0) continue;
            var data = _activeChapterLevels[i];
            if (data == null || ci >= data.choices.Length) continue;
            var c = data.choices[ci];
            result.Add($"• {data.ageLabel}: {c.emoji} {c.choiceName}");
        }
        return result;
    }
}