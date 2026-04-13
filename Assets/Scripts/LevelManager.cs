using UnityEngine;

/// <summary>
/// LevelManager – Load / Unload level prefab theo index.
/// Gắn vào: GameObject "LevelManager" trong Scene chính.
/// Inspector: Kéo thả Level_01, Level_02… vào mảng "levels".
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Level Prefabs (kéo Level_01, Level_02… vào đây)")]
    public GameObject[] levels;

    [Header("References")]
    [Tooltip("Transform cha để spawn level vào (để scene gọn)")]
    public Transform levelRoot;

    [Header("Default Player")]
    [Tooltip("Player prefab mặc định, dùng khi LevelData.playerPrefab để trống.")]
    public GameObject defaultPlayerPrefab;

    // Runtime
    private GameObject _currentLevelInstance;
    private LevelData  _currentData;
    private GameObject _currentPlayerInstance;

    public int LevelCount => levels?.Length ?? 0;

    // ── Public ────────────────────────────────────────────────────────────────

    public void LoadLevel(int index)
    {
        // Xoá level cũ
        if (_currentLevelInstance != null)
            Destroy(_currentLevelInstance);

        if (levels == null || index < 0 || index >= levels.Length)
        {
            Debug.LogWarning($"[LevelManager] Level index {index} không hợp lệ.");
            return;
        }

        // Spawn level mới
        Transform parent = levelRoot != null ? levelRoot : transform;
        _currentLevelInstance      = Instantiate(levels[index], parent);
        _currentLevelInstance.name = $"Level_{index + 1:D2}_Instance";

        // Lấy dữ liệu level
        _currentData = _currentLevelInstance.GetComponentInChildren<LevelData>(true);
        if (_currentData == null)
            Debug.LogWarning("[LevelManager] Level prefab không có component LevelData!");

        BackgroundManager.Instance?.SetBackground(_currentData);

        // Thông báo StoryManager
        StoryManager.Instance?.LoadStoryForLevel(index);

        // Spawn player đúng loại cho level này
        SpawnPlayer();

        Debug.Log($"[LevelManager] Loaded Level {index + 1}");
    }

    public LevelData GetCurrentData() => _currentData;

    // ── Private ───────────────────────────────────────────────────────────────

    void SpawnPlayer()
    {
        if (_currentData == null) return;

        // Xác định prefab cần dùng: ưu tiên prefab của level, fallback về default
        GameObject prefabToUse = _currentData.playerPrefab != null
            ? _currentData.playerPrefab
            : defaultPlayerPrefab;

        Vector2 startPos = _currentData.startPoint != null
            ? (Vector2)_currentData.startPoint.position
            : Vector2.zero;

        if (prefabToUse != null)
        {
            // Destroy player cũ nếu có
            if (_currentPlayerInstance != null)
                Destroy(_currentPlayerInstance);

            // Spawn player mới
            _currentPlayerInstance      = Instantiate(prefabToUse);
            _currentPlayerInstance.name = "Player";

            PlayerFollowPath player = _currentPlayerInstance.GetComponent<PlayerFollowPath>();
            if (player == null)
            {
                Debug.LogWarning("[LevelManager] playerPrefab không có PlayerFollowPath!");
                return;
            }

            // Gán PathDrawer nếu player chưa có
            if (player.pathDrawer == null)
                player.pathDrawer = FindObjectOfType<PathDrawer>();

            // Snap vào startPoint
            player.SnapToStart(startPos);

            // Cập nhật reference trong UIManager
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null) ui.player = player;

            Debug.Log($"[LevelManager] Spawned '{prefabToUse.name}' → {startPos}");
        }
        else
        {
            // Không có prefab → dùng player cố định trong scene (behavior cũ)
            PlayerFollowPath player = FindObjectOfType<PlayerFollowPath>(true);
            if (player == null) { Debug.LogWarning("[LevelManager] Không tìm thấy player!"); return; }

            player.gameObject.SetActive(true);
            player.SnapToStart(startPos);

            Debug.Log($"[LevelManager] Used existing player → {startPos}");
        }
    }
}