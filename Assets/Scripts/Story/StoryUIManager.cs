using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

/// <summary>
/// StoryUIManager – Điều khiển toàn bộ Story UI.
///
/// Gắn vào: GameObject "StoryUIManager" (con của Canvas).
///
/// Panels cần tạo trong Canvas:
///   ┌─ IntroPanel       ← hiện trước khi vẽ
///   ├─ ChoicePopupPanel ← hiện sau khi đến goal
///   └─ ChapterSummaryPanel ← hiện cuối chapter
/// </summary>
public class StoryUIManager : MonoBehaviour
{
    // ── Inspector – Intro Panel ───────────────────────────────────────────────
    [Header("Intro Panel (trước khi vẽ)")]
    public GameObject introPanel;
    public TextMeshProUGUI introAgeText;       // "1 tuổi"
    public TextMeshProUGUI introScenarioText;  // "Món đồ đầu tiên"
    public TextMeshProUGUI introBodyText;      // nội dung intro
    public Button          introContinueBtn;   // "Bắt đầu →"

    // ── Inspector – Choice Popup ──────────────────────────────────────────────
    [Header("Choice Popup (sau khi chọn goal)")]
    public GameObject      choicePopupPanel;
    public TextMeshProUGUI choiceEmojiText;    // emoji lớn
    public TextMeshProUGUI choiceNameText;     // tên lựa chọn
    public TextMeshProUGUI choicePopupBody;    // popup text
    public TextMeshProUGUI statChangesText;    // "+Caring +Logic..."
    public Button          choiceContinueBtn;  // "Tiếp tục →"

    // ── Inspector – Chapter Summary ───────────────────────────────────────────
    [Header("Chapter Summary Panel (cuối chapter)")]
    public GameObject      summaryPanel;
    public TextMeshProUGUI summaryTitleText;
    public TextMeshProUGUI summaryDescText;    // mô tả tự động
    public TextMeshProUGUI summaryTop3Text;    // top 3 stats
    public TextMeshProUGUI summaryChoicesText; // danh sách lựa chọn
    public TextMeshProUGUI summaryStressText;  // stress cảnh báo
    public Button          summaryNextBtn;     // "Chương 2 →"
    public Button          summaryReplayBtn;   // "Chơi lại"

    // Stat bars (optional, kéo Slider vào)
    [Header("Stat Bars (optional)")]
    public Slider caringBar;
    public Slider logicBar;
    public Slider braveBar;
    public Slider creativeBar;
    public Slider socialBar;
    public Slider stressBar;

    // ── Runtime ───────────────────────────────────────────────────────────────
    private bool _waitingForContinue = false;

    // ── Unity ─────────────────────────────────────────────────────────────────
    void Start()
    {
        HideAll();

        // Đăng ký events từ StoryManager
        if (StoryManager.Instance != null)
        {
            StoryManager.Instance.onLevelStoryLoaded += ShowIntro;
            StoryManager.Instance.onChoiceMade       += ShowChoicePopup;
            StoryManager.Instance.onChapterComplete  += ShowChapterSummary;
        }
        else
        {
            Debug.LogWarning("[StoryUIManager] StoryManager.Instance không tìm thấy!");
        }

        // Buttons – FIX: kiểm tra và gán callback đúng cách
        if (introContinueBtn != null)
        {
            introContinueBtn.onClick.RemoveAllListeners();  // clear trước
            introContinueBtn.onClick.AddListener(OnIntroContinue);
            Debug.Log("[StoryUIManager] Gán callback cho introContinueBtn ✓");
        }
        else
        {
            Debug.LogWarning("[StoryUIManager] introContinueBtn chưa gán!");
        }

        if (choiceContinueBtn != null)
        {
            choiceContinueBtn.onClick.RemoveAllListeners();
            choiceContinueBtn.onClick.AddListener(OnChoiceContinue);
            Debug.Log("[StoryUIManager] Gán callback cho choiceContinueBtn ✓");
        }

        if (summaryNextBtn != null)
        {
            summaryNextBtn.onClick.RemoveAllListeners();
            summaryNextBtn.onClick.AddListener(OnSummaryNext);
            Debug.Log("[StoryUIManager] Gán callback cho summaryNextBtn ✓");
        }

        if (summaryReplayBtn != null)
        {
            summaryReplayBtn.onClick.RemoveAllListeners();
            summaryReplayBtn.onClick.AddListener(OnSummaryReplay);
            Debug.Log("[StoryUIManager] Gán callback cho summaryReplayBtn ✓");
        }
    }

