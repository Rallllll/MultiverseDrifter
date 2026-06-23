using UnityEngine;
using Pathfinding;

public class CanChien : MonoBehaviour
{
    [Header("Chỉ số Máu")]
    public int maxHealth = 20;
    private float currentHealth;

    [Header("Cài đặt Mục tiêu & Tấn công")]
    public Transform player;
    public float damageAmount = 1; // Sửa mặc định thành 1 (số dương)

    [Header("Cài đặt Hitbox")]
    public Transform attackRange;
    public float attackRadius = 0.8f;
    public float hitboxOffset = 0.5f;
    public float attackCooldown = 1f;
    private float nextAttackTime = 0f;

    [Header("Trạng thái Rượt đuổi")]
    public bool isChasing = false;

    private Animator anim;
    public float animDie;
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
        enemyCollider = GetComponent<Collider2D>();

        currentHealth = maxHealth;
        if (aiPath != null)
        {
            aiPath.canMove = false;
        }
    }

    void Update()
    {
        if (isDead || player == null)
        {
            if (isDead) transform.position += Vector3.down * 1.5f * Time.deltaTime;
            return;
        }

        // Nếu chưa dẫm Chase Zone hoặc chưa bị Boss kích hoạt thì đứng im
        if (!isChasing) return;

        // --- BẮT ĐẦU RƯỢT ĐUỔI ---
        aiPath.canMove = true;
        aiPath.destination = player.position;

        if (Mathf.Abs(aiPath.desiredVelocity.x) > 0.01f)
        {
            float dirX = Mathf.Sign(aiPath.desiredVelocity.x);
            anim.SetFloat("FacingX", dirX);

            if (attackRange != null)
            {
                float absX = Mathf.Abs(attackRange.localPosition.x);
                attackRange.localPosition = new Vector3(absX * dirX, attackRange.localPosition.y, 0);
            }
        }

        // --- TẤN CÔNG ---
        if (attackRange != null)
        {
            float distanceToPlayer = Vector2.Distance(attackRange.position, player.position);

            if (distanceToPlayer <= attackRadius && Time.time >= nextAttackTime)
            {
                anim.SetTrigger("AttackTrigger");

                if (enemyAudio != null && attackSound != null)
                {
                    enemyAudio.PlayOneShot(attackSound);
                }

                Player playerScript = player.GetComponent<Player>();
                if (playerScript != null) playerScript.TakeDamage(Mathf.Abs(damageAmount));

                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            isChasing = true;
        }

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

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        anim.SetTrigger("DieTrigger");

        aiPath.canMove = false;
        if (enemyCollider != null) enemyCollider.enabled = false;

        Destroy(gameObject, animDie);
    }
    public void Heal(int amount)
    {
        if (isDead) return; // Nếu chết rồi thì không hồi máu

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        Debug.Log(gameObject.name + " đã được hồi " + amount + " máu!");
    }
}