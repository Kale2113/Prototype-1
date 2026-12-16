using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;
public class ProjectileLauncher : MonoBehaviour
{
    [Header("Projectile")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float launchForce = 18f;

    [Header("Shooting")]
    public float cooldown = 0.5f; // Time between shots
    private float nextFireTime = 0f;

    [Header("Magazine")]
    public int magazineSize = 3; // Maximum shots per magazine
    private int currentAmmo;

    public float reloadTime = 2f; // Time to reload
    private bool isReloading = false;

    [Header("UI")]
    public TMP_Text ammoText;
    public Image reloadCircle;

    private void Start()
    {
        currentAmmo = magazineSize;

        UpdateAmmoUI();

        if (reloadCircle != null)
        {
            reloadCircle.fillAmount = 0f;
            reloadCircle.gameObject.SetActive(false);
        }
    }
    
    void Update()
    {
        if (isReloading)
            return;

        if (Keyboard.current != null &&
        Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }
    void Shoot()
    {

        // Check cooldown
        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        GameObject projectile = Instantiate(
        projectilePrefab,
        firePoint.position,
        firePoint.rotation
        );

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        rb.AddForce(
        firePoint.forward * launchForce,
        ForceMode.Impulse
        );

        Destroy(projectile, 5f);

        currentAmmo--;

        nextFireTime = Time.time + cooldown;

        UpdateAmmoUI();

        Debug.Log("Ammo: " + currentAmmo + "/" + magazineSize);

        // Automatically reload when magazine is empty
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
        }
    }

    System.Collections.IEnumerator Reload()
    {
        if (isReloading || currentAmmo >= magazineSize)
            yield break;

        isReloading = true;
        float elapsed = 0f;

        if (reloadCircle != null)
        {
            reloadCircle.gameObject.SetActive(true);
            reloadCircle.fillAmount = 0f;
        }

        // Animate reload circle
        while (elapsed < reloadTime)
        {
            elapsed += Time.deltaTime;

            if (reloadCircle != null)
            {
                reloadCircle.fillAmount =
                    Mathf.Clamp01(elapsed / reloadTime);
            }

            yield return null;
        }

        Debug.Log("Reloading. . . .");

        currentAmmo = magazineSize;
        UpdateAmmoUI();

        if (reloadCircle != null)
        {
            reloadCircle.fillAmount = 0f;
            reloadCircle.gameObject.SetActive(false);
        }

        isReloading = false;
        Debug.Log("Reload complete!");
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + " / " + magazineSize;
        }
    }

    
}