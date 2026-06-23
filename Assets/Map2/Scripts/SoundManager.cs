using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Nhạc nền (BGM)")]
    [SerializeField] private AudioClip menuBGM;       // <--- THÊM NHẠC MENU
    [SerializeField] private AudioClip normalRoomBGM;
    [SerializeField] private AudioClip bossRoomBGM;

    [Header("Hiệu ứng âm thanh (SFX)")]
    [SerializeField] private AudioClip uiClickClip;   // <--- THÊM TIẾNG CLICK CHUỘT
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip hitEnemyClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip footstepClip;

    private void Awake()
    {
        // Để SoundManager sống sót khi chuyển Scene (Từ Menu sang Game)
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // <--- Lệnh này giúp âm thanh không bị ngắt khi Load màn
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ================= XỬ LÝ NHẠC NỀN (BGM) =================
    public void PlayMenuBGM()
    {
        if (musicSource.clip == menuBGM) return;
        musicSource.clip = menuBGM;
        musicSource.Play();
    }

    // --- HÀM MỚI: PHÁT NHẠC TÙY CHỈNH THEO TỪNG SCENE ---
    public void PlayCustomBGM(AudioClip newBGM)
    {
        // Nếu không có nhạc được truyền vào -> Coi như tắt nhạc
        if (newBGM == null)
        {
            StopBGM();
            return;
        }

        // Nếu bài nhạc mới giống bài đang phát thì cứ để nó phát tiếp (tránh bị vấp nhạc)
        if (musicSource.clip == newBGM) return;

        musicSource.clip = newBGM;
        musicSource.Play();
    }

    // --- HÀM MỚI: TẮT NHẠC (Dành cho Scene của đồng nghiệp) ---
    public void StopBGM()
    {
        musicSource.Stop();
        musicSource.clip = null; // Xóa sạch bộ nhớ clip
    }

    // ================= XỬ LÝ HIỆU ỨNG (SFX) =================
    public void PlayUIClickSound() => sfxSource.PlayOneShot(uiClickClip); // <--- HÀM PHÁT TIẾNG CLICK
    public void PlayShootSound() => sfxSource.PlayOneShot(shootClip);
    public void PlayReloadSound() => sfxSource.PlayOneShot(reloadClip);
    public void PlayHitEnemySound() => sfxSource.PlayOneShot(hitEnemyClip);
    public void PlayPlayerHitSound() => sfxSource.PlayOneShot(playerHitClip);
    public void PlayDashSound() => sfxSource.PlayOneShot(dashClip);
    public void PlayFootstepSound() => sfxSource.PlayOneShot(footstepClip, 0.5f);
}