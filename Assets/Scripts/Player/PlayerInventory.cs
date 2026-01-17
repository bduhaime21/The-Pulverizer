using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Static References")]
    public AnimationManager animManager;
    public Transform weaponSocket;

    [Header("Dynamic References")]
    public GameObject currentWeapon;
    public GameObject secondaryWeapon;

    /*------------------------
         *** PRIVATE ***
    ------------------------*/

    private bool hasPrimaryGun = false;
    private bool hasSecondaryGun = false;
    private WeaponController currentWeaponController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // Set the current weapon
        SetCurrentWeapon();
        
        // Call the function and use the input from the WeaponController script value
        animManager.SetAnimIsRifle(currentWeapon.GetComponent<WeaponController>().isRifle);
    }

    // Set the current weapon
    public void SetCurrentWeapon()
    {
        if (hasPrimaryGun == false)
        {
            Instantiate(currentWeapon, weaponSocket);
            hasPrimaryGun = true;

            // Set the weapon offset reference in AnimationManager
            animManager.GetWeaponOffset(currentWeapon);

            // Set the weapon socket transform
            animManager.SetWeaponSocketTransform();

            // Set the left hand transform
            animManager.SetLeftHandTransform();
        }
    }

    // Set the secondary weapon
    public void SetSecondaryWeapon()
    {
        if (hasSecondaryGun == false)
        {
            // Attach the gun game object to the player's weapon socket location
        }
    }
}
