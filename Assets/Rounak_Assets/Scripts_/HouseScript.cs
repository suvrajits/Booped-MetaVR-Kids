using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HouseScript : MonoBehaviour
{
    public TextMeshProUGUI TextUI;  
    public GameObject SolutionPanel;
    public GameObject MailBox;

    [TextArea]
    public string message;  
    
    public void DisplayMessage()
    {
        if (SolutionPanel != null && MailBox != null)
        {

            SolutionPanel.SetActive(true);
            MailBox.SetActive(true);

        }
        else
        {
            Debug.LogError("missing");
        }

        if (TextUI != null)
        {

            TextUI.text = message;

        }
        else
        {
            Debug.LogError("no ui assigned");
        }

      
    }
}
