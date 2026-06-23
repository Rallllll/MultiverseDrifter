using UnityEngine;
using System.Reflection; // Thư viện dùng để "Hack" code
using System.Collections;

public class Viet_DoubleDashSkill : MonoBehaviour
{
    private Player playerScript;

    // Các "chìa khóa" vạn năng để mở khóa biến private của bạn ông
    private FieldInfo isDashingField;
    private FieldInfo nextDashTimeField;
    private MethodInfo dashRoutineMethod;

    private bool hasExtraDash = true;

    void Start()
    {
        playerScript = GetComponent<Player>();

        // Dùng Reflection tìm và lấy quyền truy cập vào các thành phần bị giấu kín trong Player.cs
        isDashingField = typeof(Player).GetField("isDashing", BindingFlags.NonPublic | BindingFlags.Instance);
        nextDashTimeField = typeof(Player).GetField("nextDashTime", BindingFlags.NonPublic | BindingFlags.Instance);
        dashRoutineMethod = typeof(Player).GetMethod("DashRoutine", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    void Update()
    {
        if (playerScript == null) return;

        // Đọc lén giá trị hiện tại từ file Player.cs
        bool isCurrentlyDashing = (bool)isDashingField.GetValue(playerScript);
        float cooldownTime = (float)nextDashTimeField.GetValue(playerScript);

        // Khôi phục lại lượt lướt phụ khi thời gian Cooldown gốc đã trôi qua
        if (Time.time >= cooldownTime)
        {
            hasExtraDash = true;
        }

        // ĐIỀU KIỆN KÍCH HOẠT LƯỚT LẦN 2:
        // - Bấm Space
        // - Không lướt (tức là vừa lướt xong chạm đất)
        // - Đang bị kẹt Cooldown (Time.time < cooldownTime)
        // - Còn lượt lướt phụ
        if (Input.GetKeyDown(KeyCode.Space) && !isCurrentlyDashing && Time.time < cooldownTime && hasExtraDash)
        {
            hasExtraDash = false; // Tiêu hao lượt phụ

            // Ép file Player.cs chạy hàm DashRoutine() dẫu cho nó là hàm private
            IEnumerator dashCoroutine = (IEnumerator)dashRoutineMethod.Invoke(playerScript, null);
            playerScript.StartCoroutine(dashCoroutine);

            Debug.Log("Kích hoạt Double Dash bằng Module cắm thêm!");
        }
    }
}