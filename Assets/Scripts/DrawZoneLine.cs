using UnityEngine;

/// <summary>
/// DrawZoneLine – Vẽ đường kẻ ngang tại ranh giới vùng draw zone.
///
/// Setup:
///   1. Tạo GameObject mới trong scene, đặt tên "DrawZoneLine"
///   2. Gắn script này vào
///   3. Kéo PathDrawer vào field pathDrawer
///
/// Đường kẻ tự động cập nhật vị trí theo drawZoneHeightRatio của PathDrawer.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class DrawZoneLine : MonoBehaviour
{
    [Header("References")]
    public PathDrawer pathDrawer;

    [Header("Visual")]
    public Color  lineColor     = new Color(1f, 1f, 1f, 0.4f);  // trắng mờ
    public float  lineWidth     = 0.05f;
    [Tooltip("Kéo dài thêm mỗi bên so với mép màn hình (world units)")]
    public float  lineOverhang  = 0f;

    private LineRenderer _lr;

    void Awake()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.positionCount = 2;
        _lr.useWorldSpace = true;
        _lr.startWidth    = lineWidth;
        _lr.endWidth      = lineWidth;
        _lr.startColor    = lineColor;
        _lr.endColor      = lineColor;
        _lr.sortingOrder  = 5;   // dưới path (order 10) nhưng trên background

        // Dùng material đơn giản
        _lr.material = new Material(Shader.Find("Sprites/Default"));
        _lr.startColor = lineColor;
        _lr.endColor   = lineColor;
    }

    void LateUpdate()
    {
        UpdateLinePosition();
    }

    void UpdateLinePosition()
    {
        if (Camera.main == null) return;

        float ratio = 0.2f; // fallback
        if (pathDrawer != null)
            ratio = pathDrawer.drawZoneHeightRatio;

        float worldHalfH  = Camera.main.orthographicSize;
        float worldFullH  = worldHalfH * 2f;
        float camBottomY  = Camera.main.transform.position.y - worldHalfH;
        float lineY       = camBottomY + worldFullH * ratio;

        float worldHalfW  = worldHalfH * Camera.main.aspect;
        float camCenterX  = Camera.main.transform.position.x;

        Vector3 left  = new Vector3(camCenterX - worldHalfW - lineOverhang, lineY, 0f);
        Vector3 right = new Vector3(camCenterX + worldHalfW + lineOverhang, lineY, 0f);

        _lr.SetPosition(0, left);
        _lr.SetPosition(1, right);
    }
}