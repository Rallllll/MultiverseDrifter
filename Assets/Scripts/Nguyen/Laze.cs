using UnityEngine;

public class Laze : MonoBehaviour
{
    [Header("Cài đặt sát thương Laze")]
    public float damageAmount = 10f;     // Máu trừ mỗi lần giật
    public float damageTickRate = 0.5f;  // Cứ 0.5s giật sát thương 1 lần

    private float nextDamageTime = 0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("PlayerFeet"))
        {
            DealDamage(collision);
            nextDamageTime = Time.time + damageTickRate;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if ((collision.CompareTag("Player") || collision.CompareTag("PlayerFeet")) && Time.time >= nextDamageTime)
        {
            DealDamage(collision);
            nextDamageTime = Time.time + damageTickRate;
        }
    }

    void DealDamage(Collider2D collision)
    {
        // Dùng GetComponentInParent để xử lý lỗi chạm vào PlayerFeet
        Player playerStats = collision.GetComponentInParent<Player>();

        if (playerStats != null)
        {
            playerStats.TakeDamage(damageAmount);
        }
    }
}