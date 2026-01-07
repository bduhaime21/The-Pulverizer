using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AnimationManager : MonoBehaviour
{
    [Header("Static References")]
    public TwoBoneIKConstraint rightArmIK;
    public TwoBoneIKConstraint leftHandIK;
    public MultiAimConstraint weaponMultiAimConstraint;
    public Transform rightHandTarget;
    public Animator animator;
    public WeaponOffset weaponOffset;

    [Header("Animation Settings")]
    public float aimWeightSpeed = 5f;
    public float aimInterpSpeed = 2f;

    [Header("Private References")]
    private InputManager inputManager;

    [Header("Private")]
    private float targetWeight = 0f;
    private Vector3 rightHandTargetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputManager = GetComponent<InputManager>();
        SetMultiAimOffset(weaponOffset.offsetWeaponMultiAim);
        // Set the left arm IK source target to the weapon left hand target
    }

    void Update()
    {
        if (inputManager.player.Aim.inProgress)
        {
            targetWeight = 1f;
            rightHandTargetPos = weaponOffset.offsetAimPosition;
        }
        else {
            targetWeight = 0.9f;
            rightHandTargetPos = weaponOffset.offsetHipfirePosition;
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

    public void SetMultiAimOffset(Vector3 offset)
    {
        var data = weaponMultiAimConstraint.data;
        data.offset = offset;
        weaponMultiAimConstraint.data = data;
    }

    public void SetWeaponOffset(GameObject weaponObj)
    {
        weaponOffset = weaponObj.GetComponent<WeaponOffset>();
    }
}