    void OnDestroy()
    {
        if (StoryManager.Instance != null)
        {
            StoryManager.Instance.onLevelStoryLoaded -= ShowIntro;
            StoryManager.Instance.onChoiceMade       -= ShowChoicePopup;
            StoryManager.Instance.onChapterComplete  -= ShowChapterSummary;
        }
    }

    // ── Intro Panel ───────────────────────────────────────────────────────────

    void ShowIntro(LevelStoryData data)
    {
        if (data == null || introPanel == null)
        {
            Debug.LogWarning("[StoryUIManager] ShowIntro: data hoặc introPanel là null!");
            return;
        }

        HideAll();
        introPanel.SetActive(true);

        if (introAgeText)      introAgeText.text      = data.ageLabel;
        if (introScenarioText) introScenarioText.text  = data.scenarioName;
        if (introBodyText)     introBodyText.text      = data.introText;

        Debug.Log($"[StoryUIManager] ShowIntro: {data.ageLabel} - {data.scenarioName}");

        // Pause game khi đang đọc intro
        Time.timeScale = 0f;
    }

    void OnIntroContinue()
    {
        Debug.Log("[StoryUIManager] OnIntroContinue clicked!");

        if (introPanel != null)
            introPanel.SetActive(false);

        Time.timeScale = 1f;

        // QUAN TRỌNG: Đợi 1 frame rồi mới cho phép vẽ
        // để tránh conflict giữa UI và game logic
        StartCoroutine(ResumeGameNextFrame());
    }

    IEnumerator ResumeGameNextFrame()
    {
        yield return null;
        Time.timeScale = 1f;
        Debug.Log("[StoryUIManager] Game resumed!");
    }

    // ── Choice Popup ──────────────────────────────────────────────────────────

    void ShowChoicePopup(GoalChoice choice, LifeStats stats)
    {
        if (choicePopupPanel == null)
        {
            Debug.LogWarning("[StoryUIManager] choicePopupPanel không gán!");
            return;
        }

        HideAll();
        choicePopupPanel.SetActive(true);
        Time.timeScale = 0f;  // pause

        if (choiceEmojiText)  choiceEmojiText.text  = choice.emoji;
        if (choiceNameText)   choiceNameText.text    = choice.choiceName;
        if (choicePopupBody)  choicePopupBody.text   = choice.popupText;

        // Hiển thị stat thay đổi
        if (statChangesText)
        {
            string changes = BuildStatChangeString(choice.statDelta);
            statChangesText.text = changes;
        }

        // Cập nhật stat bars
        UpdateStatBars(stats);

        Debug.Log($"[StoryUIManager] ShowChoicePopup: {choice.choiceName}");

        StartCoroutine(AnimatePopupIn(choicePopupPanel));
    }

    void OnChoiceContinue()
    {
        if (choicePopupPanel != null)
            choicePopupPanel.SetActive(false);
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            int currentLevel = GameManager.Instance.CurrentLevel;
            // Lấy LevelCount qua GameManager thay vì levelManager trực tiếp
            int levelCount = GameManager.Instance.levelManager?.LevelCount ?? 10;
            bool isLastLevel = currentLevel >= levelCount - 1;

            Debug.Log($"[StoryUIManager] CurrentLevel: {currentLevel}, IsLastLevel: {isLastLevel}");

            if (isLastLevel)
            {
                StoryManager.Instance?.TriggerChapterComplete();
                return;
            }
        }

