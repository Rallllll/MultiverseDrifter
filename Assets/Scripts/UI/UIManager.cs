using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Thành phần UI")]
    [SerializeField] private TextMeshProUGUI roomText;
    [SerializeField] private GameObject roomUIPanel;
    [SerializeField] private float displayDuration = 2f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (roomUIPanel != null) roomUIPanel.SetActive(false);
    }

    // Hàm gọi khi BẮT ĐẦU VÀO PHÒNG
    public void ShowRoomDisplay(string roomName)
    {
        if (roomText != null && roomUIPanel != null)
        {
            StopAllCoroutines();
            // Truyền nội dung chữ muốn hiển thị vào Coroutine
            StartCoroutine(ShowAndHideRoutine("Room: " + roomName));
        }
    }

    // --- ĐOẠN THÊM MỚI: Hàm gọi khi DỌN SẠCH PHÒNG ---
    public void ShowRoomClearedDisplay()
    {
        if (roomText != null && roomUIPanel != null)
        {
            StopAllCoroutines();
            // Truyền dòng chữ thông báo hoàn thành
            StartCoroutine(ShowAndHideRoutine("Room Cleared!"));
        }
    }

    // Coroutine xử lý chung cho mọi loại chữ
    private IEnumerator ShowAndHideRoutine(string textToShow)
    {
        roomText.text = textToShow;          // Đổi nội dung theo biến truyền vào
        roomUIPanel.SetActive(true);         // Bật UI lên

        yield return new WaitForSeconds(displayDuration); // Chờ

        roomUIPanel.SetActive(false);        // Ẩn UI đi
    }
}