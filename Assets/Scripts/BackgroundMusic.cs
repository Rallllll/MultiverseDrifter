using System.Collections;
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    [Header("Music Clips")]
    public AudioClip normalMusic;
    public AudioClip bossMusic;

    [Header("Settings")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    public float fadeSpeed = 1.5f;

    public static BackgroundMusic instance;
    private AudioSource audioSource;
    private AudioClip targetClip;
    private bool isFading = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // ✅ Xóa DontDestroyOnLoad — object bị destroy khi đổi scene
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = musicVolume;
        audioSource.spatialBlend = 0f;
    }

    void Start()
    {
        PlayNormalMusic();
    }

    // ✅ Reset instance khi object bị destroy
    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void PlayNormalMusic()
    {
        if (normalMusic == null) return;
        SwitchTo(normalMusic);
    }

    public void PlayBossMusic()
    {
        if (bossMusic == null) return;
        SwitchTo(bossMusic);
    }

    private void SwitchTo(AudioClip newClip)
    {
        if (audioSource.clip == newClip && audioSource.isPlaying) return;
        targetClip = newClip;
        if (!isFading)
            StartCoroutine(FadeAndSwitch());
    }

    private IEnumerator FadeAndSwitch()
    {
        isFading = true;

        while (audioSource.volume > 0f)
        {
            audioSource.volume -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = targetClip;
        audioSource.Play();

        while (audioSource.volume < musicVolume)
        {
            audioSource.volume += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        audioSource.volume = musicVolume;
        isFading = false;
    }

    public void StopMusic()
    {
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        while (audioSource.volume > 0f)
        {
            audioSource.volume -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = musicVolume;
    }
}