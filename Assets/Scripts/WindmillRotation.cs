using UnityEngine;

public class WindmillRotation : MonoBehaviour
{
    [Header("References")]
    //public GameObject WindmillBlades;

    [Header("General")]
    public float RotationSpeed = 4.0f;

    [Header("Private")]
    private Vector3 RotationAxis = new Vector3(0, 0, 1);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(RotationAxis * RotationSpeed * Time.deltaTime);
    }
}
