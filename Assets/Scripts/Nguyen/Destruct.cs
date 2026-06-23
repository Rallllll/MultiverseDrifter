using UnityEngine;
using Pathfinding; // 1. BẮT BUỘC PHẢI THÊM DÒNG NÀY

public class Destruct : MonoBehaviour
{
    private Animator animator;
    private Collider2D objectCollider;
    public AudioClip objectSound;

    void Awake()
    {
        // Lấy các component cần thiết
        animator = GetComponent<Animator>();
        objectCollider = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ vỡ khi vật chạm vào có Tag là "PlayerBullet"
        if (other.CompareTag("PlayerBullet") || other.CompareTag("EnemyBullet"))
        {
            // 1. Kích hoạt animation vỡ
            animator.SetTrigger("destroy");

            if (objectSound != null)
            {
                AudioSource.PlayClipAtPoint(objectSound, transform.position);
            }

            // Lưu lại vùng bao (Bounds) của Collider trước khi tắt nó đi
            Bounds boundsToUpdate = objectCollider != null ? objectCollider.bounds : new Bounds(transform.position, Vector3.one);

            // 2. Tắt Collider ngay lập tức để không nhận thêm va chạm trong thời gian chờ hủy
            if (objectCollider != null)
            {
                objectCollider.enabled = false;
            }

            // 3. CẬP NHẬT LẠI GRID A* TẠI KHU VỰC NÀY
            // Vì collider đã bị tắt (hoặc object sắp bị xóa), A* quét qua sẽ thấy vùng này trống
            // và tự động chuyển các ô chấm đen/đỏ thành ô xanh đi được.
            if (AstarPath.active != null)
            {
                AstarPath.active.UpdateGraphs(boundsToUpdate);
            }

            // 4. Xóa vật thể sau 0.5 giây
            Destroy(gameObject, 0.5f);
        }
    }
}