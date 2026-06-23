using UnityEngine;
using System.Collections;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShoot;
    [SerializeField] private Texture2D cursorReload;

    // --- SỬA Ở ĐÂY: Đưa điểm click về góc trên cùng bên trái của ảnh ---
    // (Nếu icon chuột của bạn là hình tâm ngắm tròn/chữ thập, hãy đổi thành nửa kích thước ảnh, ví dụ ảnh 32x32 thì để là 16, 16)
    private Vector2 hotspot = Vector2.zero;

    [Header("Cài đặt thời gian")]
    [Tooltip("Thời gian hiển thị icon reload")]
    [SerializeField] private float reloadDuration = 2f;

    private bool isReloading = false;

    void Start()
    {
        Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
    }

    void Update()
    {
        // --- THÊM DÒNG NÀY: Nếu game đang Pause thì đóng băng hoàn toàn việc đổi hình dạng chuột ---
        if (Time.timeScale == 0f)
        {
            // Ép chuột về hình bình thường để thao tác Menu dễ dàng
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
            return;
        }

        if (isReloading)
        {
            return;
        }

        // 2. Xử lý thao tác bắn
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }

        // 3. Xử lý thao tác nạp đạn
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(ReloadCursorRoutine());
        }
    }

    private IEnumerator ReloadCursorRoutine()
    {
        isReloading = true;
        Cursor.SetCursor(cursorReload, hotspot, CursorMode.Auto);

        yield return new WaitForSeconds(reloadDuration);

        if (Input.GetMouseButton(0))
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }

        isReloading = false;
    }
}