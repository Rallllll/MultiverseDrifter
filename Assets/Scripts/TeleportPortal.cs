using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportPortal : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("Gõ chính xác tên Scene bạn muốn chuyển tới (Có phân biệt hoa thường)")]
    public string targetSceneName;

    [Tooltip("Thời gian đứng yên trên cổng (giây)")]
    public float waitTime = 3f;

    private float currentStandTime = 0f;
    private bool isPlayerInPortal = false;
    private bool isTeleporting = false;

    void Update()
    {
        if (isPlayerInPortal && !isTeleporting)
        {
            currentStandTime += Time.deltaTime;

            if (currentStandTime >= waitTime)
            {
                Teleport();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTeleporting)
        {
            isPlayerInPortal = true;
            Debug.Log("Bắt đầu kích hoạt cổng... Hãy đứng yên " + waitTime + " giây!");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTeleporting)
        {
            isPlayerInPortal = false;
            currentStandTime = 0f;
            Debug.Log("Đã bước ra ngoài! Hủy quá trình dịch chuyển.");
        }
    }

    private void Teleport()
    {
        isTeleporting = true;
        Debug.Log("Đang dịch chuyển tới Scene: " + targetSceneName);

        // 1. Tìm Player và lấy số máu hiện tại (currentHp) ghi vào GameManager
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player playerScript = playerObj.GetComponent<Player>();
            if (playerScript != null)
            {
                // Gọi chính xác tên biến currentHp của bạn
                GameManager.playerCurrentHealth = playerScript.currentHp;
            }
        }

        // 2. Chuyển sang Scene mới
        SceneManager.LoadScene(targetSceneName);
    }
}