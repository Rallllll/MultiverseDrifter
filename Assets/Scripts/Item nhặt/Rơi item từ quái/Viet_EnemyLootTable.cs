using UnityEngine;
using System.Collections.Generic;

// Định nghĩa cấu trúc một món đồ trong bảng rơi
[System.Serializable]
public class Loot
{
    public string itemName;           // Đặt tên cho ông dễ quản lý trong Inspector
    public GameObject itemPrefab;     // Kéo thả Prefab vật phẩm vào đây (Máu, Đạn, Tiền...)
    [Range(0f, 100f)]
    public float dropChance;          // Tỉ lệ rơi riêng của món này (0 - 100%)
}

public class Viet_EnemyLootTable : MonoBehaviour
{
    [Header("Bảng danh sách vật phẩm rơi")]
    [Tooltip("Ấn dấu + để thêm dòng vật phẩm mới")]
    public List<Loot> lootTable = new List<Loot>();

    private bool isQuitting = false;

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }

    private void OnDestroy()
    {
        // Chặn không cho rơi đồ lung tung khi tắt game hoặc chuyển scene
        if (isQuitting) return;

        // Vòng lặp duyệt qua từng món đồ ông đã cấu hình
        foreach (Loot loot in lootTable)
        {
            if (loot.itemPrefab != null)
            {
                // Tung xúc xắc ngẫu nhiên từ 0 đến 100 cho món đồ này
                float roll = Random.Range(0f, 100f);

                if (roll <= loot.dropChance)
                {
                    // Sinh ra vật phẩm tại vị trí quái chết
                    Instantiate(loot.itemPrefab, transform.position, Quaternion.identity);
                    Debug.Log($"Quái chết đã rơi ra vật phẩm: {loot.itemName} với tỉ lệ thành công là {loot.dropChance}%");
                }
            }
        }
    }
}