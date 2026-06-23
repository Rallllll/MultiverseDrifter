using UnityEngine;

public class BossRoomTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Khi Player bước vào vùng này
        if (collision.CompareTag("Player"))
        {
            MusicManager.instance.PlayBossMusic();
            // Tự hủy cái Trigger sau khi nhạc đã đổi để đỡ bị gọi lại liên tục
            Destroy(gameObject);
        }
    }
}