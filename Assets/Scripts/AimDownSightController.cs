using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimDownSightController : MonoBehaviour
{
    public Rig ADSRig;                  // Drag ADS_Rig here
    public float ADSLerpSpeed = 10f;
    private float TargetWeight = 0f;

    void Update()
    {
        if (Input.GetButton("Aim"))
        {
            // Right Mouse Button to ADS
            TargetWeight = 1f;
        } else
            TargetWeight = 0f;

        Debug.Log(TargetWeight);

        // Smoothly blend rig weight
        ADSRig.weight = Mathf.Lerp(ADSRig.weight, TargetWeight, Time.deltaTime * ADSLerpSpeed);
    }
}
