using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Static References")]
    public Transform weaponSocket;
    public AnimationManager animManager;

    [Header("Dynamic References")]
    public GameObject primaryWeapon;
    public GameObject secondaryWeapon;

    private bool hasPrimaryGun = false;
    private bool hasSecondaryGun = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        SetPrimaryWeapon();
    }

    public void SetPrimaryWeapon()
    {
        if (hasPrimaryGun == false)
        {
            GameObject primaryWeaponObj = Instantiate(primaryWeapon, weaponSocket);
            hasPrimaryGun = true;

            animManager.SetWeaponOffset(primaryWeapon);
        }
    }

    public void SetSecondaryWeapon()
    {
        if (hasSecondaryGun == false)
        {
            // Attach the gun game object to the player's weapon socket location
        }
    }
}
