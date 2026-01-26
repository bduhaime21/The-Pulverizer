using System.Collections;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Static References")]
    public Transform[] bulletSpawn;     // spawn location for the bullet
    public GameObject bulletPrefab;     // bullet object prefab

    [Header("Dynamic References")]
    public Camera playerCamera;         // For bullet direction

    [Header("Private References")]
    private AudioManager audioManager;   // REF to play sound effects for guns
    private WeaponOffset weaponOffset;   // REF to adjust gun positions for ADS and hipfire

    [Header("Weapon")]
    public FiringMode CurrentShootingMode;      // firing mode of the gun
    public int MagazineSize;                    // gun's magazine size + 1 for the chamber
    public int AmmoReserveSize;                 // ammo size in the ammo reserve
    public float FireRate;                      // how fast the gun can fire
    public int weaponDamage;                    // how much damage the weapon does
    public float ReloadTime = 1.5f;             // how long it takes to reload
    public float bulletSpeed = 5f;              // How fast the bullet travels
    public bool isRifle = false;                // For which animation to play for the hands
    public bool isSingleReload = false;         // For if the reload is a single shell at a time

    [Header("Burst Mode Only")]
    public int BulletsPerBurst = 3;     // amount for each burst
    public int BulletsPerSpread = 5;    // amount for each spread

    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private int BurstBulletsLeft;        // amount left for the burst
    private int CurrentAmmo;             // amount ready to be fired
    private int CurrentAmmoReserve;      // amount in the ammo reserve

    private UserInterfaceManager HUD;    // REF for UI changes

    private ProjectileController projectileCtrl;

    private bool IsReloading = false;    // if player reloading
    private bool AllowReset = true;      // if allowed to shoot again
    private bool IsShooting;             // if currently shooting
    private bool ReadyToFire;            // if ready to fire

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

        audioManager = this.GetComponent<AudioManager>();
        weaponOffset = this.GetComponent<WeaponOffset>();
    }

    // start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // fill current ammo to starting magazine size + 1 for the chamber
        CurrentAmmo = MagazineSize;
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
            audioManager.Play("Fire");  // Play fire audio

            // Spawn bullet (make sure bullet spawnpoints list is not empty on the weapon)
            GameObject projectileObj = Instantiate(bulletPrefab, bulletSpawn[0].position, bulletSpawn[0].rotation);
            projectileObj.transform.SetParent(null);   // Unparent object

            projectileCtrl = projectileObj.GetComponent<ProjectileController>();
            projectileCtrl.SetProjectileDamage(weaponDamage);
        }
        else
        {
            audioManager.Play("Fire");  // Play fire audio

            for (int SpreadIndex = 0; SpreadIndex < bulletSpawn.Length - 1; SpreadIndex++)
            {
                // Spawn bullet
                GameObject projectileObj = Instantiate(bulletPrefab, bulletSpawn[SpreadIndex].position, bulletSpawn[SpreadIndex].rotation);
                projectileObj.transform.SetParent(null);   // Unparent object

                projectileCtrl = projectileObj.GetComponent<ProjectileController>();
                projectileCtrl.SetProjectileDamage(weaponDamage);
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

    // Play on reload for duration(float)
    IEnumerator Reload(float reloadTime)
    {
        IsReloading = true;
        ReadyToFire = false;

        audioManager.Play("Mag unload");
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

        if (isSingleReload)
        {
            for (int i = 0; i < MagazineSize; i++)
            {
                audioManager.Play("Mag insert");
                UpdateCurrentAmmoUI(i);
                yield return new WaitForSeconds(0.5f);
            }
        }
        else
        {
            audioManager.Play("Mag insert");
        }

        UpdateCurrentAmmoUI(CurrentAmmo);

        yield return new WaitForSeconds(0.5f);
        audioManager.Play("Chamber slide");
        yield return new WaitForSeconds(0.8f);
        ReadyToFire = true;
        IsReloading = false;
    }
    
    // Wait for how many seconds
    IEnumerator DryFireSound(float delayTime)
    {
        // Play empty mag sound
        audioManager.Play("Dry fire");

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