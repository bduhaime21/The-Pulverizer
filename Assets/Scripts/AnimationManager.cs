using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AnimationManager : MonoBehaviour
{
    [Header("Static References")]
    public Animator animator;
    public Transform weaponSocket;

    [Header("Animator Right Hand")]
    public TwoBoneIKConstraint rightArmIK;
    public Transform rightHandTarget;

    [Header("Animator Left Hand")]
    public TwoBoneIKConstraint leftHandIK;
    public Transform leftHandTarget;

    [Header("Animator Weapon")]
    public MultiAimConstraint weaponAimMultiAimConstraint;

    [Header("Dynamic References")]
    public WeaponOffset weaponOffset;

    [Header("Animation")]
    public float aimWeightSpeed = 5f;
    public float aimInterpSpeed = 2f;


    /*------------------------
         *** PRIVATE ***
    ------------------------*/

    private float targetWeight = 0f;
    private InputManager inputManager;
    private Vector3 rightHandTargetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // get the input script and store reference
        inputManager = GetComponent<InputManager>();
        // Set the value of offset for the weapon aim rig
        SetMultiAimOffset(weaponOffset.weaponRigOffset);
    }

    void Update()
    {
        if (inputManager.player.Aim.inProgress)
        {
            targetWeight = 1f;
            rightHandTargetPos = weaponOffset.rightHandAimPosition;
        }
        else {
            targetWeight = 0.7f;
            rightHandTargetPos = weaponOffset.rightHandHipfirePosition;
        }

        // Smoothly blend rig weight
        rightArmIK.weight = Mathf.Lerp(rightArmIK.weight, targetWeight, Time.deltaTime * aimWeightSpeed);

        // Smoothly set the right hand target position to the correct weapon offset position
        rightHandTarget.transform.localPosition = Vector3.MoveTowards(
            rightHandTarget.transform.localPosition,
            rightHandTargetPos,
            aimInterpSpeed * Time.deltaTime
        );
    }

    // Set the offset for the weapon Rig
    public void SetMultiAimOffset(Vector3 offset)
    {
        var data = weaponAimMultiAimConstraint.data;
        data.offset = offset;
        weaponAimMultiAimConstraint.data = data;
    }

    // Called from PlayerInventory on awake to get the WeaponOffset script
    public void GetWeaponOffset(GameObject weaponObj)
    {
        weaponOffset = weaponObj.GetComponent<WeaponOffset>();
    }

    // Set the transform of the weapon socket
    public void SetWeaponSocketTransform()
    {
        weaponSocket.transform.SetLocalPositionAndRotation(weaponOffset.weaponSocketPosition, weaponOffset.weaponSocketRotation);
    }

    // Set the transform of the left hand
    public void SetLeftHandTransform()
    {
        leftHandTarget.transform.SetPositionAndRotation(weaponOffset.leftHandAimPosition, weaponOffset.leftHandAimRotation);
    }
}
