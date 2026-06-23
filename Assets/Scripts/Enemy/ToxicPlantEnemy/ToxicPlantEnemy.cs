using UnityEngine;

public class ToxicPlantEnemy : Enemy
{
    [Header("Ranged Attack Settings")]
    [SerializeField] private GameObject toxicProjectilePrefab; // Prefab viên đạn
    [SerializeField] private Transform firePoint;              // Vị trí nòng bắn
    [SerializeField] private float attackRate = 1f;            // Tốc độ bắn (1 viên/s)
    [SerializeField] private float attackRange = 10f;          // Tầm nhìn để bắt đầu bắn

    private float nextAttackTime = 0f;
    private Animator animator;

    protected override void Start()
    {
        base.Start(); // Gọi lớp cha để tìm Player và khởi tạo máu
        animator = GetComponent<Animator>();
    }

    // Ghi đè Update để KHÔNG gọi hàm MoveToPlayer() của lớp cha
    protected override void Update()
    {
        if (player != null)
        {
            // Tính khoảng cách đến player
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

            // Nếu Player lọt vào tầm ngắm
            if (distanceToPlayer <= attackRange)
            {
                FlipEnemy(); // Quay mặt về phía Player (hàm có sẵn từ lớp cha)

                if (Time.time >= nextAttackTime)
                {
                    Attack();
                }
            }
        }
    }

    private void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Sinh ra viên đạn
        if (toxicProjectilePrefab != null && firePoint != null)
        {
            // Tính toán góc xoay để đạn hướng thẳng về phía Player
            Vector2 direction = (player.transform.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            Instantiate(toxicProjectilePrefab, firePoint.position, rotation);
        }

        nextAttackTime = Time.time + (1f / attackRate);
    }

    protected override void Die()
    {
        if (animator != null) animator.SetTrigger("Die");
        Collider2D enemyCollider = GetComponent<Collider2D>();
        if (enemyCollider != null) enemyCollider.enabled = false;

        this.enabled = false;
        Destroy(gameObject, 1f); // Đợi 1 giây chạy animation chết rồi xóa
    }
}