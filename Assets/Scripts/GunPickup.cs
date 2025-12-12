using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public GameObject weaponSocket;
    public GameObject weaponPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Spawn the prefab as a child of the parent transform
        Instantiate(weaponPrefab, weaponSocket.transform);
        
        // Set the weapon socket position and rotation
        weaponSocket.transform.SetLocalPositionAndRotation(weaponSocket.transform.localPosition, weaponSocket.transform.localRotation);
    }
}
