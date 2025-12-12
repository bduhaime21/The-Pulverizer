using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    // Player references
    [Header("References")]
    public Transform playerBody;
    public Camera playerCam;

    // Mouse values
    [Header("Mouse Sensitivity")]
    public float yMouseSens = 20f;
    public float xMouseSens = 20f;

    [Header("Camera Look Range")]
    public float xCameraUp = 50f;
    public float xCameraDown = -50f;

    // Rotation values
    private float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ProcessLook(Vector2 input)
    {
        // Store new values for the axis inputs
        float mouseX = input.x;
        float mouseY = input.y;

        // Update rotation value by mouse y
        xRotation -= (mouseY * Time.deltaTime) * yMouseSens;
        // Clamp the rotation value
        xRotation = Mathf.Clamp(xRotation, xCameraDown, xCameraUp);

        // Move the transform
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);

        // Rotate the player
        transform.Rotate((mouseX * Time.deltaTime) * xMouseSens * Vector3.up);
    }
}
