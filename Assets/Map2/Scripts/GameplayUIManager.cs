using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections; // Bắt buộc phải có để dùng Coroutine đếm thời gian

public class GameplayUIManager : MonoBehaviour
{
    [Header("Dash Cooldown UI")]
    public Image dashFillImage;

    [Header("Pause & Settings UI")]
    public GameObject pausePanel;
    public Slider volumeSlider;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    [Header("Win Game UI")]
    public GameObject winPanel;
    public float winDelayTime = 1.5f; // Thời gian chờ 1.5 giây trước khi hiện panel win

    // Cờ chặn bấm Pause khi người chơi đã Chết hoặc đã Thắng
    private bool isGameOverOrWin = false;

    private Player player;
    private bool isPaused = false;

    void Awake()
    {
        // Ép các bảng UI phải ẩn đi NGAY LẬP TỨC trước khi bất kỳ ai kịp làm gì
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    void Start()
    {
        player = Object.FindFirstObjectByType<Player>();

        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(ChangeVolume);
        }

        SetGameplayCursor();
    }

    void Update()
    {
        // Nếu đã chết hoặc thắng thì không cho thao tác ấn P hay lướt nữa
        if (isGameOverOrWin) return;

        if (player != null && dashFillImage != null)
        {
            dashFillImage.fillAmount = player.GetDashCooldownProgress();

            if (dashFillImage.fillAmount > 0)
                dashFillImage.color = new Color(1, 1, 1, 0.5f);
            else
                dashFillImage.color = new Color(1, 1, 1, 0f);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);

            SetGameplayCursor();
        }

        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClickSound();
    }

    private void SetGameplayCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void ChangeVolume(float volumeValue)
    {
        AudioListener.volume = volumeValue;
    }

    // --- CHỨC NĂNG GAME OVER ---
    public void ShowGameOver()
    {
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        isGameOverOrWin = true;

        // Đợi 1.0 giây để Player kịp chạy xong animation ngã xuống chết
        yield return new WaitForSeconds(1.0f);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // --- CHỨC NĂNG WIN GAME ---
    public void ShowWinGame()
    {
        StartCoroutine(WinGameRoutine());
    }

    private IEnumerator WinGameRoutine()
    {
        isGameOverOrWin = true;

        // Đợi 1.5 giây theo yêu cầu để Boss diễn xong hiệu ứng nổ nát bấy
        yield return new WaitForSeconds(winDelayTime);

        if (winPanel != null) winPanel.SetActive(true);

        // Đóng băng game và mở khóa chuột
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Btn_RestartLevel()
    {
        Time.timeScale = 1f;
        SetGameplayCursor();

        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClickSound();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Btn_QuitToMenu()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIClickSound();
            SoundManager.Instance.PlayMenuBGM();
        }

        SceneManager.LoadScene("StartGameUI");
    }
}