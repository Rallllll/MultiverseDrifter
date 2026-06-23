using UnityEngine;

public class Damage : MonoBehaviour
{
    [Header("Cài đặt Sát thương")]
    public float damageAmount = 1f;     // Lượng máu trừ đi (số dương)
    public float damageTickRate = 0.5f; // Thời gian giãn cách giữa mỗi lần trừ máu (0.5 giây)

    private float nextDamageTime = 0f;

    // Có thể xóa hàm Start và Update nếu không dùng đến cho nhẹ code

    void OnTriggerStay2D(Collider2D other)
    {
        // 1. Kiểm tra xem đã đến giờ trừ máu tiếp chưa
        if (Time.time >= nextDamageTime)
        {
            // 2. Kiểm tra Tag để tối ưu hiệu suất, tránh GetComponent bừa bãi
            if (other.CompareTag("Player") || other.CompareTag("PlayerFeet"))
            {
                // 3. Dùng GetComponentInParent để bao quát cả trường hợp đâm vào chân (PlayerFeet)
                Player playerScript = other.GetComponentInParent<Player>();

                if (playerScript != null)
                {
                    // 4. Trừ máu
                    playerScript.TakeDamage(damageAmount);

                    // 5. Hẹn giờ cho lần trừ máu tiếp theo
                    nextDamageTime = Time.time + damageTickRate;
                }
            }
        }
    }
}