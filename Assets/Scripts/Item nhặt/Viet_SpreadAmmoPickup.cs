using UnityEngine;

public class Viet_SpreadAmmoPickup : MonoBehaviour
{
    [Header("Cấu hình Shotgun")]
    public GameObject shotgunBulletPrefab; // Chỗ này để kéo viên đạn mới của ông vào
    public float newFireRate = 1f; // Tốc độ nã đạn (1 giây/phát)

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Khi Player chạm vào Item
        if (collision.CompareTag("Player"))
        {
            Gun gunScript = collision.GetComponentInChildren<Gun>();

            if (gunScript != null)
            {
                // Gọi hàm của Gun gốc: Vừa đổi đạn mới, vừa bật chế độ bắn 3 tia
                gunScript.UpgradeGun(shotgunBulletPrefab, newFireRate);

                Debug.Log("Ăn Item thành công: Nâng cấp Shotgun 3 tia!");
                Destroy(gameObject); // Xóa cục Item đi
            }
        }
    }
}