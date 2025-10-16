using UnityEngine;
using UnityEngine.Animations;

public class WeaponSetup : MonoBehaviour
{
    public Transform LeftHandIKTarget; // Dragged in prefab
    private AimConstraint AimConstraint;

    void Awake()
    {
        AimConstraint = GetComponent<AimConstraint>();
    }

    // Call this right after spawning the weapon
    public void AssignAimTarget(Transform aimTarget)
    {
        if (AimConstraint != null && aimTarget != null)
        {
            ConstraintSource source = new ConstraintSource();
            source.sourceTransform = aimTarget;
            source.weight = 1f;

            AimConstraint.AddSource(source);
            AimConstraint.constraintActive = true;
        }
    }
}
