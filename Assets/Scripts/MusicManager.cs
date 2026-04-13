using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Sources")]
    public AudioSource menuMusic;
    public AudioSource gameMusic;

    // void Awake()
    // {
    //     // Singleton
    //     if (Instance == null)
    //     {
    //         Instance = this;
    //         DontDestroyOnLoad(gameObject);
    //     }
    //     else
    //     {
    //         Destroy(gameObject);
    //         return;
    //     }

    //     // StopAllMusic();
    //     // PlayMenu(); // mặc định khi vào game
    // }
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

    public void PlayMenu()
    {
        if (menuMusic == null) return;

        // Nếu đang phát nhạc menu rồi → không restart
        if (menuMusic.isPlaying) return;
        StopAllMusic();
        menuMusic?.Play();
    }

    public void PlayGame()
    {
        StopAllMusic();
        gameMusic?.Play();
    }

    void StopAllMusic()
    {
        if (menuMusic) menuMusic.Stop();
        if (gameMusic) gameMusic.Stop();
    }
}