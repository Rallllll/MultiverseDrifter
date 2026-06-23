using UnityEngine;

public class ToxicProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float directDamage = 5f; // Sát thương khi trúng
    [SerializeField] private float lifeTime = 5f;     // Tự hủy sau 5s nếu bay trượt

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Bay thẳng tới trước theo trục X (vì đã xoay hướng lúc sinh ra)
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                // 1. Gây sát thương ngay lập tức (5 DMG)
                playerScript.TakeDamage(directDamage);

                // 2. Kiểm tra xem Player đã dính độc chưa
                PoisonEffect existingPoison = playerScript.GetComponent<PoisonEffect>();
                if (existingPoison == null)
                {
                    // Nếu chưa dính, "bơm" script PoisonEffect trực tiếp vào Player
                    playerScript.gameObject.AddComponent<PoisonEffect>();
                }
                else
                {
                    // Nếu đang dính độc mà trúng thêm đạn, reset lại thời gian độc
                    existingPoison.ResetPoisonTimer();
                }
            }

            // Xóa viên đạn ngay khi trúng
            Destroy(gameObject);
        }
        // Thêm tag "Wall" vào tường/chướng ngại vật để đạn đập vào tường tự vỡ
        else if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}