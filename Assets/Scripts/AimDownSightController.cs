using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimDownSightController : MonoBehaviour
{
    public TwoBoneIKConstraint RightArmIK;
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
        }
        else {
            TargetWeight = 0f;
        }

        // Smoothly blend rig weight
        RightArmIK.weight = Mathf.Lerp(RightArmIK.weight, TargetWeight, Time.deltaTime * ADSLerpSpeed);
    }
}
