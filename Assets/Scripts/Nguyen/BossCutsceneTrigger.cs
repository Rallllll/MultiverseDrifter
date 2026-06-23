using UnityEngine;
using UnityEngine.Playables;
using System.Collections;

public class BossCutsceneTrigger : MonoBehaviour
{
    [Header("Cấu hình Cutscene")]
    public PlayableDirector daodien;
    public float thoiGianDungYen = 3f;

    [Header("Tên Script di chuyển (Gõ chữ)")]
    [Tooltip("Gõ chính xác tên file script di chuyển mới của bác vào đây")]
    public string tenScriptDiChuyen = "Player"; // Mặc định là Player, ra ngoài Unity gõ lại

    private bool daXemPhim = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet") && !daXemPhim)
        {
            daXemPhim = true;
            StartCoroutine(XuLyKhoaChanPlayer(collision.gameObject));
        }
    }

    IEnumerator XuLyKhoaChanPlayer(GameObject doiTuongVaCham)
    {
        // 1. Lấy thân xác con Player
        GameObject playerGoc = GameObject.FindGameObjectWithTag("Player");
        if (playerGoc == null) playerGoc = doiTuongVaCham.transform.root.gameObject;

        Rigidbody2D rb = playerGoc.GetComponent<Rigidbody2D>();
        Animator anim = playerGoc.GetComponent<Animator>();

        // 2. TẮT CÁI NÃO (SCRIPT DI CHUYỂN) ĐỂ NÓ KHÔNG VÙNG VẪY
        MonoBehaviour scriptDiChuyen = playerGoc.GetComponent(tenScriptDiChuyen) as MonoBehaviour;
        if (scriptDiChuyen != null)
        {
            scriptDiChuyen.enabled = false;
        }
        else
        {
            Debug.LogError("CẢNH BÁO: Không tìm thấy Script nào tên là '" + tenScriptDiChuyen + "' trên người Player!");
        }

        // 3. KHÓA THỂ XÁC & TẮT ANIMATION CHẠY
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        }

        if (anim != null) anim.SetBool("isRun", false); // Ép về dáng đứng im

        // 4. CHẠY PHIM & ĐẾM NGƯỢC
        if (daodien != null) daodien.Play();

        yield return new WaitForSeconds(thoiGianDungYen);

        // 5. HẾT GIỜ -> MỞ KHÓA TẤT CẢ
        if (scriptDiChuyen != null) scriptDiChuyen.enabled = true; // Bật lại não
        if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Bật lại chân
    }
}