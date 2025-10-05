using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimDownSightController : MonoBehaviour
{
    public Rig ADSRig;                  // Rig used for ADS
    public float ADSLerpSpeed = 5f;
    private float TargetWeight = 0f;

    void Update()
    {
        if (Input.GetButton("Aim"))
        {
            // Right Mouse Button to ADS
            TargetWeight = 1f;
        } else
            TargetWeight = 0f;

        // Smoothly blend rig weight
        ADSRig.weight = Mathf.Lerp(ADSRig.weight, TargetWeight, Time.deltaTime * ADSLerpSpeed);
    }
}
