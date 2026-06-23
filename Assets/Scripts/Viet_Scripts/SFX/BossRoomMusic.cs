// File: BossRoomMusic.cs
using UnityEngine;

public class BossRoomMusic : MonoBehaviour
{
    // Gán vào cùng GameObject với RoomController của phòng Boss
    // Không cần BoxCollider2D riêng vì dùng chung trigger với RoomController

    private RoomController roomController;
    private bool bossMusicsPlaying = false;

    void Awake()
    {
        roomController = GetComponent<RoomController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !bossMusicsPlaying)
        {
            bossMusicsPlaying = true;

            // Dừng nhạc thường trước rồi mới phát nhạc boss
            // Tránh 2 nhạc chồng nhau gây giật
            if (BackgroundMusicManager.Instance != null)
                BackgroundMusicManager.Instance.PlayBossMusic();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            bossMusicsPlaying = false;

            if (BackgroundMusicManager.Instance != null)
                BackgroundMusicManager.Instance.PlayNormalMusic();
        }
    }
}