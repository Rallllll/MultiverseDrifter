using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f; // Đã sửa thành public cho Bẫy Độc dùng
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("Health")]
    public float maxHp = 100f; // Đã sửa thành public
    public float currentHp;    // Đã sửa thành public
    [SerializeField] private HealthBar healthBarUI;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 3f;

    private bool isDashing = false;
    private bool isInvincible = false;
    private float nextDashTime = 0f;

    [Header("Hit Effect")]
    [SerializeField] private float flashDuration = 0.15f;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("UI Effects")]
    public GameObject poisonOverlay; // Bổ sung biến chứa màn hình mờ ảo của bẫy

    private int originalLayer;
    private int dashingLayer;

    // --- BIẾN CHO KNOCKBACK ---
    private bool isKnockedBack = false;

    // --- BIẾN CHO ÂM THANH BƯỚC CHÂN ---
    private float footstepTimer = 0f;
    private float footstepInterval = 0.3f; // Cứ 0.3 giây phát tiếng bước chân 1 lần

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        currentHp = maxHp;
        UpdateHpBar();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        originalLayer = gameObject.layer;
        dashingLayer = LayerMask.NameToLayer("Dashing");

        // Đảm bảo vừa vào game thì màn hình mờ ảo bị tắt đi
        if (poisonOverlay != null)
        {
            poisonOverlay.SetActive(false);
        }
    }

    void Update()
    {
        // Khóa di chuyển nếu đang lướt HOẶC đang bị quái đẩy văng
        if (isDashing || isKnockedBack) return;

        MovePlayer();
        HandleDash();
    }

    void MovePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;

        if (playerInput.x < 0) spriteRenderer.flipX = true;
        else if (playerInput.x > 0) spriteRenderer.flipX = false;

        if (playerInput != Vector2.zero)
        {
            if (animator != null) animator.SetBool("isRun", true);

            // --- ÂM THANH BƯỚC CHÂN ---
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                if (SoundManager.Instance != null) SoundManager.Instance.PlayFootstepSound();
                footstepTimer = footstepInterval; // Reset lại đồng hồ
            }
        }
        else
        {
            if (animator != null) animator.SetBool("isRun", false);

            // --- RESET ÂM THANH BƯỚC CHÂN ---
            footstepTimer = 0f; // Reset về 0 khi đứng im để lần đi tới kêu ngay lập tức
        }
    }

    void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextDashTime)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        isInvincible = true;

        // --- ÂM THANH LƯỚT ---
        if (SoundManager.Instance != null) SoundManager.Instance.PlayDashSound();

        nextDashTime = Time.time + dashCooldown;

        gameObject.layer = dashingLayer;

        Vector2 dashDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (dashDirection == Vector2.zero)
        {
            dashDirection = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        }

        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        isInvincible = false;
        rb.linearVelocity = Vector2.zero;

        gameObject.layer = originalLayer;
    }

    public void TakeDamage(float damage)
    {
        if (isInvincible) return;

        // --- ÂM THANH BỊ TRÚNG ĐÒN ---
        if (SoundManager.Instance != null) SoundManager.Instance.PlayPlayerHitSound();

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();

        if (spriteRenderer != null)
        {
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRedRoutine());
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRedRoutine()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    public void Heal(float healValue)
    {
        if (currentHp < maxHp)
        {
            currentHp += healValue;
            currentHp = Mathf.Min(currentHp, maxHp);
            UpdateHpBar();
        }
    }

    private void Die()
    {
        // Tắt hoàn toàn Player trên màn hình, nhưng vẫn giữ nó trong bộ nhớ
        // Quái vật sẽ không bị lỗi khi lỡ gọi đến nó nữa
        gameObject.SetActive(false);

        GameplayUIManager uiManager = FindFirstObjectByType<GameplayUIManager>();
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    private void UpdateHpBar()
    {
        if (healthBarUI != null)
        {
            // Gửi số máu sang cho file UI Toolkit xử lý đổi ảnh
            healthBarUI.UpdateHealthUI(currentHp, maxHp);
        }
    }

    public void PickUpDoubleDash()
    {
        // Cập nhật biến số lượng dash của Player lên 2 hoặc bật cờ (bool) cho phép dash đôi
        // Ví dụ: maxDashCount = 2; hoặc canDoubleDash = true;

        Debug.Log("Player đã nhặt được item Double Dash!");
    }

    // ==========================================
    // --- XỬ LÝ KNOCKBACK ---
    // ==========================================

    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        if (isInvincible) return;

        StartCoroutine(KnockbackRoutine(direction, force, duration));
    }

    private IEnumerator KnockbackRoutine(Vector2 direction, float force, float duration)
    {
        isKnockedBack = true;

        // Vô hiệu hóa input của người chơi và ép vận tốc văng đi theo hướng của quái
        rb.linearVelocity = direction * force;

        // Chờ hết thời gian bị đẩy lùi
        yield return new WaitForSeconds(duration);

        // Trả lại quyền điều khiển
        isKnockedBack = false;
        rb.linearVelocity = Vector2.zero;
    }

    // ==========================================
    // --- HỖ TRỢ HIỂN THỊ UI ---
    // ==========================================
    public float GetDashCooldownProgress()
    {
        // Tính toán tỷ lệ hồi chiêu từ 0 đến 1 để UI dễ dàng lấp đầy vòng tròn
        float remaining = nextDashTime - Time.time;
        if (remaining <= 0) return 0;
        return remaining / dashCooldown ;
    }
}