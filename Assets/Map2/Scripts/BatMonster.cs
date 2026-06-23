using UnityEngine;
using Pathfinding;
using System.Collections;

public class BatMonster : Enemy, IDamageable
{
    [Header("Cài đặt Mục tiêu & Tấn công")]
    public float damageAmount = 1;

    [Header("Cài đặt Tấn công")]
    public float attackRadius = 0.5f;
    public float attackCooldown = 1f;
    private float nextAttackTime = 0f;

    [Header("Hiệu ứng nhận damage")]
    public float flashDuration = 0.15f;

    public float animDie;
    private AIPath aiPath;
    private SpriteRenderer spriteRenderer;

    // [MỚI] Khai báo Animator để sửa lỗi "anim does not exist"
    private Animator animator;

    private bool isDead = false;

    [Header("Cài đặt Âm thanh")]
    public AudioSource enemyAudio;
    public AudioClip bat_flying;
    public AudioClip bat_death;
    public AudioClip bat_bite;

    private bool isPlayingFlySound = false;

    protected override void Start()
    {
        base.Start(); // Gọi Start() của Enemy để khởi tạo player, hp, v.v.

        aiPath = GetComponent<AIPath>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // [MỚI] Khởi tạo Animator
        animator = GetComponent<Animator>();

        if (aiPath != null) aiPath.canMove = true;
    }

    protected override void Update()
    {
        if (isDead)
        {
            transform.position += Vector3.down * 1.5f * Time.deltaTime;
            return;
        }

        if (player == null) // player lấy từ Enemy base class
        {
            StopFlyingSound();
            return;
        }

        aiPath.canMove = true;

        // [SỬA LỖI] Đổi thành player.transform.position
        aiPath.destination = player.transform.position;

        bool isMoving = aiPath.desiredVelocity.magnitude > 0.01f;
        if (isMoving) PlayFlyingSound();
        else StopFlyingSound();

        if (Mathf.Abs(aiPath.desiredVelocity.x) > 0.01f)
        {
            float dirX = Mathf.Sign(aiPath.desiredVelocity.x);
            // [SỬA LỖI] Sử dụng animator thay vì anim
            if (animator != null) animator.SetFloat("FacingX", dirX);
        }

        // [SỬA LỖI] Đổi thành player.transform.position
        float distToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (distToPlayer <= attackRadius && Time.time >= nextAttackTime)
        {
            // [SỬA LỖI] Sử dụng animator thay vì anim
            if (animator != null) animator.SetTrigger("AttackTrigger");

            if (enemyAudio != null && bat_bite != null)
                enemyAudio.PlayOneShot(bat_bite);

            // Vì player đã là script Player sẵn rồi, ta gọi thẳng hàm TakeDamage luôn cho tối ưu
            player.TakeDamage(Mathf.Abs(damageAmount));

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public override void TakeDamage(float damage)
    {
        if (isDead) return;
        base.TakeDamage(damage); // Gọi logic TakeDamage của Enemy (trừ hp, gọi Die...)

        StopAllCoroutines();
        StartCoroutine(FlashRed());
    }

    IEnumerator FlashRed()
    {
        if (spriteRenderer == null) yield break;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = Color.white;
    }

    protected override void Die()
    {
        isDead = true;

        // [SỬA LỖI] Sử dụng animator thay vì anim
        if (animator != null) animator.SetTrigger("DieTrigger");

        if (aiPath != null) aiPath.canMove = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (spriteRenderer != null) spriteRenderer.color = Color.white;

        StopFlyingSound();
        if (enemyAudio != null && bat_death != null)
        {
            enemyAudio.loop = false;
            enemyAudio.PlayOneShot(bat_death);
        }

        Destroy(gameObject, animDie);
    }

    void PlayFlyingSound()
    {
        if (enemyAudio == null || bat_flying == null) return;
        if (!isPlayingFlySound)
        {
            enemyAudio.clip = bat_flying;
            enemyAudio.loop = true;
            enemyAudio.Play();
            isPlayingFlySound = true;
        }
    }

    void StopFlyingSound()
    {
        if (enemyAudio == null) return;
        if (isPlayingFlySound)
        {
            enemyAudio.Stop();
            isPlayingFlySound = false;
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHp += amount;

        // [SỬA LỖI] Đổi maxHealth thành maxHp cho khớp với lớp Enemy
        if (currentHp > maxHp) currentHp = maxHp;

        Debug.Log(gameObject.name + " đã được hồi " + amount + " máu!");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
