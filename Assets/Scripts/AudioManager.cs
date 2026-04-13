using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("SFX")]
    public AudioClip sfxMove;
    public AudioClip sfxWin;

    private AudioSource _audio;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        DontDestroyOnLoad(gameObject);

        _audio = gameObject.AddComponent<AudioSource>();
        _audio.playOnAwake = false;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _audio.PlayOneShot(clip);
    }

    // Hàm tiện dụng
    public void PlayMove() => PlaySFX(sfxMove);
    public void PlayWin()  => PlaySFX(sfxWin);
}