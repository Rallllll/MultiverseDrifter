using UnityEngine;
using System.Collections; // BẮT BUỘC PHẢI THÊM DÒNG NÀY ĐỂ DÙNG HẸN GIỜ

public class BossRoomLock : MonoBehaviour
{
    [Header("Cấu hình Cửa")]
    public GameObject blockingWall;

    [Header("Cấu hình Boss")]
    public GameObject bossObject;

    [Header("Cấu hình Cutscene (Timeline/Video)")]
    public float videoDuration = 5f; 

    private bool isRoomActive = false;
    private bool isRoomCleared = false;

    [Header("Cấu hình Âm thanh Boss")] 
    public AudioSource introSource;
    public AudioSource loopSource;
    public AudioSource currentBGM;

    private void Start()
    {
        if (blockingWall != null)
        {
            blockingWall.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet") && !isRoomActive && !isRoomCleared)
        {
            // THAY ĐỔI: Gọi Coroutine thay vì gọi hàm bình thường
            StartCoroutine(StartBattleSequence());
        }
    }

    private void Update()
    {
        if (isRoomActive)
        {
            CheckBossStatus();
        }
    }

    IEnumerator StartBattleSequence()
    {
        isRoomActive = true;

        if (blockingWall != null)
        {
            blockingWall.SetActive(true);
        }
        Debug.Log("1. Cửa đã đóng! Đang chiếu Video Cutscene...");

        PlayBossMusic();
            
        yield return new WaitForSeconds(videoDuration);

        if (bossObject != null)
        {
            Boss bossScript = bossObject.GetComponent<Boss>();
            if (bossScript != null)
            {
                bossScript.WakeUpBoss();
            }
        }
        Debug.Log("2. Hết Video! Boss chính thức lao vào combat!");
    }

    private void PlayBossMusic()
    {
        // Tắt nhạc nền bên ngoài
        if (currentBGM != null) currentBGM.Stop();

        // Đảm bảo đã gán đủ AudioSource trong Inspector
        if (introSource != null && loopSource != null)
        {
            // Lấy dspTime của Unity + 0.2s để buff chống lag giật
            double startTime = AudioSettings.dspTime + 0.2;

            // Tính độ dài chuẩn xác của đoạn Intro
            double introDuration = (double)introSource.clip.samples / introSource.clip.frequency;

            // Hẹn giờ phát
            introSource.PlayScheduled(startTime);
            loopSource.PlayScheduled(startTime + introDuration);
        }
    }

    void CheckBossStatus()
    {
        if (bossObject == null)
        {
            FinishRoom();
        }
    }

    void FinishRoom()
    {
        isRoomActive = false;
        isRoomCleared = true;

        if (blockingWall != null)
        {
            blockingWall.SetActive(false);
        }

        if (introSource != null) introSource.Stop();
        if (loopSource != null) loopSource.Stop();

        Debug.Log("BOSS ĐÃ BỊ HẠ! Cửa phòng mở toang!");
        this.enabled = false;
    }
}