using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    private int enemiesCountInRoom = 0;

    [Header("Hiệu ứng chết")]
    public GameObject hieuUngChopSang;
    public GameObject deathAnimationGroup;

    [Header("Chỉ số Máu")]
    public float maxHealth = 1000f;
    private float currentHealth;

    [Header("UI Boss")]
    public Slider healthSlider; // Kéo HealthBar vào đây
    public Slider armorSlider;  // Kéo ArmorBar vào đây

    [Header("Cài đặt chung")]
    public Animator bossAnim;
    public float timeBetweenAttacks = 3f;
    private bool isAttacking = false;

    [Header("Chiêu 1: Lazer (2 Mắt)")]
    public GameObject[] lazerObjects;
    public Transform[] lazerFirePositions;
    public float lazerChargeTime = 1f;
    public float lazerDuration = 1.5f;

    [Header("Chiêu 2: Triệu hồi")]
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints;

    [Header("Chiêu 3: Đá trồi")]
    public GameObject[] groundSpikes;

    [Header("Chiêu 4: Hồi Máu")]
    public float healAmount = 100f;
    public GameObject healEffectPrefab;

    [Header("Âm thanh laze")]
    public AudioSource bossAudio;
    public AudioClip beamSound;

    [Header("Âm thanh boom")]
    public AudioClip boomSound;
    public AudioSource boomAudio;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            healthSlider.gameObject.SetActive(false); // Giấu thanh máu
        }

        if (armorSlider != null)
        {
            armorSlider.maxValue = 100f;
            armorSlider.value = 100f;
            armorSlider.gameObject.SetActive(false); // Giấu thanh giáp
        }

        foreach (GameObject lz in lazerObjects)
        {
            if (lz != null) lz.SetActive(false);
        }

        foreach (GameObject spike in groundSpikes)
        {
            if (spike != null) spike.SetActive(false);
        }

        // Bật hệ thống radar quét đệ tử chạy ngầm
        StartCoroutine(CheckArmorStatus());
    }

    public void WakeUpBoss()
    {
        if (healthSlider != null)
        {
            healthSlider.gameObject.SetActive(true);
        }

        StartCoroutine(BossRoutine());

        StartCoroutine(CheckArmorStatus());
    }

    IEnumerator CheckArmorStatus()
    {
        while (currentHealth > 0)
        {
            if (armorSlider != null)
            {
                GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

                // Nếu có quái (> 0) thì BẬT thanh giáp. Hết quái (== 0) thì TẮT thanh giáp.
                armorSlider.gameObject.SetActive(enemies.Length > 0);
            }

            // Cứ 0.2 giây quét 1 lần (để game ko bị lag mà giáp vẫn biến mất ngay lập tức)
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return;

        GameObject[] currentEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Hết đệ -> trừ x2 máu. Còn đệ -> trừ 0.5 máu. UI Giáp kệ nó ko liên quan.
        if (currentEnemies.Length == 0)
        {
            currentHealth -= (damage * 2f);
        }
        else
        {
            currentHealth -= (damage * 0.5f);
        }

        if (healthSlider != null) healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            StopAllCoroutines();

            if (hieuUngChopSang != null) hieuUngChopSang.SetActive(true);
            if (deathAnimationGroup != null) deathAnimationGroup.SetActive(true);
            if (boomSound != null && boomAudio != null)
            {
                boomAudio.clip = boomSound;
                boomAudio.Play();
            }

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in allEnemies)
            {
                if (enemy != null) Destroy(enemy);
            }

            // Kích hoạt thông báo chiến thắng từ GameplayUIManager
            GameplayUIManager uiManager = Object.FindFirstObjectByType<GameplayUIManager>();
            if (uiManager != null)
            {
                uiManager.ShowWinGame();
            }

            Destroy(gameObject, 5f);

            if (bossAudio != null) bossAudio.Stop();

            if (healthSlider != null) healthSlider.gameObject.SetActive(false);
            if (armorSlider != null) armorSlider.gameObject.SetActive(false);

            this.enabled = false;
        }
    }

    IEnumerator BossRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenAttacks);

            if (!isAttacking)
            {
                ChooseRandomAttack();
            }
        }
    }

    void ChooseRandomAttack()
    {
        isAttacking = true;

        if (bossAnim != null) bossAnim.SetTrigger("Attack");

        int attackIndex = Random.Range(1, 5);

        switch (attackIndex)
        {
            case 1: StartCoroutine(CastLazer()); break;
            case 2: StartCoroutine(SummonEnemies()); break;
            case 3: StartCoroutine(GroundSpikes()); break;
            case 4: StartCoroutine(HealEnemiesAndSelf()); break;
        }
    }

    IEnumerator HealEnemiesAndSelf()
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        if (healthSlider != null) healthSlider.value = currentHealth;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            CanChien cc = enemy.GetComponent<CanChien>();
            if (cc != null) cc.Heal((int)healAmount);

            TamXa tx = enemy.GetComponent<TamXa>();
            if (tx != null) tx.Heal((int)healAmount);
        }

        if (healEffectPrefab != null)
        {
            GameObject effect = Instantiate(healEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        yield return new WaitForSeconds(1f);
        isAttacking = false;
    }

    IEnumerator CastLazer()
    {
        yield return new WaitForSeconds(lazerChargeTime);

        for (int i = 0; i < lazerObjects.Length; i++)
        {
            if (lazerObjects[i] != null && i < lazerFirePositions.Length && lazerFirePositions[i] != null)
            {
                lazerObjects[i].transform.position = lazerFirePositions[i].position;
                lazerObjects[i].transform.rotation = lazerFirePositions[i].rotation;
                lazerObjects[i].SetActive(true);
            }
        }

        if (beamSound != null && bossAudio != null)
        {
            bossAudio.clip = beamSound;
            bossAudio.Play();
        }

        yield return new WaitForSeconds(lazerDuration);

        foreach (GameObject lz in lazerObjects)
        {
            if (lz != null) lz.SetActive(false);
        }

        if (bossAudio != null) bossAudio.Stop();

        isAttacking = false;
    }

    IEnumerator SummonEnemies()
    {
        yield return new WaitForSeconds(0.5f);
        if (enemyPrefabs != null && enemyPrefabs.Length > 0)
        {
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    int randomEnemyIndex = Random.Range(0, enemyPrefabs.Length);

                    GameObject deTu = Instantiate(enemyPrefabs[randomEnemyIndex], point.position, Quaternion.identity);

                    CanChien scriptCanChien = deTu.GetComponent<CanChien>();
                    if (scriptCanChien != null) scriptCanChien.isChasing = true;

                    TamXa scriptTamXa = deTu.GetComponent<TamXa>();
                    if (scriptTamXa != null) scriptTamXa.isChasing = true;
                }
            }
        }
        isAttacking = false;
    }

    IEnumerator GroundSpikes()
    {
        yield return new WaitForSeconds(0.5f);

        foreach (GameObject spike in groundSpikes)
        {
            if (spike != null) spike.SetActive(true);
        }

        yield return new WaitForSeconds(2f);

        foreach (GameObject spike in groundSpikes)
        {
            if (spike != null) spike.SetActive(false);
        }

        isAttacking = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
            enemiesCountInRoom++;
    }

    // Khi quái đi ra hoặc bị tiêu diệt
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
            enemiesCountInRoom--;
    }

    void Update()
    {
        if (armorSlider != null)
        {
            armorSlider.gameObject.SetActive(enemiesCountInRoom > 0);
        }
    }
}