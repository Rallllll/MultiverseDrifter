using UnityEngine;
using TMPro;
using System.Collections;

public class Gun : MonoBehaviour
{
    private float rotateOffset = 180f;
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;

    [Header("Thông số bắn")]
    [SerializeField] private float fireRate = 3f;
    private float nextShot;

    [Header("Chế độ bắn")]
    public bool isSpreadShot = false;

    [Header("Thông số đạn")]
    [SerializeField] private int maxAmmo = 24;
    public int currentAmmo;
    [SerializeField] private float reloadTime = 2f;
    private bool isReloading = false;

    [SerializeField] private TextMeshProUGUI ammoText;

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoText();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        RotateGun();

        if (isReloading)
        {
            return;
        }

        Shoot();
        ManualReload();
    }

    void RotateGun()
    {
        if (Input.mousePosition.x < 0 || Input.mousePosition.x > Screen.width || Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }
        Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);
        if (angle > 90 || angle < -90)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }

    void Shoot()
    {
        if (Input.GetMouseButton(0) && Time.time > nextShot && currentAmmo > 0)
        {
            nextShot = Time.time + (1f / fireRate);

            if (SoundManager.Instance != null) SoundManager.Instance.PlayShootSound();

            if (isSpreadShot)
            {
                // Sử dụng Pool thay vì Instantiate
                ObjectPooler.Instance.SpawnFromPool(bulletPrefabs, firePos.position, transform.rotation);
                ObjectPooler.Instance.SpawnFromPool(bulletPrefabs, firePos.position, transform.rotation * Quaternion.Euler(0, 0, 15f));
                ObjectPooler.Instance.SpawnFromPool(bulletPrefabs, firePos.position, transform.rotation * Quaternion.Euler(0, 0, -15f));
            }
            else
            {
                // Sử dụng Pool thay vì Instantiate
                ObjectPooler.Instance.SpawnFromPool(bulletPrefabs, firePos.position, transform.rotation);
            }

            currentAmmo--;
            UpdateAmmoText();
        }
    }

    void ManualReload()
    {
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        if (SoundManager.Instance != null) SoundManager.Instance.PlayReloadSound();

        if (ammoText != null)
        {
            ammoText.text = "Reloading...";
        }

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoText();
    }

    private void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            if (currentAmmo > 0)
            {
                ammoText.text = currentAmmo.ToString();
            }
            else
            {
                ammoText.text = "[R] to Reload";
            }
        }
    }

    public void UpgradeGun(GameObject newBulletPrefab, float newFireRate)
    {
        bulletPrefabs = newBulletPrefab;
        isSpreadShot = true;
        fireRate = newFireRate;
        currentAmmo = maxAmmo;
        UpdateAmmoText();
    }
}