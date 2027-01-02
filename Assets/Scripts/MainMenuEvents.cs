using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument mainMenuDocument;        // Main menu UI document
    private UIDocument settingsMenuDocument;    // Settings menu UI document

    private GroupBox secondaryQuitPromptBox;    // Secondary quit prompt box

    [Header("References")]
    public GameObject settingsMenuUI;           // Settings menu UI game object

    private Button localButton;     // Button for starting a local game
    private Button settingsButton;  // Button for showing the settings menu
    private Button quitButton;      // Button for quitting the game
    private Button yesQuitButton;   // Button for confirming quitting the game
    private Button noQuitButton;    // Button for canceling quitting the game

    private void Awake()
    {
        mainMenuDocument = GetComponent<UIDocument>();      // Get the UIDocument component from itself

        // Check to make sure the settings menu is valid
        if (settingsMenuUI == null)
        {
            Debug.LogError("Settings menu UI is not assigned in the inspector.");
            return;
        }

        settingsMenuDocument = settingsMenuUI.GetComponent<UIDocument>();   // Get the UIDocument component from the settings menu UI game object

        /* --------------------------
           EVENT HANDLERS FOR BUTTONS
           -------------------------- */

        // Create event handler for the local button
        localButton = mainMenuDocument.rootVisualElement.Q("button-local") as Button;
        localButton.RegisterCallback<ClickEvent>(OnLocalClick);

        // Create event handler for the settings button
        settingsButton = mainMenuDocument.rootVisualElement.Q("button-settings") as Button;
        settingsButton.RegisterCallback<ClickEvent>(OnSettingsClick);

        // Create event handler for the quit button
        quitButton = mainMenuDocument.rootVisualElement.Q("button-quit") as Button;
        quitButton.RegisterCallback<ClickEvent>(OnQuitClick);

        // Create event handler for the "Yes" button in the secondary quit prompt box
        yesQuitButton = mainMenuDocument.rootVisualElement.Q("button-yes-quit") as Button;
        yesQuitButton.RegisterCallback<ClickEvent>(OnYesQuitClick);

        // Create event handler for the "No" button in the secondary quit prompt box
        noQuitButton = mainMenuDocument.rootVisualElement.Q("button-no-quit") as Button;
        noQuitButton.RegisterCallback<ClickEvent>(OnNoQuitClick);
    }

    // Disable the event handlers when the object is disabled to prevent memory leaks
    private void OnDisable()
    {
        localButton.UnregisterCallback<ClickEvent>(OnLocalClick);
        settingsButton.UnregisterCallback<ClickEvent>(OnSettingsClick);
        quitButton.UnregisterCallback<ClickEvent>(OnQuitClick);
        yesQuitButton.UnregisterCallback<ClickEvent>(OnYesQuitClick);
        noQuitButton.UnregisterCallback<ClickEvent>(OnNoQuitClick);
    }

    // Enable the event handlers when the object is enabled
    private void OnEnable()
    {
        var root = mainMenuDocument.rootVisualElement;      // Get the root visual element of the main menu UI document
        secondaryQuitPromptBox = root.Q<GroupBox>("box-quit-prompt");       // Get the secondary quit prompt box from the main menu UI document

    }

    // Event handler for the local game button click event
    private void OnLocalClick(ClickEvent evt)
    {
        Debug.Log("Local button clicked");
    }

    // Event handler for the settings button click event
    private void OnSettingsClick(ClickEvent evt)
    {
        // Show the settings menu UI
        if (settingsMenuDocument != null)
        {
            settingsMenuDocument.rootVisualElement.style.display = DisplayStyle.Flex;       // Show the settings menu UI
        }
        else
            Debug.LogError("Settings menu document is not assigned.");

        mainMenuDocument.rootVisualElement.style.display = DisplayStyle.None;       // Hide the main menu UI

    }

    // Event handler for the quit button click event
    private void OnQuitClick(ClickEvent evt)
    {
        quitButton.style.display = DisplayStyle.None;        // Hide the quit button
        secondaryQuitPromptBox.style.display = DisplayStyle.Flex;        // Show the secondary quit prompt box
    }

    // Event handler for the "Yes" button click event in the secondary quit prompt box
    private void OnYesQuitClick(ClickEvent evt)
    {
        Application.Quit();     // Quit the application
    }

    // Event handler for the "No" button click event in the secondary quit prompt box
    private void OnNoQuitClick(ClickEvent evt)
    {
        secondaryQuitPromptBox.style.display = DisplayStyle.None;        // Hide the secondary quit prompt box
        quitButton.style.display = DisplayStyle.Flex;        // Show the quit button
    }
}
