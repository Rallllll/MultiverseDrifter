using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class AxeBoss : Enemy
{
    [Header("Axe Settings")]
    [SerializeField] private float attackRate = 1.5f;
    [SerializeField] private float hitDelay = 0.8f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float specialAttackRange = 1.8f;
    private float nextAttackTime = 0f;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Portal Settings")]
    public PortalController portalController;

    [Header("Boss Health Bar Settings")]
    [SerializeField] private Slider bossHealthSlider;

    [Header("Phase 2 Teleport Settings")]
    [SerializeField] private float teleportCooldown = 5f;
    [SerializeField] private GameObject teleportEffect;
    private float nextTeleportTime = 0f;
    private bool isTeleporting = false;

    [Header("Item Drop")]
    [SerializeField] private GameObject shieldItemPrefab;
    private bool hasDroppedItem = false;

    private void DealDamageToPlayer(float damage, bool isSpecialAttack = false)
    {
        if (player == null) return;

        PlayerShield shield = player.GetComponent<PlayerShield>();

        if (shield != null && shield.isInvincible)
        {
            Debug.Log("Boss: Player đang tàng hình, né đòn!");
            return;
        }

        if (shield != null && shield.IsActive())
        {
            if (isSpecialAttack)
            {
                Debug.Log("Boss: Chém trúng giáp, giáp vỡ!");
                shield.DeactivateShield();
            }
            else
            {
                shield.TryDeflectDamage();
                Debug.Log("Boss: Giáp chặn đòn!");
            }
        }
        else
        {
            player.TakeDamage(damage);
        }
    }

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (portalController == null)
            portalController = FindFirstObjectByType<PortalController>();

        InitHealthBar();
    }

    private void InitHealthBar()
    {
        if (bossHealthSlider == null)
        {
            GameObject healthBarObj = GameObject.Find("BossHealthBar");
            if (healthBarObj != null)
                bossHealthSlider = healthBarObj.GetComponent<Slider>();
        }

        if (bossHealthSlider != null)
        {
            bossHealthSlider.gameObject.SetActive(true);
            bossHealthSlider.maxValue = maxHp;
            bossHealthSlider.value = currentHp;
        }
    }

    protected override void Update()
    {
        // 1. Logic Phase 2 (Rơi đồ + Teleport)
        if (currentHp <= maxHp * 0.5f)
        {
            if (!hasDroppedItem && shieldItemPrefab != null)
            {
                Instantiate(shieldItemPrefab, transform.position, Quaternion.identity);
                hasDroppedItem = true;
            }

            if (Time.time >= nextTeleportTime && !isTeleporting)
            {
                StartCoroutine(TeleportAndSlashRoutine());
                return;
            }
        }

        if (player == null || isStopped || isTeleporting) return;

        if (bossHealthSlider != null)
            bossHealthSlider.value = currentHp;

        // 2. Logic Vừa đi vừa đánh (Không cần dừng lại vẫn chém được)
        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance > 0.5f) // Đuổi theo Player
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemyMoveSpeed * Time.deltaTime);
            CustomFlip();
            if (animator != null) animator.SetBool("isWalk", true);
        }
        else
        {
            if (animator != null) animator.SetBool("isWalk", false);
        }

        // Tấn công khi đủ tầm, không cần dừng lại
        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            StartCoroutine(AxeAttackRoutine());
        }
    }

    private IEnumerator TeleportAndSlashRoutine()
    {
        isTeleporting = true;
        if (teleportEffect != null) Instantiate(teleportEffect, transform.position, Quaternion.identity);

        transform.position = player.transform.position + (Vector3.right * 1.2f);
        CustomFlip();

        if (teleportEffect != null) Instantiate(teleportEffect, transform.position, Quaternion.identity);
        if (animator != null) animator.SetTrigger("SpecialSlash");

        yield return new WaitForSeconds(hitDelay);

        if (player != null && Vector2.Distance(transform.position, player.transform.position) <= specialAttackRange)
        {
            DealDamageToPlayer(enterDamage * 1.5f, true);
        }

        nextTeleportTime = Time.time + teleportCooldown;
        isTeleporting = false;
    }

    private void CustomFlip()
    {
        if (player != null && spriteRenderer != null)
            spriteRenderer.flipX = player.transform.position.x > transform.position.x;
    }

    private IEnumerator AxeAttackRoutine()
    {
        nextAttackTime = Time.time + (1f / attackRate);
        if (animator != null) animator.SetTrigger("Attack");

        yield return new WaitForSeconds(hitDelay);

        if (player != null && Vector2.Distance(transform.position, player.transform.position) <= attackRange)
        {
            DealDamageToPlayer(enterDamage, false);
        }
    }

    protected override void Die()
    {
        if (bossHealthSlider != null) bossHealthSlider.gameObject.SetActive(false);
        GameManager.isMinotaurBossDefeated = true;

        if (portalController == null) portalController = FindFirstObjectByType<PortalController>();
        if (portalController != null) portalController.SwapPortals();

        StopAllCoroutines();
        StopMoving();

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        this.enabled = false;
        Destroy(gameObject, 0.5f);
    }
}