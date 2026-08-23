using System.Collections; // Bổ sung thư viện này để dùng Coroutine
using UnityEngine;
using UnityEngine.UIElements;

public class HealthBar : MonoBehaviour
{
    private VisualElement healthBarImage;
    public Sprite[] healthSprites;

    private Coroutine shakeCoroutine; // Biến lưu trữ tiến trình rung

    void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        healthBarImage = uiDocument.rootVisualElement.Q<VisualElement>("HealthBarImage");
    }

    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthSprites == null || healthSprites.Length == 0 || healthBarImage == null) return;

        float healthPercent = currentHealth / maxHealth;
        int maxIndex = healthSprites.Length - 1;
        int spriteIndex = Mathf.RoundToInt(healthPercent * maxIndex);
        healthBarImage.style.backgroundImage = new StyleBackground(healthSprites[spriteIndex]);
    }

    // --- HÀM GỌI RUNG LẮC ---
    public void Shake(float duration = 0.2f, float magnitude = 10f)
    {
        // Dừng hiệu ứng rung cũ nếu đang chạy dở
        if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (healthBarImage != null)
            {
                // Tạo mức độ lệch ngẫu nhiên cho trục X và Y
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                // Áp dụng dịch chuyển (Translate) cho UI Toolkit
                healthBarImage.style.translate = new StyleTranslate(new Translate(new Length(x), new Length(y)));
            }

            elapsed += Time.deltaTime;
            yield return null; // Chờ tới frame tiếp theo
        }

        // Trả thanh máu về vị trí chuẩn (0,0) sau khi rung xong
        if (healthBarImage != null)
        {
            healthBarImage.style.translate = new StyleTranslate(new Translate(new Length(0), new Length(0)));
        }
    }
}