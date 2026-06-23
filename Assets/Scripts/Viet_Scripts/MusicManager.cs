using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance; // Để gọi từ mọi nơi

    private AudioSource audioSource;

    [Header("Danh sách nhạc")]
    public AudioClip backgroundMusic;
    public AudioClip bossMusic;

    void Awake()
    {
        // Đảm bảo chỉ có duy nhất 1 manager tồn tại
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Không bị hủy khi chuyển cảnh
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        PlayBackgroundMusic(); // Mặc định chạy nhạc nền
    }

    public void PlayBackgroundMusic()
    {
        if (audioSource.clip != backgroundMusic)
        {
            audioSource.clip = backgroundMusic;
            audioSource.Play();
        }
    }

    public void PlayBossMusic()
    {
        if (audioSource.clip != bossMusic)
        {
            audioSource.clip = bossMusic;
            audioSource.Play();
        }
    }

}