        GameManager.Instance?.NextLevel();
    }

    // ── Chapter Summary ───────────────────────────────────────────────────────

    void ShowChapterSummary(LifeStats stats, List<string> choiceLog)
    {
        if (summaryPanel == null)
        {
            Debug.LogWarning("[StoryUIManager] summaryPanel không gán!");
            return;
        }

        HideAll();
        summaryPanel.SetActive(true);
        Time.timeScale = 0f;

        int chap = GameManager.Instance?.CurrentChapter ?? 1;
        if (summaryTitleText) summaryTitleText.text = $"CHAPTER {chap} COMPLETE";
        if (summaryDescText)  summaryDescText.text  = stats.GenerateDescription();

        if (summaryTop3Text)
        {
            var touched = StoryManager.Instance?.touchedStats;
            var top3 = stats.GetTop3();
            
            // Chỉ lấy stat đã được tác động
            var filteredTop3 = top3
                .Where(t => touched != null && touched.Contains(t.name.ToLower()))
                .Take(3)
                .ToList();

            if (filteredTop3.Count == 0)
            {
                summaryTop3Text.text = "Chưa có chỉ số nào.";
            }
            else
            {
                var lines = new System.Text.StringBuilder();
                for (int i = 0; i < filteredTop3.Count; i++)
                    lines.AppendLine($"TOP {i + 1}. {filteredTop3[i].name}: {filteredTop3[i].value}");
                summaryTop3Text.text = lines.ToString().TrimEnd();
            }
        }

        // Danh sách lựa chọn
        if (summaryChoicesText)
            summaryChoicesText.text = string.Join("\n", choiceLog);

        // Stress cảnh báo (không dùng emoji)
        if (summaryStressText)
        {
            if (stats.stress >= 60)
                summaryStressText.text = $"[STRESS CAO] Stress: {stats.stress} — Bạn đang mang nhiều áp lực!";
            else if (stats.stress >= 30)
                summaryStressText.text = $"[STRESS VỮA] Stress: {stats.stress} — Ổn, nhưng hãy chú ý nghỉ ngơi.";
            else
                summaryStressText.text = $"[STRESS THẤP] Stress: {stats.stress} — Bạn đang rất thư giãn!";
        }

        // Stat bars
        UpdateStatBars(stats);

        Debug.Log("[StoryUIManager] ShowChapterSummary");

        StartCoroutine(AnimatePopupIn(summaryPanel));
    }

    void OnSummaryNext()
    {
        Debug.Log("[StoryUIManager] OnSummaryNext clicked!");
        if (summaryPanel != null)
            summaryPanel.SetActive(false);
        Time.timeScale = 1f;

        int nextChapter = (GameManager.Instance?.CurrentChapter ?? 1) + 1;
        Debug.Log($"[StoryUIManager] Loading Chapter {nextChapter}...");
        GameManager.Instance?.LoadChapter(nextChapter);
    }

    void OnSummaryReplay()
    {
        Debug.Log("[StoryUIManager] OnSummaryReplay clicked!");
        if (summaryPanel != null)
            summaryPanel.SetActive(false);
        Time.timeScale = 1f;
        GameManager.Instance?.LoadLevel(0);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    void HideAll()
    {
        if (introPanel != null)       introPanel.SetActive(false);
        if (choicePopupPanel != null) choicePopupPanel.SetActive(false);
        if (summaryPanel != null)     summaryPanel.SetActive(false);
    }

    string BuildStatChangeString(StatDelta d)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (d.caring   != 0) parts.Add($"{(d.caring   > 0 ? "+" : "")}{d.caring} Caring");
        if (d.logic    != 0) parts.Add($"{(d.logic    > 0 ? "+" : "")}{d.logic} Logic");
        if (d.brave    != 0) parts.Add($"{(d.brave    > 0 ? "+" : "")}{d.brave} Brave");
        if (d.creative != 0) parts.Add($"{(d.creative > 0 ? "+" : "")}{d.creative} Creative");
        if (d.social   != 0) parts.Add($"{(d.social   > 0 ? "+" : "")}{d.social} Social");
        if (d.stress   != 0) parts.Add($"{(d.stress   > 0 ? "+" : "")}{d.stress} Stress");
        return string.Join("  ", parts);
    }

    void UpdateStatBars(LifeStats s)
    {
        var touched = StoryManager.Instance?.touchedStats;

        SetBar(caringBar,   s.caring,   touched?.Contains("caring")   ?? false);
        SetBar(logicBar,    s.logic,    touched?.Contains("logic")    ?? false);
        SetBar(braveBar,    s.brave,    touched?.Contains("brave")    ?? false);
        SetBar(creativeBar, s.creative, touched?.Contains("creative") ?? false);
        SetBar(socialBar,   s.social,   touched?.Contains("social")   ?? false);
        SetBar(stressBar,   s.stress,   touched?.Contains("stress")   ?? false);
    }

    void SetBar(Slider bar, int value, bool show)
    {
        if (bar == null) return;
        bar.gameObject.SetActive(show);
        bar.maxValue = 100;
        bar.value = value;
    }

    IEnumerator AnimatePopupIn(GameObject panel)
    {
        if (panel == null) yield break;
        Transform t = panel.transform;
        t.localScale = Vector3.zero;
        float elapsed = 0f;
        float duration = 0.25f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;  // Dùng unscaledDeltaTime vì game bị pause
            float p = Mathf.Clamp01(elapsed / duration);
            // Ease out back
            float s = 1f + 1.70158f;
            p = p - 1f;
            float scale = p * p * ((s + 1f) * p + s) + 1f;
            t.localScale = Vector3.one * scale;
            yield return null;
        }
        t.localScale = Vector3.one;
    }
}