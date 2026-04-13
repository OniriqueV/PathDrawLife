using UnityEngine;

/// <summary>
/// CameraAutoScaler – Tự động điều chỉnh Camera Orthographic.
///
/// Gắn vào: Main Camera
///
/// Logic:
///   - Reference resolution: 1080 × 1920 (Portrait)
///   - Cố định chiều RỘNG = 1080 units (10.8 world units nếu PPU=100)
///   - Chiều cao tự động co giãn theo tỉ lệ màn hình thực
///   - Không bao giờ để hở 2 bên trái phải
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraAutoScaler : MonoBehaviour
{
    [Header("Reference Resolution")]
    public float referenceWidth  = 1080f;
    public float referenceHeight = 1920f;

    [Header("Pixels Per Unit")]
    [Tooltip("Phải khớp với PPU của sprite (thường 100)")]
    public float pixelsPerUnit = 100f;

    private Camera _cam;
    private float  _lastAspect = -1f;

    // ── Unity ─────────────────────────────────────────────────────────────────
    void Awake()
    {
        _cam = GetComponent<Camera>();
        ApplyScaling();
    }

    void Update()
    {
        // Tự cập nhật khi xoay màn hình / resize (editor play mode)
        float aspect = (float)Screen.width / Screen.height;
        if (!Mathf.Approximately(aspect, _lastAspect))
        {
            ApplyScaling();
            _lastAspect = aspect;
        }
    }

    // ── Core ──────────────────────────────────────────────────────────────────

    void ApplyScaling()
    {
        if (_cam == null) return;

        float screenAspect    = (float)Screen.width / Screen.height;
        float referenceAspect = referenceWidth / referenceHeight;

        // Orthographic size = nửa chiều cao world
        // Chiều rộng world = 2 * orthographicSize * aspect
        //
        // Ta muốn: chiều rộng world luôn = referenceWidth / pixelsPerUnit
        // → orthographicSize = (referenceWidth / pixelsPerUnit) / (2 * screenAspect)

        float targetWidth  = referenceWidth / pixelsPerUnit;
        float orthoSize    = targetWidth / (2f * screenAspect);

        _cam.orthographicSize = orthoSize;

        // Log để debug
        float worldWidth  = 2f * orthoSize * screenAspect;
        float worldHeight = 2f * orthoSize;
        Debug.Log($"[Camera] aspect={screenAspect:F3}, orthoSize={orthoSize:F2}, " +
                  $"world={worldWidth:F1}×{worldHeight:F1} units");
    }

    // ── Editor Helper ──────────────────────────────────────────────────────────
#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying) return;
        _cam = GetComponent<Camera>();
        ApplyScaling();
    }
#endif
}