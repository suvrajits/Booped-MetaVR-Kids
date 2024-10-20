using UnityEngine;
using TMPro;

public class SettingsButton : MonoBehaviour
{
    public GameObject exitButton;
    public GameObject hintButton;
    public TMP_Text hintInstructionText; // Use TMP_Text instead of Text
    public string hintInstructionMessage;
    public GameObject exitConfirmationPanel;

    void Start()
    {
        hintInstructionText.text = "";
        exitConfirmationPanel.SetActive(false);
    }

    public void ToggleSettings()
    {
        exitButton.SetActive(!exitButton.activeSelf);
    }

    public void ToggleHintInstruction()
    {
        if (hintInstructionText.text == hintInstructionMessage)
        {
            hintInstructionText.text = "";
        }
        else
        {
            hintInstructionText.text = hintInstructionMessage;
        }
    }

    public void ConfirmExit()
    {
        exitConfirmationPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting game...");
        Application.Quit();
    }

    public void CancelExit()
    {
        exitConfirmationPanel.SetActive(false);
    }
}
