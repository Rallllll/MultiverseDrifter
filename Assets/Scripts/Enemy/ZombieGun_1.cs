using UnityEngine;

public class ZombieGun_1 : Enemy
{
    [Header("Ranged Attack Settings")]
    [SerializeField] private GameObject zombieProjectilePrefab; // Prefab viên đạn của Zombie
    [SerializeField] private Transform firePoint;               // Vị trí nòng súng/tay bắn
    [SerializeField] private float attackRate = 1f;             // Tốc độ bắn (1 viên/s)
    [SerializeField] private float attackRange = 8f;            // Tầm để bắt đầu xả đạn
    [SerializeField] private float chaseRange = 15f;            // Tầm phát hiện để bắt đầu chạy theo Player
  
  

    private float nextAttackTime = 0f;
    private Animator animator;

    protected override void Start()
    {
        // Gọi Start() của lớp cha (Enemy) để lấy tham chiếu Player và gán máu
        base.Start();
        animator = GetComponent<Animator>();
    }

    // Ghi đè Update của lớp cha để tùy chỉnh lại logic di chuyển & tấn công
    protected override void Update()
    {
        if (player != null)
        {
            // Tính khoảng cách giữa Zombie và Player
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

            // --- ĐOẠN SỬA LỖI: LUÔN DI CHUYỂN nếu Player trong tầm nhìn ---
            // Chúng ta không sử dụng 'else if' ở đây.
            // Quái vật sẽ liên tục gọi hàm di chuyển từ lớp cha (Enemy).
            if (distanceToPlayer <= chaseRange)
            {
                MoveToPlayer(); // Gọi hàm di chuyển (Hàm từ lớp cha)
            }

            // --- ĐOẠN SỬA LỖI: KIỂM TRA BẮN ĐỘC LẬP ---
            // Quái vật có thể bắn trong khi đang di chuyển
            if (distanceToPlayer <= attackRange)
            {
                // Vẫn lật mặt nếu nó bắn, nhưng MoveToPlayer() đã làm việc này rồi.
                // FlipEnemy(); 

                if (Time.time >= nextAttackTime)
                {
                    Attack();
                }
            }
        }
    }

    public void Attack()
    {
        // Chạy animation tấn công/bắn súng
        if (animator != null)
        {
            // --- LƯU Ý VỀ ANIMATOR ---
            // Nếu animation "Attack" của bạn chỉ là trigger trigger "Attack",
            // và animation đó KHÔNG bao gồm việc di chuyển, nó có thể trông giống như nó trượt trên mặt đất khi bắn.
            // Để khắc phục, bạn có thể thiết lập animation "Attack" là một Layer phụ trong Animator,
            // chỉ override phần thân trên để bắn, trong khi lớp chính (chân) vẫn chạy animation "Walk".
            animator.SetTrigger("Attack");
        }

        // Sinh ra viên đạn bay về phía Player
        if (zombieProjectilePrefab != null && firePoint != null)
        {
            // Tính toán góc xoay để viên đạn hướng thẳng về vị trí của Player
            Vector2 direction = (player.transform.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            Instantiate(zombieProjectilePrefab, firePoint.position, rotation);
        }

        // Tính toán thời gian hồi chiêu cho phát bắn tiếp theo
        nextAttackTime = Time.time + (1f / attackRate);
    }

    protected override void Die()
    {
        // Kích hoạt Animation chết
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
            
        // Tắt Collider để Player không bị vướng hoặc dính sát thương nổ/chạm
        Collider2D enemyCollider = GetComponent<Collider2D>();
        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        // Tắt script này đi để ngừng gọi Update()
        this.enabled = false;

        // Chờ 1 giây để chạy hết animation rồi xóa object khỏi scene
        Destroy(gameObject, 1f);
    }
    // Hàm này BẮT BUỘC phải là public để Unity Animation Event có thể nhìn thấy
    
}