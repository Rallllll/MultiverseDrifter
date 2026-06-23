using UnityEngine;

public class SlimeBossTrigger : MonoBehaviour
{
    [Header("Boss")]
    public GlurchSlimeBoss boss;

    [Header("Tường khóa phòng")]
    public GameObject[] roomWalls;

    private bool hasTriggered = false;

    private void Start()
    {
        if (GameManager.isSlimeBossDefeated)
        {
            Destroy(gameObject);
            return;
        }
        SetWalls(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;
        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            SetWalls(true);

            if (boss != null)
                boss.ActivateBoss();

            // ✅ Chuyển sang nhạc boss khi bước vào trigger
            if (BackgroundMusic.instance != null)
                BackgroundMusic.instance.PlayBossMusic();

            StartCoroutine(WaitForBossDeath());
        }
    }

    private void SetWalls(bool active)
    {
        foreach (GameObject wall in roomWalls)
        {
            if (wall != null)
                wall.SetActive(active);
        }
    }

    private System.Collections.IEnumerator WaitForBossDeath()
    {
        while (!GameManager.isSlimeBossDefeated)
        {
            yield return new WaitForSeconds(0.5f);
        }

        SetWalls(false);

        // ✅ Quay lại nhạc bình thường sau khi boss chết
        if (BackgroundMusic.instance != null)
            BackgroundMusic.instance.PlayNormalMusic();
    }
}