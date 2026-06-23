using UnityEngine;
using Pathfinding;

public class TamXa : MonoBehaviour
{
    [Header("Chỉ số Máu")]
    public int maxHealth = 20;
    private float currentHealth;

    [Header("Cài đặt Mục tiêu")]
    public Transform player;

    [Header("Cài đặt Tấn công Xa")]
    public GameObject projectilePrefab;
    public Transform firePosition;
    public float attackRadius = 5f;
    public float projectileSpeed = 8f;
    public float attackCooldown = 1.5f;
    private float nextAttackTime = 0f;

    public float dieTime;
    private Rigidbody2D rb;

    [Header("Trạng thái Rượt đuổi")]
    public bool isChasing = false;

    private Animator anim;
    private AIPath aiPath;
    private Collider2D enemyCollider;
    private bool isDead = false;

    

    [Header("Cài đặt Âm thanh")]
    public AudioSource enemyAudio;   // Kéo Audio Source của quái vào đây
    public AudioClip attackSound;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
        anim = GetComponent<Animator>();
        aiPath = GetComponent<AIPath>();
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        currentHealth = maxHealth;
        
        if (player != null && aiPath != null)
        {
            aiPath.destination = player.position;
            aiPath.SearchPath(); // Lệnh ép A* tỉnh giấc và tìm đường luôn
        }
    }

    void Update()
    {
        if (isDead || player == null)
        {
            if (isDead) transform.position += Vector3.down * 1.5f * Time.deltaTime;
            return;
        }

        // Nếu chưa bị kích hoạt (bằng ChaseZone hoặc Boss) thì đứng im
        if (!isChasing) return;

        // ==========================================
        // RƯỢT ĐUỔI VÀ LẬT MẶT
        // ==========================================
        aiPath.destination = player.position;

        float dirX = Mathf.Sign(player.position.x - transform.position.x);
        anim.SetFloat("FacingX", dirX);

        if (firePosition != null)
        {
            float absX = Mathf.Abs(firePosition.localPosition.x);
            firePosition.localPosition = new Vector3(absX * dirX, firePosition.localPosition.y, 0);
        }

        // ==========================================
        // TẤN CÔNG & KIỂM SOÁT DI CHUYỂN
        // ==========================================
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRadius)
        {
            aiPath.canMove = false; // Đứng lại để gồng ngắm bắn
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (Time.time >= nextAttackTime)
            {
                anim.SetTrigger("AttackTrigger");
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            // Player ngoài tầm hoặc hết đạn -> Chạy tiếp
            aiPath.canMove = true;
        }
    }

    // ==========================================
    // HÀM EVENT CHO ANIMATION (Quan trọng)
    // ==========================================
    // Phải là public để Animation Event có thể nhìn thấy
    public void TriggerShootEvent()
    {
        // Kiểm tra lại player lỡ như player chết trong lúc quái đang gồng
        if (player == null || isDead) return;

        Shoot();
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePosition == null) return;


        if (enemyAudio != null && attackSound != null)
        {
            enemyAudio.PlayOneShot(attackSound);
        }

        GameObject bullet = Instantiate(projectilePrefab, firePosition.position, Quaternion.identity);

        Vector2 direction = (player.position - firePosition.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }
    }

    // ==========================================
    // VA CHẠM & MÁU (Giữ nguyên)
    // ==========================================
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player")) 
            isChasing = true;

        if (collision.gameObject.CompareTag("PlayerBullet"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        //anim.SetTrigger("HurtTrigger");

        isChasing = true;

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        anim.SetTrigger("DieTrigger");

        aiPath.canMove = false;

        if (enemyCollider != null) enemyCollider.enabled = false;
        Destroy(gameObject, dieTime);
    }
    public void Heal(int amount)
    {
        if (isDead) return; // Nếu chết rồi thì không hồi máu

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        Debug.Log(gameObject.name + " đã được hồi " + amount + " máu!");
    }
}