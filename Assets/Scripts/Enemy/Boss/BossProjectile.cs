using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [Header("Cài đặt Đạn")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float lifeTime = 5f; // Tự hủy nếu bay ra ngoài map quá lâu

    [Header("Hiệu ứng Nổ (Impact)")]
    [Tooltip("Thời gian chờ để chạy xong Animation vỡ đạn (giây)")]
    [SerializeField] private float impactDuration = 0.5f;

    private bool isHit = false; // Cờ chặn việc va chạm nhiều lần
    private Rigidbody2D rb;
    private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Lập tức đẩy viên đạn bay thẳng tới trước theo trục X 
        // (Do ở script Boss, viên đạn đã được quay mặt đúng hướng rồi)
        if (rb != null)
        {
            rb.linearVelocity = transform.right * speed;
        }

        // Tự động hủy viên đạn sau một khoảng thời gian để dọn rác bộ nhớ
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đạn đã chạm mục tiêu rồi thì không xử lý nữa
        if (isHit) return;

        // Nếu trúng Player
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(damage);
            }
            Impact(); // Kích hoạt nổ đạn
        }
        // Hoặc nếu trúng Tường
        else if (collision.CompareTag("Wall"))
        {
            Impact(); // Kích hoạt nổ đạn
        }
    }

    private void Impact()
    {
        isHit = true;

        // 1. Phanh gấp viên đạn lại để nó nổ ngay tại vị trí va chạm
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 2. Tắt Collider để viên đạn không lỡ chạm ai thêm lần nữa trong lúc đang nổ
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 3. Chạy Animation Nổ (Vỡ đạn)
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        // 4. Hủy viên đạn khỏi Scene sau khi Animation nổ chạy xong
        Destroy(gameObject, impactDuration);
    }
}