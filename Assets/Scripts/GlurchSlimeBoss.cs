using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GlurchSlimeBoss : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public float maxHealth = 1000f;
    private float currentHealth;

    [Header("UI")]
    [Tooltip("Kéo Slider thanh máu của Boss vào đây")]
    public Slider healthSlider;

    [Header("Movement & Jump")]
    public Transform player;
    public float jumpDuration = 0.6f;
    public float normalJumpDelay = 2.5f;
    public float enragedJumpDelay = 0.8f;
    public float maxJumpDistance = 5f;
    private float currentJumpDelay;

    [Header("Combat")]
    [Range(0f, 1f)] public float enrageHealthThreshold = 0.3f;
    public float damageRadius = 2.5f;
    public float jumpDamage = 30f;

    [Header("Enrage Spawns")]
    [Tooltip("Kéo Prefab của Mini Slime vào đây")]
    public GameObject miniSlimePrefab;
    [Tooltip("Khoảng cách từ Boss đến chỗ đệ tử sinh ra")]
    public float spawnRadius = 2f;

    [Header("Wall Collision & Physics")]
    public string wallTag = "Wall";
    public float bodyRadius = 1.5f;
    [SerializeField] private float safeMargin = 0.25f;
    [Range(0.1f, 1f)] public float squeezeFactor = 0.6f;

    [Header("Animation & Visuals")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public float chargeDuration = 0.4f;

    [Header("Loot & Events (Rơi đồ & Sự kiện)")]
    public GameObject portalDebrisPrefab;
    public GameObject inactiveTeleport;
    public GameObject activeTeleport;

    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip bossAttackSound;
    public AudioClip bossDeathSound;
    public AudioClip bossRoarSound;
    [Range(0f, 1f)] public float attackVolume = 1f;
    [Range(0f, 1f)] public float deathVolume = 1f;
    [Range(0f, 1f)] public float roarVolume = 1f;

    [Header("State")]
    private bool isJumping = false;
    private bool isEnraged = false;
    private bool isAwake = false;

    void Start()
    {
        if (GameManager.isSlimeBossDefeated)
        {
            if (activeTeleport != null) activeTeleport.SetActive(true);
            if (inactiveTeleport != null) inactiveTeleport.SetActive(false);
            Destroy(gameObject);
            return;
        }

        currentHealth = maxHealth;
        currentJumpDelay = normalJumpDelay;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            healthSlider.gameObject.SetActive(false);
        }

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        if (inactiveTeleport != null) inactiveTeleport.SetActive(true);
        if (activeTeleport != null) activeTeleport.SetActive(false);
    }

    public void ActivateBoss()
    {
        if (!isAwake)
        {
            isAwake = true;

            if (healthSlider != null)
            {
                healthSlider.gameObject.SetActive(true);
            }

            StartCoroutine(BossBehaviorLoop());
        }
    }

    IEnumerator BossBehaviorLoop()
    {
        yield return new WaitForSeconds(0.5f);

        while (isAwake)
        {
            if (!isJumping && player != null)
            {
                yield return StartCoroutine(PerformJump());
            }

            if (animator != null) animator.Play("BossIdle");

            yield return new WaitForSeconds(currentJumpDelay);
        }
    }

    private bool IsPathClear(Vector3 start, Vector2 direction, float distance, out float hitDistance)
    {
        hitDistance = distance;
        float squeezeRadius = bodyRadius * squeezeFactor;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(start, squeezeRadius, direction, distance);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && hit.collider.gameObject != this.gameObject)
            {
                if (hit.collider.CompareTag(wallTag))
                {
                    if (hit.distance <= 0.01f) continue;
                    hitDistance = hit.distance;
                    return false;
                }
            }
        }
        return true;
    }

    IEnumerator PerformJump()
    {
        isJumping = true;

        if (animator != null) animator.Play("BossCharge");
        yield return new WaitForSeconds(chargeDuration);

        if (animator != null) animator.Play("BossJump");

        Vector3 startPos = transform.position;
        Vector3 rawTargetPos = player.position;

        Vector2 directDirection = (rawTargetPos - startPos).normalized;
        float jumpDistance = Vector2.Distance(startPos, rawTargetPos);

        if (jumpDistance > maxJumpDistance) jumpDistance = maxJumpDistance;

        Vector3 finalTargetPos = startPos;

        bool originalQuerySetting = Physics2D.queriesStartInColliders;
        Physics2D.queriesStartInColliders = false;

        float absoluteMaxDistance = jumpDistance;
        bool isWallBlocking = false;

        float squeezeRadius = bodyRadius * squeezeFactor;

        RaycastHit2D[] straightHits = Physics2D.CircleCastAll(startPos, squeezeRadius, directDirection, jumpDistance);
        foreach (RaycastHit2D hit in straightHits)
        {
            if (hit.collider != null && hit.collider.gameObject != this.gameObject && hit.collider.CompareTag(wallTag))
            {
                if (hit.distance > 0.01f && hit.distance < absoluteMaxDistance)
                {
                    absoluteMaxDistance = Mathf.Max(0f, hit.distance - safeMargin);
                }

                if (hit.distance > 0.01f && hit.distance + squeezeRadius < jumpDistance)
                {
                    isWallBlocking = true;
                }
            }
        }

        if (!isWallBlocking)
        {
            finalTargetPos = startPos + (Vector3)(directDirection * absoluteMaxDistance);
        }
        else
        {
            bool foundClearPath = false;
            float[] anglesToTry = { 15f, -15f, 30f, -30f, 45f, -45f, 70f, -70f, 90f, -90f };

            foreach (float angle in anglesToTry)
            {
                Vector2 rotatedDir = Quaternion.Euler(0, 0, angle) * directDirection;

                if (IsPathClear(startPos, rotatedDir, jumpDistance, out float altHitDistance))
                {
                    float finalAltDist = Mathf.Min(jumpDistance, altHitDistance - safeMargin);
                    finalTargetPos = startPos + (Vector3)(rotatedDir * Mathf.Max(0f, finalAltDist));
                    foundClearPath = true;
                    break;
                }
            }

            if (!foundClearPath)
            {
                finalTargetPos = startPos + (Vector3)(directDirection * absoluteMaxDistance);
            }
        }

        Physics2D.queriesStartInColliders = originalQuerySetting;

        float elapsedTime = 0f;
        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector3.Lerp(startPos, finalTargetPos, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = finalTargetPos;

        Land();

        isJumping = false;
    }

    void Land()
    {
        if (audioSource != null && bossAttackSound != null)
            audioSource.PlayOneShot(bossAttackSound, attackVolume);

        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, damageRadius);
        foreach (Collider2D hit in hitObjects)
        {
            if (hit.CompareTag("Player"))
            {
                Player playerScript = hit.GetComponent<Player>();
                if (playerScript != null)
                {
                    playerScript.TakeDamage(jumpDamage);
                }
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        if (!isAwake) ActivateBoss();

        currentHealth -= amount;

        // Cập nhật giá trị thanh máu Slider khi nhận sát thương
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        StartCoroutine(FlashRed());

        if (!isEnraged && (currentHealth / maxHealth) <= enrageHealthThreshold)
        {
            EnterEnrageMode();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlashRed()
    {
        if (spriteRenderer != null)
        {
            Color currentColor = spriteRenderer.color;
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = currentColor;
        }
    }

    void EnterEnrageMode()
    {
        isEnraged = true;
        currentJumpDelay = enragedJumpDelay;
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.5f, 0.5f);

        if (audioSource != null && bossRoarSound != null)
            audioSource.PlayOneShot(bossRoarSound, roarVolume);

        if (miniSlimePrefab != null)
        {
            SpawnMiniSlimes(6);
        }
    }

    void SpawnMiniSlimes(int count)
    {
        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float currentAngle = i * angleStep;
            Vector2 spawnDirection = new Vector2(Mathf.Cos(currentAngle * Mathf.Deg2Rad), Mathf.Sin(currentAngle * Mathf.Deg2Rad));
            Vector3 spawnPosition = transform.position + (Vector3)(spawnDirection * spawnRadius);

            GameObject spawnedSlime = Instantiate(miniSlimePrefab, spawnPosition, Quaternion.identity);

            MiniSlime slimeScript = spawnedSlime.GetComponent<MiniSlime>();
            if (slimeScript != null)
            {
                slimeScript.ActivateSlime();
            }
        }
    }

    void Die()
    {
        isAwake = false;
        StopAllCoroutines();

        if (healthSlider != null)
        {
            healthSlider.gameObject.SetActive(false);
        }

        if (audioSource != null && bossDeathSound != null)
            audioSource.PlayOneShot(bossDeathSound, deathVolume);

        GameManager.isSlimeBossDefeated = true;

        if (portalDebrisPrefab != null)
            Instantiate(portalDebrisPrefab, transform.position, Quaternion.identity);

        if (inactiveTeleport != null)
            Destroy(inactiveTeleport);

        if (activeTeleport != null)
        {
            activeTeleport.SetActive(true);
            Debug.Log("Boss chết! Đài cũ đã vỡ, Cổng Teleport mới đã mở.");
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        StartCoroutine(PlayDeathAnimationThenDestroy());
    }

    IEnumerator PlayDeathAnimationThenDestroy()
    {
        if (animator != null)
        {
            animator.Play("BossDie");

            // Đợi 2 frame để Unity kịp chuyển sang state BossDie
            yield return null;
            yield return null;

            // Đọc độ dài thực của clip BossDie rồi chờ hết
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            yield return new WaitForSeconds(stateInfo.length);
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, bodyRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, bodyRadius * squeezeFactor);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}