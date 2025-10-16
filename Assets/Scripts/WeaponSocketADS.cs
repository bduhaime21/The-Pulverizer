using UnityEngine;

public class WeaponSocketADS : MonoBehaviour
{
    [Header("References")]
    public Transform Gun;         // Gun's position
    public Transform HipfirePos;  // Hipfire position
    public Transform AimingPos;   // ADS position
    public Transform CurrentPos;  // Starting position
    public bool IsAiming;

    [Header("General")]
    public float AimSpeed = 4f;    // ADS speed

    [Tooltip("Private")]
    private Vector3 OffsetPos;
    private Vector3 OffsetRot;

    private void Awake()
    {
        // Get all direct children of WeaponSocketADS
        foreach (Transform child in transform)
        {
            if (child.name.Contains("HipfirePos"))
            {
                HipfirePos = child;
            }
            else if (child.name.Contains("AimingPos"))
            {
                AimingPos = child;
            }
        }

        if (HipfirePos == null || AimingPos == null)
        {
            Debug.LogError("WeaponSocketADS: HipfirePos or AimingPos child not found under " + gameObject.name);
        }

        CurrentPos = HipfirePos;
        IsAiming = false;
    }

    private void Start()
    {
        // Make sure gun is set
        if (Gun == null && HipfirePos != null && HipfirePos.childCount > 0)
        {
            Gun = HipfirePos.GetChild(0);
        }

        WeaponOffset wo = Gun.GetComponent<WeaponOffset>();
        //OffsetPos = wo.AimPosition;
        //OffsetRot = wo.AimRotation;

        if (wo != null)
        {
            //OffsetPos = wo.AimPosition;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos;
        Quaternion targetRot;

        // Aiming
        if (Input.GetButtonDown("Aim"))
        {
            CurrentPos = AimingPos;
            IsAiming = true;
        }
        // Returning to hipfire
        else if (Input.GetButtonUp("Aim"))
        {
            CurrentPos = HipfirePos;
            IsAiming = false;
        }
        
        if (IsAiming == true)
        {
            // set target position/rotation and the offset location
            targetPos = CurrentPos.TransformPoint(OffsetPos);
            targetRot = CurrentPos.rotation * Quaternion.Euler(OffsetRot);
        }
        else
        {
            // set target position/rotation back to normal by setting offset to 0
            targetPos = CurrentPos.TransformPoint(0f,0f,0f);
            targetRot = CurrentPos.rotation * Quaternion.Euler(0f,0f,0f);
        }

        Gun.position = Vector3.Lerp(Gun.position, targetPos, Time.deltaTime * AimSpeed);
        Gun.rotation = Quaternion.Slerp(Gun.rotation, targetRot, Time.deltaTime * AimSpeed);
    }
}
