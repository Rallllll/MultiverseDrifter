using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyWave
{
    public string waveName = "Wave 1";
    public List<GameObject> enemiesToSpawn;
}

public class RoomDoorController : MonoBehaviour
{
    [Header("Door Settings")]
    public List<GameObject> solidWalls;

    [Header("Wave Settings")]
    public List<Transform> spawnPoints;
    public List<EnemyWave> waves;

    [Header("Reward (Tùy chọn)")]
    public GameObject clearReward;

    private int currentWaveIndex = 0;
    private bool isLocked = false;
    private bool isRoomCleared = false;

    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        // Tắt tường và phần thưởng ban đầu
        foreach (GameObject wall in solidWalls) if (wall != null) wall.SetActive(false);
        if (clearReward != null) clearReward.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isLocked && !isRoomCleared && collision.CompareTag("Player"))
        {
            LockRoomAndStart();
        }
    }

    void LockRoomAndStart()
    {
        isLocked = true;
        foreach (GameObject wall in solidWalls) if (wall != null) wall.SetActive(true);

        Debug.Log("Cửa đã đóng! Bắt đầu sinh quái...");
        StartCoroutine(StartWave());
    }

    IEnumerator StartWave()
    {
        yield return new WaitForSeconds(1f);

        EnemyWave currentWave = waves[currentWaveIndex];
        Debug.Log("Đang chạy: " + currentWave.waveName);

        // [MỚI] Tạo một danh sách TẠM THỜI chứa các điểm sinh quái cho đợt này
        List<Transform> availableSpawnPoints = new List<Transform>(spawnPoints);

        foreach (GameObject enemyPrefab in currentWave.enemiesToSpawn)
        {
            // Kiểm tra xem còn điểm sinh nào trống không
            if (enemyPrefab != null && availableSpawnPoints.Count > 0)
            {
                // Chọn ngẫu nhiên 1 điểm TỪ DANH SÁCH TẠM
                int randomIndex = Random.Range(0, availableSpawnPoints.Count);
                Transform chosenSpawnPoint = availableSpawnPoints[randomIndex];

                // Xóa điểm đó khỏi danh sách tạm để con quái sau không dẫm vào
                availableSpawnPoints.RemoveAt(randomIndex);

                // Tạo ra con quái
                GameObject spawnedEnemy = Instantiate(enemyPrefab, chosenSpawnPoint.position, Quaternion.identity);
                activeEnemies.Add(spawnedEnemy);

                WakeUpEnemy(spawnedEnemy);
            }
            else if (availableSpawnPoints.Count == 0)
            {
                // Cảnh báo nếu bạn nhét số lượng quái nhiều hơn số điểm sinh
                Debug.LogWarning("Wave " + currentWave.waveName + " có nhiều quái hơn số lỗ sinh! Những con quái dư sẽ bị hủy.");
                break;
            }
        }
    }

    void WakeUpEnemy(GameObject enemy)
    {
        MiniSlime slime = enemy.GetComponent<MiniSlime>();
        if (slime != null) slime.ActivateSlime();

        GlurchSlimeBoss boss = enemy.GetComponent<GlurchSlimeBoss>();
        if (boss != null) boss.ActivateBoss();
    }

    void Update()
    {
        if (isLocked && !isRoomCleared)
        {
            CheckWaveProgress();
        }
    }

    void CheckWaveProgress()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);

        if (activeEnemies.Count == 0)
        {
            currentWaveIndex++;

            if (currentWaveIndex < waves.Count)
            {
                StartCoroutine(StartWave());
            }
            else
            {
                UnlockRoom();
            }
        }
    }

    void UnlockRoom()
    {
        isRoomCleared = true;
        isLocked = false;

        foreach (GameObject wall in solidWalls) if (wall != null) wall.SetActive(false);
        if (clearReward != null) clearReward.SetActive(true);

        Debug.Log("Phòng đã được dọn sạch hoàn toàn!");
    }
}