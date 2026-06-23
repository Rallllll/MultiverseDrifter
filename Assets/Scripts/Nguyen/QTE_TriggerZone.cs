using UnityEngine;

public class QTE_TriggerZone : MonoBehaviour
{
    private QTEMashing qteManager;

    void Awake()
    {
        // Tự động tìm script QTEMashing đang gắn CÙNG trên Object này
        qteManager = GetComponent<QTEMashing>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Nhớ đảm bảo nhân vật của bạn có Tag là "Player"
        if (other.CompareTag("Player"))
        {
            qteManager.StartQTE();
            
            // Xóa luôn cái Collider này để đi lùi lại không bị dính QTE lần nữa
            GetComponent<BoxCollider2D>().enabled = false; 
        }
    }
}