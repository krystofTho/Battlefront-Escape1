using UnityEngine;
using TMPro;
using System.Collections;

public class Gun : MonoBehaviour
{
    public enum FireMode { Auto, Semi }

    [Header("Fire Mode")]
    public FireMode fireMode = FireMode.Auto;

    [Header("Damage / Range / Rate")]
    public float damage = 10f;
    public float range = 100f;
    public float fireRate = 15f;

    [Header("Audio")]
    public AudioClip hitSound;
    public AudioSource gunAudioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Header("Ammo")]
    public int maxAmmo = 30;
    [SerializeField] private int currentAmmo = -1;
    public int maxAmmoInventory = 60;
    [SerializeField] private int currentAmmoInventory = 10;
    public float reloadTime = 1.2f;
    public bool isReloading = false;
    public TextMeshProUGUI ammoText;

    [Header("General")]
    public Camera fpsCam;
    public ParticleSystem muzzleFlash;
    private float nextTimeToFire = 0f;
    public Animator animator;
    public WeaponRecoil recoil;

    [Header("Bullet Effects")]
    public Transform gunPoint;
    public TrailRenderer bulletTrail;

    [Header("Bullet Spread")]
    public Vector3 spreadHipFire = new Vector3(0.05f, 0.05f, 0.05f);
    public Vector3 spreadADS = new Vector3(0.01f, 0.01f, 0.01f);

    private scr_CharacterController characterController;

    [Header("Ammo Type")]
    public AmmoType ammoType;
    public enum AmmoType { AmmoType1, AmmoType2 }

    public int CurrentAmmo => currentAmmo;
    public int CurrentAmmoInventory => currentAmmoInventory;

    void Start()
    {
        if (currentAmmo == -1) currentAmmo = maxAmmo;
        characterController = FindFirstObjectByType<scr_CharacterController>();
        if (recoil == null) recoil = GetComponentInParent<WeaponRecoil>();
    }

    void OnEnable()
    {
        isReloading = false;
        if (animator != null)
            animator.SetBool("Reloading", false);

        RefreshAmmoText();
    }

    void Update()
    {
        if (isReloading) return;

        RefreshAmmoText();

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (characterController != null && characterController.isSprinting) return;

        bool fireInput =
            fireMode == FireMode.Auto
                ? Input.GetButton("Fire1")
                : Input.GetButtonDown("Fire1");

        if (fireInput && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    public IEnumerator Reload()
    {
        if (currentAmmo >= maxAmmo) yield break;
        if (isReloading) yield break;

        if (currentAmmoInventory <= 0) yield break;

        isReloading = true;

        bool shouldReturnToAim = (characterController != null && characterController.IsAimHeld());
        if (shouldReturnToAim && characterController != null)
            yield return characterController.AimOutAndWait();

        if (reloadSound != null && gunAudioSource != null)
            gunAudioSource.PlayOneShot(reloadSound);

        if (animator != null)
            animator.SetBool("Reloading", true);

        yield return new WaitForSeconds(reloadTime - 0.25f);

        if (animator != null)
            animator.SetBool("Reloading", false);

        yield return new WaitForSeconds(0.25f);

        int ammoToReload = Mathf.Min(maxAmmo - currentAmmo, currentAmmoInventory);
        currentAmmo += ammoToReload;
        currentAmmoInventory -= ammoToReload;

        isReloading = false;

        if (characterController != null)
            characterController.SetSuppressAim(false);

        RefreshAmmoText();
    }

    public void Shoot()
    {
        if (Time.timeScale == 0f) return;
        if (isReloading) return;
        if (currentAmmo <= 0) return;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (recoil != null)
            recoil.FireRecoil(characterController != null && characterController.isAimingIn);

        currentAmmo--;

        if (gunAudioSource != null && shootSound != null)
            gunAudioSource.PlayOneShot(shootSound);

        Vector3 direction = GetDirection();
        if (Physics.Raycast(gunPoint.position, direction, out RaycastHit hit, range))
        {
            Target target = hit.transform.GetComponent<Target>();
            if (target != null) target.TakeDamage(damage);

            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.OnHit();
                if (gunAudioSource != null && hitSound != null)
                    gunAudioSource.PlayOneShot(hitSound);
            }

            if (bulletTrail != null)
            {
                TrailRenderer trail = Instantiate(bulletTrail, gunPoint.position, Quaternion.identity);
                StartCoroutine(SpawnTrail(trail, hit));
            }
        }

        RefreshAmmoText();
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;

        int before = currentAmmoInventory;
        currentAmmoInventory = Mathf.Clamp(currentAmmoInventory + amount, 0, maxAmmoInventory);

        if (gameObject.activeInHierarchy && before != currentAmmoInventory)
            RefreshAmmoText();
    }

    private void RefreshAmmoText()
    {
        if (ammoText != null)
            ammoText.text = currentAmmo + " / " + currentAmmoInventory;
    }

    private Vector3 GetDirection()
    {
        Vector3 direction = fpsCam.transform.forward;

        Vector3 selectedSpread =
            (characterController != null && characterController.isAimingIn)
                ? spreadADS
                : spreadHipFire;

        direction += new Vector3(
            Random.Range(-selectedSpread.x, selectedSpread.x),
            Random.Range(-selectedSpread.y, selectedSpread.y),
            Random.Range(-selectedSpread.z, selectedSpread.z)
        );

        direction.Normalize();
        return direction;
    }

    private IEnumerator SpawnTrail(TrailRenderer trail, RaycastHit hit)
    {
        float time = 0f;
        Vector3 startPosition = gunPoint.position;
        trail.transform.position = startPosition;

        while (time < 1f)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hit.point, time);
            time += Time.deltaTime / trail.time;
            yield return null;
        }

        trail.transform.position = hit.point;
        Destroy(trail.gameObject, trail.time);
    }
}
