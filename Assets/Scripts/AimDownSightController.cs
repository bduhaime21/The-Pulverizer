using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimDownSightController : MonoBehaviour
{
    public Rig RightArmRig;             // Rig used for the right arm
    public Rig WeaponAimRig;            // Rig used for the weapon
    public float ADSLerpSpeed = 5f;

    private InputManager inputManager;
    private float TargetWeight = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        if (inputManager.player.Aim.inProgress)
        {
            TargetWeight = 1f;
        } else
            TargetWeight = 0f;

        // Smoothly blend rig weight
        RightArmRig.weight = Mathf.Lerp(RightArmRig.weight, TargetWeight, Time.deltaTime * ADSLerpSpeed);
        WeaponAimRig.weight = Mathf.Lerp(RightArmRig.weight, TargetWeight, Time.deltaTime * ADSLerpSpeed);
    }
}
