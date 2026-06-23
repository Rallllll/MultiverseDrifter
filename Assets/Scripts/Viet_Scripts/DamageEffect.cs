using UnityEngine;

public class DamageEffect : MonoBehaviour
{
    [Header("Thông số sát thương")]
    [SerializeField] private float damage = 15f; // Đổi sát thương tùy ý
    [SerializeField] private float lifeTime = 1f; // Tồn tại 1 giây rồi bốc hơi

    void Start()
    {
        // Vừa đẻ ra là cài giờ tự hủy luôn, đéo bao giờ lo rác game
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chạm trúng Player thì vả nó
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Debug.Log("Player dẫm phải tàn dư dịch chuyển, mất máu!");
            }
        }
    }
}