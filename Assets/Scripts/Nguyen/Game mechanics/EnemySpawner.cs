using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float timeBetweenSpawns = 2.0f;

    [Tooltip("Số lượng quái tối đa muốn sinh ra. Để 999 nếu muốn sinh vô tận.")]
    [SerializeField] private int maxEnemiesToSpawn = 10;

    [Header("Behavior Settings")]
    [Tooltip("Tích vào đây nếu muốn quái tự động tỉnh dậy và tấn công ngay khi sinh ra")]
    public bool autoWakeUp = true; // Công tắc bật/tắt hành vi đánh thức

    void Start()
    {
        StartCoroutine(SpawnEnemyCoroutine());
    }

    private IEnumerator SpawnEnemyCoroutine()
    {
        int currentSpawnCount = 0;

        while (currentSpawnCount < maxEnemiesToSpawn)
        {
            yield return new WaitForSeconds(timeBetweenSpawns);

            // Code bảo vệ: Báo lỗi nhẹ nhàng nếu bạn quên chưa nhập dữ liệu ở Inspector
            if (enemies.Length == 0 || spawnPoints.Length == 0)
            {
                Debug.LogWarning("Spawner chưa được gắn Quái (Enemies) hoặc Điểm sinh (Spawn Points)!");
                yield break; // Ngưng chạy để khỏi văng game
            }

            GameObject enemyPrefab = enemies[Random.Range(0, enemies.Length)];
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            // 1. Sinh ra quái
            GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            // 2. KIỂM TRA CÔNG TẮC
            if (autoWakeUp)
            {
                MiniSlime slime = spawnedEnemy.GetComponent<MiniSlime>();
                if (slime != null) slime.ActivateSlime();

                GlurchSlimeBoss boss = spawnedEnemy.GetComponent<GlurchSlimeBoss>();
                if (boss != null) boss.ActivateBoss();
            }

            currentSpawnCount++;
        }
    }
}