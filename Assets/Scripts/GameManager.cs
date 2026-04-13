using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// GameManager – Singleton quản lý trạng thái game trong GameScene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int CurrentLevel { get; private set; } = 0;
    public int CurrentChapter { get; private set; } = 1;

    public enum GameState { Idle, Drawing, Running, Win, Lose }
    public GameState State { get; private set; } = GameState.Idle;

    [Header("Events")]
    public UnityEvent onLevelStart;
    public UnityEvent onWin;
    public UnityEvent onLose;
    public UnityEvent onDrawingStart;
    public UnityEvent onDrawingEnd;

    [Header("References")]
    public LevelManager levelManager;
    public PathDrawer   pathDrawer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        MusicManager.Instance?.PlayGame();
        // Đọc level đã chọn từ SelectLevelScene (hoặc mặc định 0)
        int selectedLevel = PlayerPrefs.GetInt("SelectedLevel", 0);
        LoadLevel(selectedLevel);
        
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void RestartLevel()
    {
        SetState(GameState.Idle);
        pathDrawer?.ClearPath();
        levelManager?.LoadLevel(CurrentLevel);
        onLevelStart?.Invoke();
    }

    public void NextLevel()
    {
        int next = CurrentLevel + 1;
        if (next >= (levelManager?.LevelCount ?? 1))
        {
            // Hết level → về SelectLevel
            Debug.Log("[GameManager] Hết level → SelectLevelScene");
            SceneLoader.Instance?.GoToSelectLevel();
            return;
        }
        LoadLevel(next);
    }

    public void LoadLevel(int index)
    {
        CurrentLevel = index;
        SetState(GameState.Idle);
        pathDrawer?.ClearPath();
        levelManager?.LoadLevel(index);
        onLevelStart?.Invoke();
    }

    public void TriggerWin()
    {
        if (State == GameState.Win || State == GameState.Lose) return;
        SetState(GameState.Win);

        int maxUnlocked = PlayerPrefs.GetInt("MaxUnlockedLevel", 0);
        int nextLevel = CurrentLevel + 1;
        int levelCount = levelManager?.LevelCount ?? 1;

        // Chỉ mở khóa nếu level tiếp theo còn tồn tại
        if (CurrentLevel >= maxUnlocked && nextLevel < levelCount)
        {
            PlayerPrefs.SetInt("MaxUnlockedLevel", nextLevel);
            PlayerPrefs.Save();
        }

        onWin?.Invoke();
        Debug.Log("[GameManager] WIN!");
    }

    public void TriggerLose()
    {
        if (State == GameState.Win || State == GameState.Lose) return;
        SetState(GameState.Lose);
        onLose?.Invoke();
        Debug.Log("[GameManager] LOSE!");
    }

    public void NotifyDrawingStart()
    {
        if (State != GameState.Idle) return;
        SetState(GameState.Drawing);
        onDrawingStart?.Invoke();
    }

    public void NotifyDrawingEnd()
    {
        if (State == GameState.Running || State == GameState.Win || State == GameState.Lose) return;
        SetState(GameState.Idle);
        onDrawingEnd?.Invoke();
    }

    public void StartRunning()
    {
        if (State == GameState.Running || State == GameState.Win || State == GameState.Lose) return;
        SetState(GameState.Running);
    }

    public void GoToMenu()
    {
        SceneLoader.Instance?.GoToMenu();
    }

    public bool CanDraw()   => State == GameState.Idle;
    public bool IsRunning() => State == GameState.Running;

    void SetState(GameState s)
    {
        State = s;
        Debug.Log($"[GameManager] State → {s}");
    }
    
    public void LoadChapter(int chapter)
    {
        CurrentChapter = chapter;
        Debug.Log($"[GameManager] LoadChapter {chapter}");
        StoryManager.Instance?.LoadChapterData(chapter);
        LoadLevel(0);
    }

}

