using System.Collections;
using UnityEngine;
using TMPro;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    public Transform[] BulletSpawns;    // spawn location for bullet
    public GameObject BulletPrefab;     // bullet object prefab
    public AudioManager AudioManager;   // REF to play sound effects for guns
    public WeaponOffset Offset;         // REF to adjust gun positions for ADS and hipfire

    [Header("General")]
    public FiringMode CurrentShootingMode;      // firing mode of the gun
    public int MagazineSize;                    // gun's magazine size + 1 for the chamber
    public int AmmoReserveSize;                 // ammo size in the ammo reserve
    public float FireRate;                      // how fast the gun can fire
    public float ReloadTime = 1.5f;             // how long it takes to reload

    [Tooltip("Private")]
    private int CurrentAmmo;            // amount ready to be fired
    private int CurrentAmmoReserve;     // amount in the ammo reserve

    [Header("Bullet")]
    public int BulletsPerBurst = 3;     // amount for each burst
    public int BulletsPerSpread = 5;    // amount for each spread
    [Tooltip("Private")]
    private int BurstBulletsLeft;       // amount left for the burst


    [Header("UI")]
    public UserInterfaceManager HUD;      // REF for UI changes

    [Tooltip("Private")]
    private bool IsReloading = false;       // if player reloading
    private bool AllowReset = true;         // if allowed to shoot again
    private bool IsShooting;                // if currently shooting
    private bool ReadyToFire;               // if ready to fire

    // firing mode for the gun
    public enum FiringMode
    {
        Single,
        Burst,
        Auto,
        Spread
    }

    // when being loaded
    void Awake()
    {
        // so the player can fire
        ReadyToFire = true;
        // set burst left to starting amount
        BurstBulletsLeft = BulletsPerBurst;
        // set HUD reference
        HUD = UserInterfaceManager.Instance;
    }

    // start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // fill current ammo to starting magazine size + 1 for the chamber
        CurrentAmmo = MagazineSize + 1;
        CurrentAmmoReserve = AmmoReserveSize;

        // Set current ammo text
        UpdateCurrentAmmoUI(CurrentAmmo);
        SetAmmoPoolUI(AmmoReserveSize);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        if (CurrentShootingMode == FiringMode.Auto)
        {
            IsShooting = Input.GetButton("Fire");
        }
        else if (CurrentShootingMode == FiringMode.Single ||
                CurrentShootingMode == FiringMode.Burst ||
                CurrentShootingMode == FiringMode.Spread)
        {
            IsShooting = Input.GetButtonDown("Fire");
        }

        if (ReadyToFire && IsShooting && !IsReloading)
        {
            BurstBulletsLeft = BulletsPerBurst;
            FireWeapon();
        }

        // When reload button is pressed and not reloading | the current ammo is less than magazine size
        if (Input.GetButtonDown("Reload") && !IsReloading && CurrentAmmo < MagazineSize)
        {
            if (CurrentAmmoReserve != 0)
            {
                // Start reload Enum
                StartCoroutine(Reload(ReloadTime));
            }

            // Play empty ammo audio

        }
    }
    
    // Fire projectile
    void FireWeapon()
    {
        // Set false so player can not shoot all at the same time
        ReadyToFire = false;

        if (CurrentAmmo == 0)
        {
            StartCoroutine(DryFireSound(0.5f));
            return; // Exit function to not spawn the bullet
        }

        if (CurrentShootingMode != FiringMode.Spread)
        {
            // Spawn bullet
            GameObject projectile = Instantiate(BulletPrefab, BulletSpawns[0].position, BulletSpawns[0].rotation);
            AudioManager.Play("Fire");  // Play fire audio
            projectile.transform.SetParent(null);   // Unparent object
        }
        else
        {
            AudioManager.Play("Fire");  // Play fire audio

            for (int SpreadIndex = 0; SpreadIndex < BulletSpawns.Length - 1; SpreadIndex++)
            {
                // Spawn bullet
                GameObject projectile = Instantiate(BulletPrefab, BulletSpawns[SpreadIndex].position, BulletSpawns[SpreadIndex].rotation);
                projectile.transform.SetParent(null);   // Unparent object
            }
        }

        // Check if done firing
        if (AllowReset)
        {
            Invoke(nameof(ResetShot), FireRate);
            AllowReset = false;
        }

        // If burst mode is current firing mode and the burst has enough ammo left
        if (CurrentShootingMode == FiringMode.Burst && BurstBulletsLeft > 1)
        {
            // Decerment the burst bullet amount
            BurstBulletsLeft--;
            // Fire the weapon again
            Invoke(nameof(FireWeapon), FireRate);
        }
        
        // Decrement current ammo
        CurrentAmmo--;
        // Update the HUD for the ammo
        UpdateCurrentAmmoUI(CurrentAmmo);
    }

    // Reloading for long the reload time is set for
    IEnumerator Reload(float reloadTime)
    {
        IsReloading = true;
        ReadyToFire = false;

        AudioManager.Play("Mag unload");
        UpdateCurrentAmmoUI(0);

        if (CurrentAmmoReserve >= MagazineSize)
        {
            UpdateAmmoPoolUI(MagazineSize);
            CurrentAmmo = MagazineSize;
        }
        else if (CurrentAmmoReserve < MagazineSize)
        {
            CurrentAmmo = CurrentAmmoReserve;
            UpdateAmmoPoolUI(CurrentAmmoReserve);
        }

        yield return new WaitForSeconds(reloadTime);

        AudioManager.Play("Mag insert");
        UpdateCurrentAmmoUI(CurrentAmmo);

        yield return new WaitForSeconds(0.5f);
        AudioManager.Play("Chamber slide");
        yield return new WaitForSeconds(0.8f);
        ReadyToFire = true;
        IsReloading = false;
    }
    
    // Wait for how many seconds
    IEnumerator DryFireSound(float delayTime)
    {
        // Play empty mag sound
        AudioManager.Play("Dry fire");

        yield return new WaitForSeconds(delayTime);
        Invoke(nameof(ResetShot), FireRate);
    }

    // Allow the player to fire
    private void ResetShot()
    {
        ReadyToFire = true;
        AllowReset = true;
    }

    // Update current ammo text inside HUD
    void UpdateCurrentAmmoUI(int currentAmmo)
    {
        if (UserInterfaceManager.Instance != null)
        {
            UserInterfaceManager.Instance.UpdateCurrentAmmoHUD(currentAmmo);
        }
    }

    // Update ammo pool text inside HUD
    void UpdateAmmoPoolUI(int ammoPoolChange)
    {

        if (UserInterfaceManager.Instance != null)
        {
            CurrentAmmoReserve -= ammoPoolChange;
            UserInterfaceManager.Instance.UpdateAmmoPoolHUD(CurrentAmmoReserve);
        }
    }

    // Update starting ammo pool text inside HUD
    void SetAmmoPoolUI(int maxAmmoPool)
    {
        if (UserInterfaceManager.Instance != null)
        {
            UserInterfaceManager.Instance.SetAmmoPoolHUD(maxAmmoPool);
        }
    }
}