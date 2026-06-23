using UnityEngine;

public class Ten : MonoBehaviour
{
    // ĐÃ SỬA: Đổi thành float cho khớp với Player.TakeDamage(float)
    public float damage = 100f;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("PlayerFeet"))
        {
            // THAY ĐỔI Ở ĐÂY: Dùng GetComponentInParent thay vì GetComponent
            Player playerScript = collision.GetComponentInParent<Player>();

            if (playerScript != null)
            {
                playerScript.TakeDamage(damage);
                Debug.Log("Đạn trúng đích! Đã trừ máu."); // Thêm dòng này để dễ check
            }

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Surround"))
        {
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Destruct"))
        {
            Destroy(gameObject);
        }
    }
}