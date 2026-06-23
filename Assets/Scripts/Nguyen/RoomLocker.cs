using UnityEngine;
using System.Collections.Generic;

public class RoomLocker : MonoBehaviour
{
    [Header("Cấu hình riêng cho từng phòng")]
    public GameObject blockingWall;
    public List<GameObject> enemiesInRoom = new List<GameObject>();

    private bool isRoomActive = false;
    private bool isRoomCleared = false;

    private void Start()
    {
        // Khi bắt đầu, đảm bảo tường cản đang TẮT
        if (blockingWall != null)
        {
            blockingWall.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chỉ kích hoạt nếu là Player bước vào và phòng này CHƯA XONG
        if (collision.CompareTag("PlayerFeet") && !isRoomActive && !isRoomCleared)
        {
            StartBattle();
        }
    }

    private void Update()
    {
        if (isRoomActive)
        {
            CheckEnemies();
        }
    }

    void StartBattle()
    {
        isRoomActive = true;
        if (blockingWall != null)
        {
            blockingWall.SetActive(true);
        }
        foreach (GameObject enemy in enemiesInRoom)
        {
            if (enemy != null)
            {
                enemy.SetActive(true); // Bật sáng cái ô vuông ngoài Inspector
            }
        }
        Debug.Log(gameObject.name + " đã đóng cửa!");
    }

    void CheckEnemies()
    {
        // Chỉ dọn dẹp danh sách của RIÊNG phòng này
        enemiesInRoom.RemoveAll(e => e == null);

        if (enemiesInRoom.Count == 0)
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
            blockingWall.SetActive(false); // Mở cửa
        }

        Debug.Log(gameObject.name + " đã xong!");

        // THAY VÌ Destroy(gameObject), hãy chỉ tắt Script này đi thôi
        // Để đảm bảo nó không gây lỗi cho các object khác xung quanh
        this.enabled = false;

        // Hoặc nếu muốn xóa, hãy chắc chắn Script này nằm trên 1 Object riêng biệt
        // Destroy(gameObject); 
    }
}