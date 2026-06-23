using UnityEngine;
using System.Collections;

public class BasicEnemy : Enemy
{
    [Header("Attack Settings")]
    [SerializeField] private float attackDelay = 0.4f;    // Độ trễ trước khi đấm
    [SerializeField] private float attackCooldown = 1.5f; // Thời gian nghỉ giữa 2 cú đánh
    private float nextAttackTime = 0f;

    private bool isAttacking = false;

    // Đã xóa myAnimator và hàm Start() vì sẽ dùng lại baseAnimator của lớp cha (Enemy.cs)

    protected override void Update()
    {
        // --- CHẶN TRẠNG THÁI: Nếu đã hết máu (đang chờ chết) thì không làm gì cả ---
        if (currentHp <= 0) return;

        // Chỉ đi bộ đuổi theo Player nếu KHÔNG TRONG TRẠNG THÁI VUNG TAY ĐÁNH
        if (!isAttacking)
        {
            base.Update();
        }

        // --- CƠ CHẾ ĐO KHOẢNG CÁCH MỚI ---
        if (player != null && !isStopped)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);

            // Nếu Player đứng trong tầm đánh (bằng stopDistance hoặc nhích hơn xíu)
            if (distance <= stopDistance + 0.2f)
            {
                // Nếu đã hồi chiêu xong và không bận đánh
                if (Time.time >= nextAttackTime && !isAttacking)
                {
                    StartCoroutine(AttackRoutine());
                }
            }
        }
    }

    // --- COROUTINE: QUÁ TRÌNH TUNG ĐÒN ---
    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // Dùng baseAnimator được kế thừa từ lớp cha Enemy.cs
        if (baseAnimator != null) baseAnimator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackDelay);

        // Lúc đấm xuống, đo lại khoảng cách xem Player có lướt (Dash) đi mất chưa
        // THÊM: Kiểm tra thêm currentHp > 0 để lỡ quái đang giơ tay đấm mà bị bắn chết thì cú đấm bị hủy
        if (player != null && currentHp > 0)
        {
            float distanceNow = Vector2.Distance(transform.position, player.transform.position);

            // Nếu Player vẫn đứng trong tầm vung tay
            if (distanceNow <= stopDistance + 0.5f)
            {
                // --- SỬA Ở ĐÂY: Vừa gây sát thương vừa sút văng Player ---
                DamageAndKnockbackPlayer(enterDamage);
                Debug.Log("Basic Enemy đã đấm trúng và hất văng Player!");
            }
        }

        nextAttackTime = Time.time + attackCooldown;

        yield return new WaitForSeconds(0.2f);
        isAttacking = false;
    }

    // ==================================================
    // --- GHI ĐÈ HÀM CHẾT ĐỘC LẬP CHO BASIC ENEMY ---
    // ==================================================
    protected override void Die()
    {
        // 1. Dừng đi bộ (Gọi hàm mượn từ class cha)
        StopMoving();

        // 2. Chạy Animation chết
        if (baseAnimator != null)
        {
            baseAnimator.SetTrigger("Die");
        }

        // 3. Tắt Collider ngay lập tức để xác quái không cản đường đạn bay và Player
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 4. Dừng tắt cả các Coroutine (Ngắt ngay lập tức nếu nó đang trong lúc giơ tay đấm)
        StopAllCoroutines();

        // 5. Vô hiệu hóa script này để nó không còn chạy Update() nữa
        this.enabled = false;

        // 6. Xóa sổ GameObject sau 1 giây delay
        Destroy(gameObject, 1f);
    }
}