using UnityEngine;

public class WeaponSocketADS : MonoBehaviour
{
    [Header("References")]
    public Transform Gun;         // Gun's position
    public Transform HipfirePos;  // Hipfire position
    public Transform AimingPos;   // ADS position
    public Transform CurrentPos;  // Starting position

    [Header("General")]
    public float AimSpeed = 6f;    // ADS speed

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
    }

    private void Start()
    {
        // Make sure gun is set
        if (Gun == null && HipfirePos != null && HipfirePos.childCount > 0)
        {
            Gun = HipfirePos.GetChild(0);
        }

        WeaponOffset wo = Gun.GetComponent<WeaponOffset>();
        OffsetPos = wo.AimPosition;
        OffsetRot = wo.AimRotation;

        if (wo != null)
        {
            OffsetPos = wo.AimPosition;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Aiming
        if (Input.GetButtonDown("Aim"))
        {
            CurrentPos = AimingPos;
            
        }
        // Returning to hipfire
        else if (Input.GetButtonUp("Aim"))
        {
            CurrentPos = HipfirePos;
        }

        // Convert local offset into world space relative to CurrentTarget
        Vector3 targetPos = CurrentPos.TransformPoint(OffsetPos);
        Quaternion targetRot = CurrentPos.rotation * Quaternion.Euler(OffsetRot);

        Gun.position = Vector3.Lerp(Gun.position, targetPos, Time.deltaTime * AimSpeed);
        Gun.rotation = Quaternion.Slerp(Gun.rotation, targetRot, Time.deltaTime * AimSpeed);
    }
}
