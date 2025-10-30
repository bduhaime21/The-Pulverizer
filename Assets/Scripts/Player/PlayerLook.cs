using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    // Mouse values
    public float yMouseSens = 20f;
    public float xMouseSens = 20f;

    // Player values
    public Transform playerBody;
    public Camera playerCam;

    // Rotation values
    private float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xRotation -= 0f;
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
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // Move the transform
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate the player
        transform.Rotate((mouseX * Time.deltaTime) * xMouseSens * Vector3.up);
    }
}
