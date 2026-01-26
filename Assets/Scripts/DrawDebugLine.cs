using UnityEngine;

public class DrawDebugLine : MonoBehaviour
{
    [Header("Static References")]
    public Transform lineStartTransform;
    public Vector3 LineDistance = new(0f,0f,0f);
    
    public void OnDrawGizmos()
    {
        Gizmos.DrawLine(lineStartTransform.position, lineStartTransform.forward + LineDistance);
    }
}

