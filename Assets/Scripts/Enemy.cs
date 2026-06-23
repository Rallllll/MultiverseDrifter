using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float enemyMoveSpeed = 2.0f;
    protected Player player;

    [SerializeField] protected float maxHp = 50f;
    protected float currentHp;
    [SerializeField] private Image hpBar;

    [SerializeField] protected float enterDamage = 10f;
    [SerializeField] protected float stayDamage = 1f;

    [Header("Distance Settings")]
    [SerializeField] protected float stopDistance = 0.6f;

    [Header("Knockback Settings")]
    [SerializeField] protected float knockbackForce = 5f;    // Lực đẩy lùi
    [SerializeField] protected float knockbackDuration = 0.2f; // Thời gian người chơi bị choáng/đẩy đi

    protected bool isStopped = false;

    // 1. Khai báo Animator ở class cha để mọi quái vật con đều xài chung được
    protected Animator baseAnimator;

    protected virtual void Start()
    {
        player = FindFirstObjectByType<Player>();
        baseAnimator = GetComponent<Animator>(); // Dùng tên mới
        currentHp = maxHp;
        UpdateHpBar();
    }

    protected void MoveToPlayer()
    {
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemyMoveSpeed * Time.deltaTime);
            FlipEnemy();
        }
    }

    protected virtual void Update()
    {
        if (player == null || isStopped) return;

        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance > stopDistance)
        {
            MoveToPlayer();
        }
    }

    protected void FlipEnemy()
    {
        if (player != null)
        {
            transform.localScale = new Vector3(player.transform.position.x < transform.position.x ? -1 : 1, 1, 1);
        }
    }

    protected void StopMoving()
    {
        isStopped = true;
    }

    public virtual void TakeDamage(float damage)
    {
        // --- ÂM THANH: Phát tiếng kêu khi quái vật bị chém/bắn trúng ---
        if (SoundManager.Instance != null) SoundManager.Instance.PlayHitEnemySound();
        // ---------------------------------------------------------------

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();

        // Dùng tên mới để gọi Animation bị thương
        if (currentHp > 0 && baseAnimator != null)
        {
            baseAnimator.SetTrigger("Hurt");
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        StopMoving();

        // Dùng tên mới để gọi Animation chết
        if (baseAnimator != null)
        {
            baseAnimator.SetTrigger("Die");
        }

        Destroy(gameObject);
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }

    // ==========================================
    // --- ĐOẠN THÊM MỚI: HÀM GÂY SÁT THƯƠNG KÈM ĐẨY LÙI PLAYER ---
    // ==========================================
    protected void DamageAndKnockbackPlayer(float damageAmount)
    {
        if (player != null)
        {
            // 1. Gây sát thương
            player.TakeDamage(damageAmount);

            // 2. Tính toán hướng văng (Từ Quái vật đâm thẳng sang Người chơi)
            Vector2 knockbackDirection = (player.transform.position - transform.position).normalized;

            // 3. Gọi hàm đẩy lùi bên script Player
            player.ApplyKnockback(knockbackDirection, knockbackForce, knockbackDuration);
        }
    }
}