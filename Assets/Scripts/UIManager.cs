using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UIManager – Điều khiển toàn bộ UI in-game.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button startButton;
    public Button retryButton;
    public Button nextButton;
    public Button clearButton;

    // 👉 NEW: Replay button
    public Button replayButton;
    public Button backToMenuButton;

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject drawingHintPanel;

    [Header("Labels")]
    public TextMeshProUGUI levelLabel;
    public TextMeshProUGUI instructionText;

    [Header("References")]
    public PlayerFollowPath player;
    public PathDrawer       pathDrawer;

    // ─────────────────────────────────────────────────────────────────────────────

    void Start()
    {
        // Button events
        startButton?.onClick.AddListener(OnStartPressed);
        retryButton?.onClick.AddListener(OnRetryPressed);
        nextButton?.onClick.AddListener(OnNextPressed);
        clearButton?.onClick.AddListener(OnClearPressed);

        // NEW: replay button
        replayButton?.onClick.AddListener(OnReplayPressed);
        backToMenuButton?.onClick.AddListener(OnBackToMenuPressed);

        RegisterGameManagerEvents();
        RefreshLevelLabel();
        ShowIdle();
    }

    void OnEnable() => RegisterGameManagerEvents();
    void OnDisable() => UnregisterGameManagerEvents();

    // ─────────────────────────────────────────────────────────────────────────────
    // Event Registration

    void RegisterGameManagerEvents()
    {
        if (GameManager.Instance == null) return;
        UnregisterGameManagerEvents();

        GameManager.Instance.onWin.AddListener(ShowWin);
        GameManager.Instance.onLose.AddListener(ShowLose);
        GameManager.Instance.onLevelStart.AddListener(OnLevelStart);
        GameManager.Instance.onDrawingStart.AddListener(OnDrawingStarted);
        GameManager.Instance.onDrawingEnd.AddListener(OnDrawingEnded);
    }

    void UnregisterGameManagerEvents()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.onWin.RemoveListener(ShowWin);
        GameManager.Instance.onLose.RemoveListener(ShowLose);
        GameManager.Instance.onLevelStart.RemoveListener(OnLevelStart);
        GameManager.Instance.onDrawingStart.RemoveListener(OnDrawingStarted);
        GameManager.Instance.onDrawingEnd.RemoveListener(OnDrawingEnded);
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // Button Listeners

    void OnStartPressed()
    {
        player?.StartFollowing();
        startButton?.gameObject.SetActive(false);
        clearButton?.gameObject.SetActive(false);
        SetInstruction("");
    }

    void OnRetryPressed()
    {
        GameManager.Instance?.RestartLevel();
    }

    void OnNextPressed()
    {
        GameManager.Instance?.NextLevel();
    }

    void OnClearPressed()
    {
        pathDrawer?.ClearPath();
        startButton?.gameObject.SetActive(false);
        SetInstruction("Draw a path to the goal!");
    }

    // 👉 NEW: Replay = restart level
    void OnReplayPressed()
    {
        GameManager.Instance?.RestartLevel();
    }

    void OnBackToMenuPressed()
    {
        SceneLoader.Instance?.GoToMenu();
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // UI States

    public void ShowIdle()
    {
        winPanel?.SetActive(false);
        losePanel?.SetActive(false);
        startButton?.gameObject.SetActive(false);
        clearButton?.gameObject.SetActive(false);

        // NEW
        replayButton?.gameObject.SetActive(false);
        backToMenuButton?.gameObject.SetActive(true);

        SetInstruction("Draw a path to the goal!");
    }

    public void OnLevelStart()
    {
        winPanel?.SetActive(false);
        losePanel?.SetActive(false);
        startButton?.gameObject.SetActive(false);
        clearButton?.gameObject.SetActive(false);

        // NEW
        replayButton?.gameObject.SetActive(false);

        SetInstruction("Draw a path to the goal!");
        RefreshLevelLabel();
    }

    public void OnDrawingStarted()
    {
        startButton?.gameObject.SetActive(false);
        SetInstruction("Drawing... release to finish!");
    }

    public void OnDrawingEnded()
    {
        bool valid = pathDrawer != null && pathDrawer.IsPathValid;
        startButton?.gameObject.SetActive(valid);
        clearButton?.gameObject.SetActive(true);

        SetInstruction(valid ? "Tap START to go!" : "Path invalid – draw again!");
    }

    public void ShowWin()
    {
        winPanel?.SetActive(false);
        losePanel?.SetActive(false);

        startButton?.gameObject.SetActive(false);
        clearButton?.gameObject.SetActive(false);

        // NEW: Show Replay button
        replayButton?.gameObject.SetActive(false);

        SetInstruction("");
        Debug.Log("[UIManager] ShowWin called");
    }

    public void ShowLose()
    {
        losePanel?.SetActive(true);
        winPanel?.SetActive(false);

        startButton?.gameObject.SetActive(false);
        clearButton?.gameObject.SetActive(false);

        // NEW: Show Replay button
        replayButton?.gameObject.SetActive(true);

        SetInstruction("");
        Debug.Log("[UIManager] ShowLose called");
    }

    // ─────────────────────────────────────────────────────────────────────────────

    void RefreshLevelLabel()
    {
        if (levelLabel != null && GameManager.Instance != null)
            levelLabel.text = $"Level {GameManager.Instance.CurrentLevel + 1}";
    }

    void SetInstruction(string msg)
    {
        if (instructionText != null)
            instructionText.text = msg;
    }

    public void HideWinLosePanels()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

}