using Unity.VisualScripting;
using UnityEngine;

public class DrawDebugSphere : MonoBehaviour
{
    [Header("References")]
    public Transform SphereTransform;
    [Range(0.1f, 1f)] public float SphereRadius = 0.1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(SphereTransform.position, SphereRadius);
    }
}
