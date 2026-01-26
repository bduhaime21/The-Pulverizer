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
    public float aimWeightSpeed = 8f;
    public float aimInterpSpeed = 2f;


    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private float targetWeight;
    private float weaponTargetWeight;
    private InputManager inputManager;
    private Vector3 righthandTargetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // get the input script and store reference
        inputManager = GetComponent<InputManager>();

        // Set the value of offset for the weapon aim rig
        SetMultiAimOffset(weaponOffset.weaponRigOffset);

        // Set righthand position
        righthandTargetPos = weaponOffset.righthandHipfirePos;
    }

    void Update()
    {
        // Smoothly set the right hand target position to the correct weapon offset position
        rightHandTarget.transform.localPosition = Vector3.MoveTowards(rightHandTarget.transform.localPosition, righthandTargetPos, aimInterpSpeed * Time.deltaTime);

        // Smoothly blend out weapon rig weight
        weaponAimMultiAimConstraint.weight = weaponTargetWeight;

        if (inputManager.player.Aim.inProgress)
        {
            targetWeight = 1.0f;
            weaponTargetWeight = 0.0f;
            // Set righthand transform to aiming position and rotation
            righthandTargetPos = weaponOffset.righthandAimingPos;

            // Smoothly blend rig weight
            rightArmIK.weight = Mathf.Lerp(rightArmIK.weight, targetWeight, Time.deltaTime * aimWeightSpeed);

        }
        else {
            targetWeight = 0.7f;
            weaponTargetWeight = 1.0f;
            // Set righthand transform to hipfire position and rotation
            righthandTargetPos = weaponOffset.righthandHipfirePos;

            // Smoothly blend rig weight
            rightArmIK.weight = Mathf.Lerp(rightArmIK.weight, targetWeight, Time.deltaTime * aimWeightSpeed);
        }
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
        weaponSocket.transform.localPosition = weaponOffset.weaponSocketPos;
        weaponSocket.transform.localRotation = Quaternion.Euler(weaponOffset.weaponSocketRot);

    }

    // Set the transform of the left hand
    public void SetLeftHandTransform()
    {
        leftHandTarget.transform.localPosition = weaponOffset.lefthandPos;
        leftHandTarget.transform.localRotation = Quaternion.Euler(weaponOffset.lefthandRot);
    }

    // Set the bool value in the animation parameters
    public void SetAnimIsRifle(bool input)
    {
        animator.SetBool("IsRifle", input);
    }
}