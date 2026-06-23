// File: BackgroundMusicManager.cs - Cập nhật
using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    public static BackgroundMusicManager Instance;

    [Header("Background Music")]
    [SerializeField] private AudioClip bgMusicClip;      // Nhạc thường
    [SerializeField] private AudioClip bossMusicClip;    // Nhạc boss
    [SerializeField][Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f;

        // Phát nhạc thường lúc đầu
        PlayNormalMusic();
    }

    public void PlayNormalMusic()
    {
        if (bgMusicClip == null) return;
        if (audioSource.clip == bgMusicClip) return; // Đang phát rồi thì thôi

        audioSource.clip = bgMusicClip;
        audioSource.Play();
    }

    public void PlayBossMusic()
    {
        if (bossMusicClip == null) return;
        if (audioSource.clip == bossMusicClip) return; // Đang phát rồi thì thôi

        audioSource.clip = bossMusicClip;
        audioSource.Play();
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
            audioSource.volume = volume;
    }

    public void PauseMusic() => audioSource?.Pause();
    public void ResumeMusic() => audioSource?.UnPause();
    public void StopMusic() => audioSource?.Stop();
}