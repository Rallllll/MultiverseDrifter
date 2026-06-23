using UnityEngine;

public class Máu : MonoBehaviour
{
    [Header("Heal Settings")]
    [SerializeField] private float healPercentage = 0.1f; // 0.1f = 10% máu tối đa

    // Hàm kích hoạt khi có thứ chạm vào cục máu
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đứa chạm vào có mang thẻ "Player" không
        if (collision.CompareTag("Player"))
        {
            // Lôi script Player ra để làm việc
            Player playerScript = collision.GetComponent<Player>();

            if (playerScript != null)
            {
                // Thay số vào công thức: 10% của máu tối đa
                float healAmount = playerScript.maxHp * healPercentage;

                // Bơm máu vào người Player
                playerScript.Heal(healAmount);

                // Ăn xong thì tự hủy cục máu trên map
                Destroy(gameObject);
            }
        }
    }
}