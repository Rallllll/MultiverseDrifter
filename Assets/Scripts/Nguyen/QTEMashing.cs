using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events; // Thêm thư viện này để dùng Event kéo thả

public class QTEMashing : MonoBehaviour
{
    [Header("Cài đặt QTE")]
    public float maxProgress = 100f;       // Điểm cần đạt để thắng
    public float clickPower = 15f;         // Điểm mỗi lần click chuột
    public float decayRate = 20f;          // Tốc độ tụt điểm mỗi giây
    public float timeLimit = 5f;           // Thời gian tối đa

    [Header("UI Giao Diện")]
    public GameObject qtePanel;            // Kéo nguyên cái Canvas hoặc Object chứa thanh Slider vào đây để lúc bình thường nó tàng hình
    public Slider progressBar;

    [Header("Sự kiện Thắng / Thua")]
    public UnityEvent OnStart;
    public UnityEvent OnWin;               // Hành động khi thắng
    public UnityEvent OnLose;              // Hành động khi thua

    private float currentProgress = 0f;
    private float timer = 0f;
    private bool isQTEActive = false;

    void Start()
    {
        // Tắt thanh UI lúc mới vào game (chưa dẫm bẫy thì chưa hiện)
        if (qtePanel != null) qtePanel.SetActive(false);
    }

    void Update()
    {
        // Nếu QTE chưa kích hoạt thì không làm gì cả
        if (!isQTEActive) return;

        // 1. Đồng hồ đếm ngược
        timer -= Time.deltaTime;

        // 2. Điểm tụt dần
        currentProgress -= decayRate * Time.deltaTime;
        currentProgress = Mathf.Max(0, currentProgress); // Không cho âm

        // 3. Bấm chuột trái để tăng điểm
        if (Input.GetMouseButtonDown(0))
        {
            currentProgress += clickPower;
        }

        // Cập nhật UI
        if (progressBar != null) progressBar.value = currentProgress;

        // 4. Kiểm tra Thắng/Thua
        if (currentProgress >= maxProgress)
        {
            WinQTE();
        }
        else if (timer <= 0f)
        {
            LoseQTE();
        }
    }

    // Hàm này sẽ được cái TriggerZone gọi khi Player dẫm vào
    public void StartQTE()
    {
        isQTEActive = true;
        currentProgress = 0f;
        timer = timeLimit;

        // Bật thanh UI lên
        if (qtePanel != null) qtePanel.SetActive(true);
        if (progressBar != null)
        {
            progressBar.maxValue = maxProgress;
            progressBar.value = currentProgress;
        }
        OnStart.Invoke();
    }

    private void WinQTE()
    {
        isQTEActive = false;
        if (qtePanel != null) qtePanel.SetActive(false); // Tắt UI

        Debug.Log("Thắng QTE!");
        OnWin.Invoke(); // Gọi các hành động Thắng đã cài trên Inspector
    }

    private void LoseQTE()
    {
        isQTEActive = false;
        if (qtePanel != null) qtePanel.SetActive(false); // Tắt UI

        Debug.Log("Thua QTE!");
        OnLose.Invoke(); // Gọi các hành động Thua đã cài trên Inspector
    }
}