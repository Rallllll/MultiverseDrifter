using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] private GameObject shieldVisual;
    private ParticleSystem shieldParticle;

    [Header("Cấu hình giáp")]
    [SerializeField] private int maxDurability = 2;
    private int currentDurability;

    public bool isInvincible = false;

    void Start()
    {
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
            shieldParticle = shieldVisual.GetComponentInChildren<ParticleSystem>();
        }
    }

    public void ActivateShield()
    {
        currentDurability = maxDurability;
        StartCoroutine(InvincibilityRoutine(10f));

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
            if (shieldParticle != null) shieldParticle.Play();
        }
    }

    private IEnumerator InvincibilityRoutine(float duration)
    {
        isInvincible = true;
        yield return new WaitForSeconds(duration);
        isInvincible = false;
    }

    // ĐÂY LÀ HÀM MÀY ĐANG BỊ THIẾU NÈ:
    public bool TryDeflectDamage()
    {
        if (currentDurability > 0)
        {
            currentDurability--;
            if (currentDurability <= 0)
            {
                if (shieldVisual != null) shieldVisual.SetActive(false);
            }
            return true;
        }
        return false;
    }

    public void DeactivateShield()
    {
        currentDurability = 0;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    public bool IsActive() => currentDurability > 0;
}