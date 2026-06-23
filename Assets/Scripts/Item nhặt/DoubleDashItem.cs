using UnityEngine;

public class DoubleDashItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem thằng vừa chạm vào có phải là Player không
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                // Kích hoạt nâng cấp
                playerScript.PickUpDoubleDash();

                // Ăn xong thì hủy hình ảnh cục item đi
                Destroy(gameObject);
            }
        }
    }
}