using UnityEngine;

public class ShieldItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra đúng là Player (Nhớ đảm bảo con Player của mày Tag là "Player")
        if (collision.CompareTag("Player"))
        {
            // "Gọi" cái bộ não PlayerShield trên người nó
            PlayerShield shieldBrain = collision.GetComponent<PlayerShield>();

            if (shieldBrain != null)
            {
                shieldBrain.ActivateShield(); // Bật lệnh lên
                Destroy(gameObject);          // Xóa cục item trên bản đồ
            }
        }
    }
}