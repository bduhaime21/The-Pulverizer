using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("Static References")]
    [SerializeField]
    private TextMeshProUGUI promptText;

    // Update is called once per frame
    public void UpdateText(string promptMessage)
    {
        promptText.text = promptMessage;
    }
}
