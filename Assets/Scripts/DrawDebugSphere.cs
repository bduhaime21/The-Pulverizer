using UnityEngine;

public class DrawDebugSphere : MonoBehaviour
{
    [Header("References")]
    public Transform SphereTransform;
    [Range(0.1f, 1f)] public float SphereRadius = 0.1f;

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(SphereTransform.position, SphereRadius);
    }
}
