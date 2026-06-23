using System.Collections.Generic;
using UnityEngine;

// Tạo một danh sách lựa chọn để hiển thị trên Inspector
public enum BossType
{
    SlimeBoss,
    VampireBoss,
    // Sau này bạn có thêm Boss Rồng thì gõ thêm: DragonBoss
}

public class DeactivateIfBossDead : MonoBehaviour
{
    [Header("Cài đặt loại Boss cần kiểm tra")]
    [Tooltip("Chọn loại Boss tương ứng với Map hiện tại")]
    public BossType bossTypeToCheck;

    [Header("Triggers to Disable")]
    [Tooltip("Kéo các GameObject chứa script triệu hồi quái (hoặc vùng cảm biến) vào đây")]
    public List<GameObject> triggersToDeactivate;

    [Header("Boss Object")]
    [Tooltip("Kéo GameObject của con Boss trên Scene vào đây để xóa nó (Nếu có)")]
    public GameObject bossToDestroy;

    void Start()
    {
        bool isBossDead = false;

        // Kiểm tra đúng biến trong GameManager dựa trên lựa chọn ở Inspector
        switch (bossTypeToCheck)
        {
            case BossType.SlimeBoss:
                isBossDead = GameManager.isSlimeBossDefeated;
                break;

            case BossType.VampireBoss:
                isBossDead = GameManager.isVampireBossDefeated;
                break;
        }

        // Nếu Boss của khu vực này đã chết
        if (isBossDead)
        {
            Debug.Log("Khu vực " + bossTypeToCheck.ToString() + " đã an toàn! Đang dọn dẹp...");

            // 1. Tắt toàn bộ các trigger/spawner sinh quái
            foreach (GameObject trigger in triggersToDeactivate)
            {
                if (trigger != null)
                {
                    trigger.SetActive(false);
                }
            }

            // 2. Xóa sổ con Boss trên Scene
            if (bossToDestroy != null)
            {
                Destroy(bossToDestroy);
            }

            // 3. Xóa luôn quản lý này cho nhẹ RAM
            Destroy(gameObject);
        }
    }
}