using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMenuManager : MonoBehaviour
{
    [Header("Danh sách màn hình UI")]
    public GameObject openingScreen;
    public GameObject mainMenuScreen;
    public GameObject settingsScreen;
    public GameObject levelSelectScreen;
    public GameObject loadingScreen;

    [Header("Cài đặt")]
    public Slider volumeSlider;

    void Start()
    {
        ShowScreen(openingScreen);

        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(ChangeVolume);
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayMenuBGM();
        }

        StartCoroutine(TransitionToMainMenu());
    }

    private System.Collections.IEnumerator TransitionToMainMenu()
    {
        yield return new WaitForSeconds(2.5f);
        ShowScreen(mainMenuScreen);
    }

    public void ShowScreen(GameObject screenToShow)
    {
        openingScreen.SetActive(false);
        mainMenuScreen.SetActive(false);
        settingsScreen.SetActive(false);
        levelSelectScreen.SetActive(false);
        loadingScreen.SetActive(false);

        if (screenToShow != null)
        {
            screenToShow.SetActive(true);
        }
    }

    private void PlayClickSound()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClickSound();
    }

    public void Btn_Play() { PlayClickSound(); ShowScreen(levelSelectScreen); }
    public void Btn_OpenSettings() { PlayClickSound(); ShowScreen(settingsScreen); }
    public void Btn_BackToMainMenu() { PlayClickSound(); ShowScreen(mainMenuScreen); }
    public void Btn_Quit() { PlayClickSound(); Application.Quit(); }
    public void ChangeVolume(float volumeValue) { AudioListener.volume = volumeValue; }

    public void Btn_LoadLevel(string sceneName)
    {
        PlayClickSound();
        ShowScreen(loadingScreen);

        

        SceneManager.LoadScene(sceneName);
    }

    // --- NÚT DÀNH RIÊNG CHO INTRO ---
    public void Btn_PlayIntro(string introSceneName)
    {
        PlayClickSound();
        ShowScreen(loadingScreen);

        // Tùy chọn: Tạm thời tắt nhạc nền của Menu đi để Intro tự phát âm thanh của nó
        // (Nếu SoundManager của bạn có hàm StopBGM, hãy gọi nó ở đây)

        SceneManager.LoadScene(introSceneName);
    }
}