using UnityEngine;
using System.Collections;

public class DraculaBoss : Enemy
{
    [Header("Boss Core Settings")]
    [SerializeField] private float skillCooldown = 6f; // Thời gian chờ giữa 2 lần tung chiêu
    private Rigidbody2D rb;
    private Animator animator;
    private bool isCastingSkill = false; // Cờ chặn di chuyển khi đang dùng chiêu
    private bool isDashing = false;      // Cờ nhận diện trạng thái lướt gây sát thương

    [Header("Skill 1: Dash")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float dashDamage = 20f;

    [Header("Skill 2: Blood Projectiles")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int numberOfProjectiles = 8;

    [Header("Skill 3: Spawn Minions")]
    [SerializeField] private GameObject vampireMinionPrefab;
    [SerializeField] private int minionCount = 3;

    [Header("Portal Settings")]
    [Tooltip("Cổng hỏng (Trang trí lúc đánh Boss)")]
    [SerializeField] private GameObject inactiveTeleport;
    [Tooltip("Cổng thật (Hiện ra sau khi Boss chết)")]
    [SerializeField] private GameObject activeTeleport;

    [Header("Boss Audio Settings")]
    [Tooltip("Âm thanh gầm/xuất hiện riêng của Boss (Nếu có, không có thì bỏ trống)")]
    [SerializeField] private AudioClip bossSpawnRoarSFX;

    [Tooltip("Nhạc nền khi đánh Boss (Nổi lên lúc bắt đầu)")]
    [SerializeField] private AudioClip bossFightBGM;

    [Tooltip("Nhạc nền trả lại sau khi giết xong Boss")]
    [SerializeField] private AudioClip normalStageBGM;

    protected override void Start()
    {
        // --- KIỂM TRA TRẠNG THÁI PHÒNG TRƯỚC KHI KHỞI TẠO ---
        if (GameManager.isVampireBossDefeated)
        {
            if (inactiveTeleport != null) inactiveTeleport.SetActive(false);
            if (activeTeleport != null) activeTeleport.SetActive(true);
            Destroy(gameObject);
            return;
        }

        base.Start(); // Lấy player và khởi tạo máu từ lớp cha
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (inactiveTeleport != null) inactiveTeleport.SetActive(true);
        if (activeTeleport != null) activeTeleport.SetActive(false);

        // --- KÍCH HOẠT ÂM THANH KHI SPAWN ---
        if (SoundManager.Instance != null)
        {
            // SỬA: Chạy nhạc nền Boss bằng hệ thống CustomBGM mới
            if (bossFightBGM != null)
            {
                SoundManager.Instance.PlayCustomBGM(bossFightBGM);
            }

            if (bossSpawnRoarSFX != null)
            {
                AudioSource sfxSource = SoundManager.Instance.GetComponent<AudioSource>();
                if (sfxSource != null)
                {
                    sfxSource.PlayOneShot(bossSpawnRoarSFX);
                }
            }
        }

        StartCoroutine(BossLogicRoutine());
    }

    protected override void Update()
    {
        if (player != null && !isCastingSkill)
        {
            // 1. Tính toán khoảng cách hiện tại giữa Boss và Player
            float distance = Vector2.Distance(transform.position, player.transform.position);

            // 2. Chỉ di chuyển nếu khoảng cách lớn hơn mức cho phép (stopDistance)
            if (distance > stopDistance)
            {
                if (animator != null) animator.SetBool("isWalk", true);

                FlipEnemy();
                Vector2 direction = (player.transform.position - transform.position).normalized;
                rb.linearVelocity = direction * enemyMoveSpeed;
            }
            // 3. Nếu đã tiến đến đủ gần, ra lệnh cho Boss dừng lại đứng yên
            else
            {
                if (animator != null) animator.SetBool("isWalk", false);
                rb.linearVelocity = Vector2.zero; // Phanh lại ngay lập tức
            }
        }
        else
        {
            if (animator != null) animator.SetBool("isWalk", false);
        }
    }

    // --- VÒNG LẶP KỸ NĂNG CHÍNH ---
    private IEnumerator BossLogicRoutine()
    {
        yield return new WaitForSeconds(2f);

        while (currentHp > 0)
        {
            if (player != null)
            {
                isCastingSkill = true;
                rb.linearVelocity = Vector2.zero;

                int randomSkill = Random.Range(0, 3);

                switch (randomSkill)
                {
                    case 0:
                        yield return StartCoroutine(DashSkill());
                        break;
                    case 1:
                        ShootProjectilesSkill();
                        break;
                    case 2:
                        SpawnMinionsSkill();
                        break;
                }

                yield return new WaitForSeconds(0.5f);
                isCastingSkill = false;
            }

            yield return new WaitForSeconds(skillCooldown);
        }
    }

    // --- CHIÊU 1: LƯỚT GÂY SÁT THƯƠNG ---
    private IEnumerator DashSkill()
    {
        if (animator != null) animator.SetTrigger("DashAttack");

        isDashing = true;

        Vector2 dashDir = (player.transform.position - transform.position).normalized;
        rb.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;
        isDashing = false;
    }

    // --- CỤM XỬ LÝ SÁT THƯƠNG DASH BAO TRỌN Ổ ---
    private void DamagePlayerIfDashing(GameObject obj)
    {
        if (isDashing && obj.CompareTag("Player"))
        {
            // --- SỬA Ở ĐÂY: Sử dụng hàm dùng chung từ Enemy.cs để kích hoạt lực đẩy lùi ---
            DamageAndKnockbackPlayer(dashDamage);
            Debug.Log("Dracula đã húc văng Player bằng chiêu Dash!");

            isDashing = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) => DamagePlayerIfDashing(collision.gameObject);
    private void OnCollisionStay2D(Collision2D collision) => DamagePlayerIfDashing(collision.gameObject);
    private void OnTriggerEnter2D(Collider2D collision) => DamagePlayerIfDashing(collision.gameObject);
    private void OnTriggerStay2D(Collider2D collision) => DamagePlayerIfDashing(collision.gameObject);

    // --- CHIÊU 2: BẮN ĐẠN XUNG QUANH ---
    private void ShootProjectilesSkill()
    {
        if (animator != null) animator.SetTrigger("RangedAttack");

        if (projectilePrefab == null) return;

        float angleStep = 360f / numberOfProjectiles;
        float angle = 0f;

        for (int i = 0; i < numberOfProjectiles; i++)
        {
            Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            Instantiate(projectilePrefab, transform.position, rotation);
            angle += angleStep;
        }
    }

    // --- CHIÊU 3: GỌI ĐỆ TỬ ---
    private void SpawnMinionsSkill()
    {
        if (animator != null) animator.SetTrigger("RangedAttack");

        if (vampireMinionPrefab == null) return;

        for (int i = 0; i < minionCount; i++)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f), 0);
            Instantiate(vampireMinionPrefab, transform.position + randomOffset, Quaternion.identity);
        }
    }

    // --- XỬ LÝ KHI CHẾT ---
    protected override void Die()
    {
        GameManager.isVampireBossDefeated = true;
        if (animator != null) animator.SetTrigger("Die");

        PortalController portalController = Object.FindFirstObjectByType<PortalController>();
        if (portalController != null)
        {
            portalController.SwapPortals();
        }

        // --- SỬA: TRẢ LẠI NHẠC PHÒNG BÌNH THƯỜNG KHI BOSS CHẾT ---
        if (SoundManager.Instance != null)
        {
            if (normalStageBGM != null)
            {
                SoundManager.Instance.PlayCustomBGM(normalStageBGM);
            }
            else
            {
                SoundManager.Instance.StopBGM();
            }
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        StopAllCoroutines();
        rb.linearVelocity = Vector2.zero;
        this.enabled = false;

        Destroy(gameObject, 2f);
    }
}