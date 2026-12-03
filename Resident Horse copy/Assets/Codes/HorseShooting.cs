
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class HorseShooting : MonoBehaviour
{
    [Header("Shooting")]
    public Transform firePoint;
    public float range = 50f;
    public int damage = 1;
    public float fireRate = 0.5f;

    [Header("Aiming")]
    public float aimRange = 30f;
    public float aimRotationSpeed = 360f;
    public bool isAiming;
    public LineRenderer aimLaser;
    public float laserWidth = 0.04f;

    [Header("Ammo")]
    public int magazineSize = 6;
    public int ammo = 6;
    public int reserveAmmo = 24;
    public int maxReserveAmmo = 120;

    [Header("Ammo UI")]
    public TMP_Text ammoText;
    public TMP_Text reloadText;

    [Header("Effects")]
    public AudioSource gunSound;
    public ParticleSystem muzzleFlash;

    private ZombieHealth currentTarget;
    private float nextFireTime;

    void Start()
    {
        ammo = magazineSize;
        UpdateAmmoUI();

        if (aimLaser != null)
        {
            aimLaser.positionCount = 2;
            aimLaser.useWorldSpace = true;
            aimLaser.startWidth = laserWidth;
            aimLaser.endWidth = laserWidth;
            aimLaser.startColor = Color.red;
            aimLaser.endColor = Color.red;
            aimLaser.enabled = false;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Keyboard.current == null || Mouse.current == null)
            return;

        isAiming = Mouse.current.rightButton.isPressed;

        if (isAiming)
        {
            FindTarget();
            AimAtTarget();
            UpdateLaser();

            if (Mouse.current.leftButton.wasPressedThisFrame
                && Time.time >= nextFireTime)
            {
                Shoot();
            }
        }
        else
        {
            currentTarget = null;

            if (aimLaser != null)
                aimLaser.enabled = false;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reload();
        }
    }

    void Reload()
    {
        if (ammo >= magazineSize || reserveAmmo <= 0)
            return;

        int neededAmmo = magazineSize - ammo;

        int reloadAmount = Mathf.Min(
            neededAmmo, reserveAmmo);

        ammo += reloadAmount;
        reserveAmmo -= reloadAmount;

        UpdateAmmoUI();
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo = Mathf.Clamp(
            reserveAmmo + amount, 0, maxReserveAmmo);

        UpdateAmmoUI();
    }

    void FindTarget()
    {
        ZombieHealth[] zombies =
            FindObjectsByType<ZombieHealth>(
                FindObjectsSortMode.None);

        currentTarget = null;
        float closestDistance = aimRange;

        foreach (ZombieHealth zombie in zombies)
        {
            float distance = Vector3.Distance(
                transform.position,
                zombie.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = zombie;
            }
        }
    }

    void AimAtTarget()
    {
        if (currentTarget != null)
        {
            Vector3 direction =
                currentTarget.transform.position -
                transform.position;

            direction.y = 0;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    aimRotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            float turn =
                (Keyboard.current.dKey.isPressed ? 1f : 0f) -
                (Keyboard.current.aKey.isPressed ? 1f : 0f);

            transform.Rotate(
                0,
                turn * 100f * Time.deltaTime,
                0);
        }
    }

    Vector3 GetAimDirection()
    {
        if (currentTarget != null)
        {
            Collider targetCollider =
                currentTarget.GetComponentInChildren<Collider>();

            if (targetCollider != null)
            {
                return (targetCollider.bounds.center -
                        firePoint.position).normalized;
            }
        }

        return firePoint.forward;
    }

    bool GetShotHit(out RaycastHit hit)
    {
        Vector3 direction = GetAimDirection();

        RaycastHit[] hits = Physics.RaycastAll(
            firePoint.position,
            direction,
            range,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        System.Array.Sort(hits,
            (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit candidate in hits)
        {
            if (candidate.collider.transform == transform ||
                candidate.collider.transform.IsChildOf(transform))
                continue;

            hit = candidate;
            return true;
        }

        hit = default;
        return false;
    }

    void UpdateLaser()
    {
        if (aimLaser == null || firePoint == null)
            return;

        aimLaser.enabled = true;

        Vector3 endPoint =
            firePoint.position + GetAimDirection() * range;

        if (GetShotHit(out RaycastHit hit))
        {
            endPoint = hit.point;
        }

        aimLaser.SetPosition(0, firePoint.position);
        aimLaser.SetPosition(1, endPoint);
    }

    void Shoot()
    {
        if (firePoint == null || !isAiming)
            return;

        if (ammo <= 0)
        {
            UpdateAmmoUI();
            return;
        }

        ammo--;
        nextFireTime = Time.time + fireRate;

        UpdateAmmoUI();

        if (gunSound != null)
            gunSound.Play();

        if (muzzleFlash != null)
        {
            muzzleFlash.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

            muzzleFlash.Play();
        }

        if (GetShotHit(out RaycastHit hit))
        {
            ZombieHealth zombie =
                hit.collider.GetComponentInParent<ZombieHealth>();

            if (zombie != null)
                zombie.TakeDamage(damage);
        }
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = ammo.ToString("00") +
                " / " + reserveAmmo.ToString("00");

            if (ammo == 0)
                ammoText.color = Color.red;
            else if (ammo <= 2)
                ammoText.color = Color.yellow;
            else
                ammoText.color = Color.white;
        }

        if (reloadText != null)
        {
            reloadText.gameObject.SetActive(ammo <= 0);

            if (reserveAmmo > 0)
                reloadText.text = "PRESS R TO RELOAD";
            else
                reloadText.text = "FIND AMMO!";
        }
    }
}
