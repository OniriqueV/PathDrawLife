using UnityEngine;
using UnityEngine.UI;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager Instance;

    public Image bgImage; // UI Image full screen

    void Awake() => Instance = this;

    public void SetBackground(LevelData data)
    {
        if (bgImage == null || data == null) return;

        // 1) Nếu có ảnh → hiển thị ảnh (áp brightness)
        if (data.backgroundSprite != null)
        {
            bgImage.sprite = data.backgroundSprite;
            bgImage.color  = Color.white * data.brightness;
        }
        else
        {
            // 2) Nếu KHÔNG có ảnh → xoá ảnh, dùng màu (áp brightness)
            bgImage.sprite = null;
            bgImage.color  = data.backgroundColor * data.brightness;
        }

        // 3) Chống Unity tự bật preserveAspect
        bgImage.preserveAspect = false;
        StartCoroutine(FixAspectNextFrame());
    }

    private System.Collections.IEnumerator FixAspectNextFrame()
    {
        yield return null; // đợi 1 frame

        bgImage.preserveAspect = false;
        bgImage.type = Image.Type.Simple;
    }
}
