using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// SceneLoader – Singleton quản lý chuyển scene toàn game.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    // Scene names
    public const string SCENE_MENU         = "MenuScene";
    public const string SCENE_SELECT_LEVEL = "SelectLevelScene";
    public const string SCENE_GAME         = "GameScene";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ─────────────────────────────────────────
    //   SCENE LOAD FUNCTIONS + MUSIC CALLS
    // ─────────────────────────────────────────

    public void GoToMenu()
    {
  
        SceneManager.LoadScene(SCENE_MENU);
    }

    public void GoToSelectLevel()
    {
 
        SceneManager.LoadScene(SCENE_SELECT_LEVEL);
    }

    public void GoToGame(int level)
    {
        PlayerPrefs.SetInt("SelectedLevel", level);

        
        SceneManager.LoadScene(SCENE_GAME);
    }

    public void GoToGame()
    {
        GoToGame(0); // default level 0
    }
}