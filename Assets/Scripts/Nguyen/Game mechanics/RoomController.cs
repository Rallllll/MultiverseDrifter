using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine; // Cập nhật Namespace mới của Unity 6

public class RoomController : MonoBehaviour
{
    [Header("Cấu hình UI")]
    [Tooltip("Tên hoặc số của phòng chơi, ví dụ: 1-1, 1-2")]
    [SerializeField] private string roomName = "1-1";

    [Header("Cấu hình Cửa / Block chặn")]
    [SerializeField] private GameObject[] doorBlocks;

    [Header("Cấu hình Quái vật & Wave")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int totalWaves = 3;
    [SerializeField] private int minEnemiesPerWave = 5;
    [SerializeField] private int maxEnemiesPerWave = 7;

    [Header("Cấu hình Camera (Unity 6)")]
    [Tooltip("Kéo thả CinemachineCamera từ Hierarchy vào đây (Khuyến nghị)")]
    [SerializeField] private CinemachineCamera vCam; // Cập nhật tên Component mới
    [Tooltip("Kích thước Lens (Orthographic Size) mong muốn khi vào phòng này")]
    [SerializeField] private float targetCameraSize = 5f;
    [Tooltip("Tốc độ zoom mượt (càng lớn zoom càng nhanh)")]
    [SerializeField] private float zoomSpeed = 3f;

    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private bool isRoomTriggered = false;
    private bool isRoomCleared = false;
    private int currentWave = 0;
    private Coroutine zoomCoroutine;

    private void Start()
    {
        SetDoorsActive(false);

        // Cập nhật hàm tìm kiếm mới nhất của Unity 6 (FindFirstObjectByType thay cho FindObjectOfType)
        if (vCam == null)
        {
            vCam = Object.FindFirstObjectByType<CinemachineCamera>();
            if (vCam == null)
            {
                Debug.LogWarning("Không tìm thấy CinemachineCamera trong Scene! Hãy kéo thả thủ công vào Inspector.");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isRoomTriggered)
        {
            TriggerRoomLockdown();
        }
    }

    private void TriggerRoomLockdown()
    {
        isRoomTriggered = true;
        SetDoorsActive(true);


        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowRoomDisplay(roomName);
        }

        // KÍCH HOẠT ZOOM CAMERA
        if (vCam != null)
        {
            if (zoomCoroutine != null)
            {
                StopCoroutine(zoomCoroutine);
            }
            zoomCoroutine = StartCoroutine(SmoothZoomCamera());
        }

        StartNextWave();
    }

    // --- COROUTINE: ZOOM MƯỢT MÀ (CẬP NHẬT CHO UNITY 6) ---
    private IEnumerator SmoothZoomCamera()
    {
        // Lấy cấu hình Lens hiện tại
        LensSettings currentLens = vCam.Lens;

        while (Mathf.Abs(currentLens.OrthographicSize - targetCameraSize) > 0.01f)
        {
            // Cập nhật liên tục cấu hình Lens
            currentLens = vCam.Lens;

            // Tính toán Size mới
            currentLens.OrthographicSize = Mathf.Lerp(currentLens.OrthographicSize, targetCameraSize, Time.deltaTime * zoomSpeed);

            // Gán ngược Lens đã sửa vào Camera
            vCam.Lens = currentLens;

            yield return null;
        }

        // Đảm bảo set chính xác số cuối cùng khi vòng lặp kết thúc
        currentLens = vCam.Lens;
        currentLens.OrthographicSize = targetCameraSize;
        vCam.Lens = currentLens;
    }

    private void StartNextWave()
    {
        currentWave++;
        spawnedEnemies.Clear();

        int enemyCount = Random.Range(minEnemiesPerWave, maxEnemiesPerWave + 1);

        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0) return;

        for (int i = 0; i < enemyCount; i++)
        {
            int randomEnemyIndex = Random.Range(0, enemyPrefabs.Length);
            GameObject randomEnemyPrefab = enemyPrefabs[randomEnemyIndex];

            int randomSpawnIndex = Random.Range(0, spawnPoints.Length);
            Transform randomPoint = spawnPoints[randomSpawnIndex];

            GameObject newEnemy = Instantiate(randomEnemyPrefab, randomPoint.position, Quaternion.identity);
            spawnedEnemies.Add(newEnemy);
        }
    }

    private void Update()
    {
        if (isRoomTriggered && !isRoomCleared)
        {
            if (AreAllEnemiesDead())
            {
                if (currentWave < totalWaves)
                {
                    StartNextWave();
                }
                else
                {
                    UnlockRoom();
                }
            }
        }
    }

    private bool AreAllEnemiesDead()
    {
        if (spawnedEnemies.Count == 0) return false;

        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null) return false;
        }
        return true;
    }

    private void UnlockRoom()
    {
        isRoomCleared = true;
        SetDoorsActive(false);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowRoomClearedDisplay();
        }

        Collider2D roomCollider = GetComponent<Collider2D>();
        if (roomCollider != null) roomCollider.enabled = false;
    }

    private void SetDoorsActive(bool isActive)
    {
        foreach (GameObject block in doorBlocks)
        {
            if (block != null) block.SetActive(isActive);
        }
    }
}