using System.Collections;
using UnityEngine;

/// <summary>
/// CameraShake – Rung camera khi Player thua.
///
/// Gắn vào: Main Camera.
/// Gọi: CameraShake.Instance.Shake(duration, magnitude)
/// Hoặc kéo vào GameManager.onLose event để tự động shake.
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    /// <summary>Rung camera trong duration giây, biên độ magnitude.</summary>
    public void Shake(float duration = 0.3f, float magnitude = 0.2f)
    {
        StartCoroutine(DoShake(duration, magnitude));
    }

    IEnumerator DoShake(float duration, float magnitude)
    {
        Vector3 original = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = new Vector3(original.x + x, original.y + y, original.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = original;
    }
}