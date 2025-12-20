using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AnimationManager : MonoBehaviour
{
    [Header("References")]
    public TwoBoneIKConstraint rightArmIK;
    public MultiAimConstraint weaponMultiAimConstraint;
    public Transform rightHandTarget;
    public Animator animator;
    public WeaponOffset weaponOffset;

    [Header("Other")]
    public float aimWeightSpeed = 5f;
    public float aimInterpSpeed = 2f;

    private InputManager inputManager;

    private float targetWeight = 0f;

    private Vector3 rightHandTargetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputManager = GetComponent<InputManager>();
        SetMultiAimOffset(weaponOffset.offsetWeaponMultiAim);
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
}
