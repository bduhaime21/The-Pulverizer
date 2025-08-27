using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    // Mouse values
    public float mouseSensitivity = 200f;

    // Player values
    public Transform playerBody;

    // Rotation values
    private float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xRotation -= 0f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Store new values for the axis inputs
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Update rotation value by mouse y
        xRotation -= mouseY;

        // Clamp the rotation value
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Move the transform
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate the player
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
