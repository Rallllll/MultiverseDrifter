using UnityEngine;

public class PoisonTrap : MonoBehaviour
{
    [Header("Poison Settings")]
    [SerializeField] private float speedMultiplier = 0.5f; // Giảm còn 50% tốc độ chạy
    [SerializeField] private float percentDamagePerSecond = 0.02f; // Rút 2% máu tối đa mỗi giây

    [Header("Poison Audio")]
    [SerializeField] private AudioClip sizzleSound; // Lỗ nhét đĩa CD tiếng xèo xèo
    private AudioSource audioSource; // Cái loa của bẫy

    private float originalSpeed;
    private bool isPlayerInside = false;

    private void Start()
    {
        // Nhặt cái loa được gắn trên bẫy độc
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.loop = true; // Bật sẵn chế độ lặp để kêu rỉ rả liên tục
            audioSource.playOnAwake = false; // Tắt tự kêu lúc mới vào game
        }
    }

    // 1. VỪA BƯỚC VÀO -> KHÓA BÁNH, BẬT UI, BẬT LOA XÈO XÈO
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null && !isPlayerInside)
            {
                // Lưu tốc độ gốc và giảm tốc
                originalSpeed = playerScript.moveSpeed;
                playerScript.moveSpeed = originalSpeed * speedMultiplier;

                // Bật cái màng sương độc mờ ảo lên
                if (playerScript.poisonOverlay != null)
                {
                    playerScript.poisonOverlay.SetActive(true);
                }

                // PHÁT TIẾNG THỊT NƯỚNG
                if (audioSource != null && sizzleSound != null)
                {
                    audioSource.clip = sizzleSound;
                    audioSource.Play();
                }

                isPlayerInside = true;
            }
        }
    }

    // 2. CÒN ĐỨNG TRONG BẪY -> RÚT MÁU DẦN ĐỀU MỖI KHUNG HÌNH
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                // Rút dần đều theo thời gian thực (Time.deltaTime)
                float damagePerFrame = (playerScript.maxHp * percentDamagePerSecond) * Time.deltaTime;
                playerScript.TakeDamage(damagePerFrame);
            }
        }
    }

    // 3. BƯỚC RA NGOÀI -> TRẢ LẠI TỐC ĐỘ, TẮT UI, TẮT LOA
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                // Trả lại tốc độ cũ
                playerScript.moveSpeed = originalSpeed;

                // Tắt màn hình độc đi cho tầm nhìn trong trẻo lại
                if (playerScript.poisonOverlay != null)
                {
                    playerScript.poisonOverlay.SetActive(false);
                }

                // DẬP TẮT TIẾNG XÈO XÈO
                if (audioSource != null && audioSource.isPlaying)
                {
                    audioSource.Stop();
                }

                isPlayerInside = false;
            }
        }
    }
}