using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class SettingsMenuEvents : MonoBehaviour
{
    private UIDocument settingsMenuDocument;    // Settings menu UI document
    private UIDocument mainMenuDocument;        // Main menu UI document
    
    private InputSystem_Actions inputActions;   // Reference to the InputSystem_Actions script

    [Header("References")]
    public GameObject mainMenuUI;       // Settings menu UI game object

    private void Awake()
    {
        settingsMenuDocument = GetComponent<UIDocument>();      // Get the UIDocument component from itself
        inputActions = new InputSystem_Actions();   // Initialize the InputSystem_Actions script

        // Check to make sure the main menu UI is valid
        if (mainMenuUI == null)
        {
            Debug.LogError("Main menu UI is not assigned in the inspector.");
            return;
        }

        // Get the main menu UI document from the MainMenuEvents script
        mainMenuDocument = mainMenuUI.GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        inputActions.Enable();      // Enable the input actions  
        inputActions.UI.Return.performed += OnEscape;       // Subscribe to the Return (ESC) input action event
    }

    private void OnDisable()
    {
        inputActions.Disable();     // Disable the input actions
        inputActions.UI.Return.performed -= OnEscape;       // Unsubscribe from the Return (ESC) input action event
    }

    private void OnEscape(InputAction.CallbackContext ctx)
    {
        // First, check if the settings menu is active
        if (settingsMenuDocument.rootVisualElement.style.display == DisplayStyle.Flex)
        {
            // Show the main menu UI
            if (mainMenuDocument != null)
            {
                mainMenuDocument.rootVisualElement.style.display = DisplayStyle.Flex;
            }
            else
                Debug.LogError("Main menu document is not assigned.");

            // Hide the settings menu UI
            settingsMenuDocument.rootVisualElement.style.display = DisplayStyle.None;
        }
    }
}
