using UnityEngine;
using System.Collections;

public class PoisonEffect : MonoBehaviour
{
    private Player player;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    [SerializeField] private float poisonDuration = 3f; // Tồn tại trong 3s
    [SerializeField] private float damagePerSecond = 2f; // Trừ 2 máu/s
    private float timer = 0f;

    private void Start()
    {
        player = GetComponent<Player>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Đổi màu Player thành màu xanh lá cây để báo hiệu bị trúng độc
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.green;
        }

        StartCoroutine(PoisonRoutine());
    }

    private IEnumerator PoisonRoutine()
    {
        // Chạy vòng lặp trong suốt 3 giây
        while (timer < poisonDuration)
        {
            yield return new WaitForSeconds(1f); // Đợi 1 giây

            if (player != null)
            {
                player.TakeDamage(damagePerSecond); // Trừ 2 máu
            }

            timer += 1f; // Tăng đồng hồ đếm
        }

        // Kết thúc độc: Trả lại màu cũ cho nhân vật
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        // Tự gỡ bỏ Component này khỏi Player để làm sạch game
        Destroy(this);
    }

    // Được gọi bởi viên đạn mới bay tới nếu đang trong trạng thái trúng độc
    public void ResetPoisonTimer()
    {
        timer = 0f;
    }
}