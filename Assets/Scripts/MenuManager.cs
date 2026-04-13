using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// MenuManager – Điều khiển UI của MenuScene.
///
/// Hierarchy gợi ý cho MenuScene:
/// Canvas
/// ├── TitleText        (TMP "PATH PUZZLE")
/// ├── PlayButton       (Button "PLAY")
/// └── SelectButton     (Button "SELECT LEVEL")  ← optional
/// </summary>
public class MenuManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button selectLevelButton;

    void Start()
    {
        // Đảm bảo SceneLoader tồn tại (nếu start thẳng từ MenuScene)
        if (SceneLoader.Instance == null)
        {
            GameObject go = new GameObject("SceneLoader");
            go.AddComponent<SceneLoader>();
        }
        MusicManager.Instance?.PlayMenu();
        playButton?.onClick.AddListener(OnPlayPressed);
        selectLevelButton?.onClick.AddListener(OnSelectLevelPressed);
    }

    void OnPlayPressed()
    {
        // Bắt đầu từ level 0
        SceneLoader.Instance.GoToGame(0);
    }

    void OnSelectLevelPressed()
    {
        SceneLoader.Instance.GoToSelectLevel();
    }
}