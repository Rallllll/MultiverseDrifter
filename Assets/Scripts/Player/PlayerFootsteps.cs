using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Âm thanh bước chân")]
    [SerializeField] private AudioClip footstepSound;

    // MỚI THÊM: Biến chỉnh tốc độ nện gót chân (Càng nhỏ bước càng nhanh)
    [SerializeField] private float stepCooldown = 0.35f;
    private float nextStepTime;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            // TẮT MẸ CHẾ ĐỘ LẶP ĐI, TAO TỰ BẤM GIỜ!
            audioSource.loop = false;
            audioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        // Check xem có đang bấm phím đi lại không
        bool isMoving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;

        // Nếu đang đi VÀ thời gian hiện tại đã vượt qua mốc chờ của bước trước
        if (isMoving && Time.time >= nextStepTime)
        {
            if (audioSource != null && footstepSound != null)
            {
                // Ép loa kêu tiếng chân
                audioSource.PlayOneShot(footstepSound);

                // Đặt chuông báo thức cho bước chân tiếp theo
                nextStepTime = Time.time + stepCooldown;
            }
        }
    }
}