using System.Collections;
using UnityEngine;

public class MiniSlime : Enemy
{
    [Header("Movement & Jump")]
    public float jumpDuration = 0.4f;
    public float jumpDelay = 1.5f;
    public float maxJumpDistance = 3f;
    public float chargeDuration = 0.2f;

    [Header("Combat")]
    public float damageRadius = 0.8f;
    public float jumpDamage = 10f;

    [Header("Wall Collision & Physics")]
    public string wallTag = "Wall";
    public float bodyRadius = 0.5f;
    [SerializeField] private float safeMargin = 0.15f;
    [Range(0.1f, 1f)] public float squeezeFactor = 0.6f;

    [Header("Animation & Visuals")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public float deathDuration = 0.5f;

    // ✅ THÊM MỚI: Audio
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip slimeAttackSound;  // Kéo clip "Slime_attack" vào đây
    public AudioClip slimeDeathSound;   // Kéo clip "Slime_death" vào đây

    [Header("State")]
    private bool isJumping = false;
    private bool isAwake = false;

    protected override void Start()
    {
        base.Start();

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        // ✅ THÊM MỚI: Tự lấy AudioSource nếu chưa gán
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        ActivateSlime();
    }

    protected override void Update()
    {
        if (!isJumping && isAwake)
        {
            SeparateFromOtherEnemies();
        }
    }

    void SeparateFromOtherEnemies()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, bodyRadius);
        foreach (Collider2D hit in hitColliders)
        {
            if (hit.gameObject != gameObject && hit.CompareTag("Enemy"))
            {
                Vector3 direction = transform.position - hit.transform.position;
                float distance = direction.magnitude;

                if (distance < bodyRadius && distance > 0)
                {
                    float pushForce = (bodyRadius - distance) * 2f;
                    transform.position += (direction.normalized * pushForce * Time.deltaTime);
                }
            }
        }
    }

    public void ActivateSlime()
    {
        if (!isAwake)
        {
            isAwake = true;
            StartCoroutine(SlimeBehaviorLoop());
        }
    }

    IEnumerator SlimeBehaviorLoop()
    {
        yield return new WaitForSeconds(0.2f);

        while (isAwake && currentHp > 0)
        {
            if (!isJumping && player != null)
            {
                yield return StartCoroutine(PerformJump());
            }

            if (animator != null) animator.Play("SlimeIdle");

            yield return new WaitForSeconds(jumpDelay);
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

        if (animator != null) animator.Play("SlimeCharge");
        yield return new WaitForSeconds(chargeDuration);

        if (animator != null) animator.Play("SlimeJump");

        Vector3 startPos = transform.position;
        Vector2 randomOffset = Random.insideUnitCircle * 1.5f;
        Vector3 rawTargetPos = player.transform.position + (Vector3)randomOffset;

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
        // ✅ THÊM MỚI: Phát sound khi đáp xuống đất
        if (audioSource != null && slimeAttackSound != null)
            audioSource.PlayOneShot(slimeAttackSound);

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

    protected override void Die()
    {
        isAwake = false;
        StopAllCoroutines();

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (animator != null) animator.Play("SlimeDie");

        // ✅ THÊM MỚI: Phát sound khi chết
        if (audioSource != null && slimeDeathSound != null)
            audioSource.PlayOneShot(slimeDeathSound);

        Destroy(gameObject, deathDuration);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, bodyRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, bodyRadius * squeezeFactor);
    }
}