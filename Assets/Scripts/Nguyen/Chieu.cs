using UnityEngine;

public class Chieu : MonoBehaviour
{
    public BoxCollider2D spikeCollider;
    public float damageAmount = 15f;

    private bool hasDamaged = false; // Biến khóa sát thương

    public void EnableDamage()
    {
        hasDamaged = false; // Mở khóa khi đá bắt đầu trồi lên
        if (spikeCollider != null) spikeCollider.enabled = true;
    }

    public void DisableDamage()
    {
        if (spikeCollider != null) spikeCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đã đâm trúng rồi thì bỏ qua, không trừ máu nữa
        if (hasDamaged) return;

        if (collision.CompareTag("Player") || collision.CompareTag("PlayerFeet"))
        {
            Player playerStats = collision.GetComponentInParent<Player>();

            if (playerStats != null)
            {
                playerStats.TakeDamage(damageAmount);
                hasDamaged = true; // Khóa lại ngay sau khi trừ máu
            }
        }
    }
}