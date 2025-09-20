using System;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class AnimCameraController : MonoBehaviour
{
    [Header("References")]
    public Camera AnimationCamera;

    [Header("Camera Views")]
    [SerializeField] private Transform[] Views;

    [Tooltip("Private")]
    private int ViewIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (AnimationCamera == null)
        {
            Debug.LogError("Camera is missing!");
            return;
        }

        if (Views == null || Views.Length == 0 || Views[0] == null)
        {
            Debug.LogError("Views array is empty or not set!");
            return;
        }

        AnimationCamera.transform.position = Views[0].position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            // Move to the next view
            ViewIndex++;

            if (ViewIndex >= Views.Length)
            {
                ViewIndex = 0; // loop back to first view
            }

            AnimationCamera.transform.position = Views[ViewIndex].position;
            AnimationCamera.transform.rotation = Views[ViewIndex].rotation;
        }
    }
}
