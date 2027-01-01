using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument document;

    private Button button;

    private void Awake()
    {
        document = GetComponent<UIDocument>();

        button = document.rootVisualElement.Q("button-local") as Button;
        button.RegisterCallback<ClickEvent>(OnLocalClick);
    }

    private void OnDisable()
    {
        button.UnregisterCallback<ClickEvent>(OnLocalClick);
    }

    private void OnLocalClick(ClickEvent evt)
    {
        Debug.Log("Local game button clicked");
    }
}
