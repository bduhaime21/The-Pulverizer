using UnityEngine;

public class WeaponOffset : MonoBehaviour
{
    [Header("Weapon Socket Transform")]
    public Vector3 weaponSocketPos;
    public Vector3 weaponSocketRot;

    [Header("Righthand Hipfire Transform")]
    public Vector3 righthandHipfirePos;

    [Header("Righthand Aiming Transform")]
    public Vector3 righthandAimingPos;

    [Header("Lefthand Transform")]
    public Vector3 lefthandPos;
    public Vector3 lefthandRot;

    [Header("Weapon Aiming Rig Offset")]
    public Vector3 weaponRigOffset;
}