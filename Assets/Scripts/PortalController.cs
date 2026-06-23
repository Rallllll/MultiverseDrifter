using UnityEngine;

public class PortalController : MonoBehaviour
{
    [Header("Portal References")]
    public GameObject fakePortal;
    public GameObject realPortal;

    public enum BossOwner
    {
        VampireBoss,
        SlimeBoss,
        MinotaurBoss,
        SnakeBoss,
    }

    [Header("Boss Settings")]
    public BossOwner bossOwner;

    void Start()
    {
        UpdatePortalState(animated: false);
    }

    public void SwapPortals()
    {
        UpdatePortalState(animated: true);
        Debug.Log($"{bossOwner} chết! Cổng đã mở!");
    }

    private void UpdatePortalState(bool animated)
    {
        bool bossDefeated = CheckBossDefeated();

        if (fakePortal != null) fakePortal.SetActive(!bossDefeated);
        if (realPortal != null) realPortal.SetActive(bossDefeated);
    }

    private bool CheckBossDefeated()
    {
        switch (bossOwner)
        {
            case BossOwner.VampireBoss: return GameManager.isVampireBossDefeated;
            case BossOwner.SlimeBoss: return GameManager.isSlimeBossDefeated;
            case BossOwner.MinotaurBoss: return GameManager.isMinotaurBossDefeated;
            case BossOwner.SnakeBoss: return GameManager.isSnakeBossDefeated;
            default: return false;
        }
    }
}