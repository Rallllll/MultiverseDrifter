using UnityEngine;

public class SceneMusicStarter : MonoBehaviour
{
    [Header("Cài đặt Nhạc nền cho Scene này")]
    [Tooltip("Kéo file nhạc nền của Màn này vào đây")]
    public AudioClip sceneBGM;

    [Tooltip("Tích vào đây nếu đây là Scene của đồng nghiệp (Để tắt nhạc của bạn đi)")]
    public bool stopMusicForColleagues = false;

    void Start()
    {
        if (SoundManager.Instance != null)
        {
            if (stopMusicForColleagues)
            {
                // Nhường sân khấu cho đồng nghiệp
                SoundManager.Instance.StopBGM();
            }
            else if (sceneBGM != null)
            {
                // Phát nhạc của bạn
                SoundManager.Instance.PlayCustomBGM(sceneBGM);
            }
        }
    }
}