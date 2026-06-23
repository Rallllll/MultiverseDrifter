using UnityEngine;

public class AdvancedEnemy : Enemy
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRate = 1f;
    private float nextAttackTime = 0f;

    [Header("Death Settings")]
    [SerializeField] private float deathDelay = 1f;

    [Header("Enrage Phase Settings")]
    [SerializeField] private float enrageSpeed = 4.5f;
    private bool isEnraged = false;

    private Animator animator;

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        if (player != null && !isStopped)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);

            if (distance <= 0.7f)
            {
                if (animator != null)
                {
                    animator.SetBool("isRun", false);
                }

                FlipEnemy();

                if (Time.time >= nextAttackTime)
                {
                    Attack();
                }
            }
            else
            {
                if (animator != null)
                {
                    animator.SetBool("isRun", isEnraged);
                }
            }
        }
    }

    private void Attack()
    {
        float finalDamage = enterDamage;

        if (isEnraged)
        {
            finalDamage = enterDamage * 1.5f;
        }

        player.TakeDamage(finalDamage);

        if (animator != null)
        {
            if (isEnraged)
            {
                animator.SetTrigger("SpecialAttack");
            }
            else
            {
                animator.SetTrigger("Attack");
            }
        }

        nextAttackTime = Time.time + (1f / attackRate);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        if (animator != null && currentHp > 0)
        {
            animator.SetTrigger("Hurt");
        }

        if (!isEnraged && currentHp > 0 && currentHp <= (maxHp * 0.7f))
        {
            isEnraged = true;
            enemyMoveSpeed = enrageSpeed;

            if (animator != null)
            {
                animator.SetBool("isRun", true);
            }
        }
    }

    protected override void Die()
    {
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Collider2D enemyCollider = GetComponent<Collider2D>();
        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        this.enabled = false;
        Destroy(gameObject, deathDelay);
    }
}