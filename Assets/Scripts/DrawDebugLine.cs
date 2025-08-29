using UnityEngine;

public class DrawDebugLine : MonoBehaviour
{
    [Header("References")]
    public Transform SphereTransform;
    public Vector3 LineDistance = new(0f,0f, -1f);
    
    public void OnDrawGizmos()
    {
        Gizmos.DrawLine(SphereTransform.position, SphereTransform.forward + LineDistance);
    }
}

