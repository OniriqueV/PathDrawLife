using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// SelectLevelManager – Điều khiển UI của SelectLevelScene.
///
/// Hierarchy gợi ý cho SelectLevelScene:
/// Canvas
/// ├── TitleText        (TMP "SELECT LEVEL")
/// ├── BackButton       (Button "← BACK")
/// └── LevelGrid        (GridLayoutGroup)
///     ├── LevelButton_1
///     ├── LevelButton_2
///     └── ...
///
/// Cách dùng:
///   - Gán số lượng level vào "levelCount" trong Inspector
///   - Gán prefab LevelButtonPrefab (Button với TMP text)
///   - Gán LevelGrid transform
/// </summary>
public class SelectLevelManager : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Tổng số level trong game")]
    public int levelCount = 2;

    [Header("UI References")]
    public Button    backButton;
    public Transform levelGrid;       // GridLayoutGroup
    public GameObject levelButtonPrefab; // Prefab: Button + TMP Text

    void Start()
    {
        if (SceneLoader.Instance == null)
        {
            GameObject go = new GameObject("SceneLoader");
            go.AddComponent<SceneLoader>();
        }
        
        backButton?.onClick.AddListener(OnBackPressed);
        GenerateLevelButtons();
    }

    void GenerateLevelButtons()
    {
        if (levelGrid == null || levelButtonPrefab == null) return;

        // Xóa button cũ nếu có
        foreach (Transform child in levelGrid)
            Destroy(child.gameObject);

        for (int i = 0; i < levelCount; i++)
        {
            int levelIndex = i; // capture cho lambda

            GameObject btn     = Instantiate(levelButtonPrefab, levelGrid);
            Button     button  = btn.GetComponent<Button>();
            TextMeshProUGUI tmp = btn.GetComponentInChildren<TextMeshProUGUI>();

            if (tmp != null)
                tmp.text = $"{levelIndex + 1}";

            // Unlock/lock logic (dùng PlayerPrefs)
            int maxUnlocked = PlayerPrefs.GetInt("MaxUnlockedLevel", 0);
            bool unlocked   = levelIndex <= maxUnlocked;

            button.interactable = unlocked;

            // Đổi màu button nếu bị lock
            var colors = button.colors;
            colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.6f);
            button.colors = colors;

            button.onClick.AddListener(() => OnLevelSelected(levelIndex));
        }
    }

    void OnLevelSelected(int index)
    {
        SceneLoader.Instance.GoToGame(index);
    }

    void OnBackPressed()
    {
        SceneLoader.Instance.GoToMenu();
    }
}