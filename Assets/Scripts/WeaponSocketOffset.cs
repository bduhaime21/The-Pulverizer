using UnityEngine;

public class WeaponOffset : MonoBehaviour
{
    [Header("Weapon Socket")]
    public Vector3 weaponSocketPosition;
    public Quaternion weaponSocketRotation;

    [Header("Right Hand Target")]
    public Vector3 rightHandAimPosition;
    public Vector3 rightHandHipfirePosition;

    [Header("Left Hand Target")]
    public Vector3 leftHandAimPosition;
    public Quaternion leftHandAimRotation;

    [Header("Weapon Aim")]
    public Vector3 weaponRigOffset;
}