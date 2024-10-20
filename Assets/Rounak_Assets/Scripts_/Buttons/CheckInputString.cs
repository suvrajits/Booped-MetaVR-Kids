using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CheckInputString : MonoBehaviour
{
    public TMP_InputField inputField; 
    public Button checkButton; 
    public TMP_Text resultText; 
    public string targetString; 
    public GameObject panel; 

    void Start()
    {
        
        if (inputField != null && checkButton != null && resultText != null && panel != null)
        {
            
            checkButton.onClick.AddListener(CheckString);
           
            panel.SetActive(false);
        }
        else
        {
            Debug.LogError("Input Field, Button, Result Text, or Panel is not assigned!");
        }
    }

    void CheckString()
    {
       
        if (string.Equals(inputField.text, targetString, System.StringComparison.OrdinalIgnoreCase))
        {
            resultText.text = "Correct";
            checkButton.interactable = false; 
            panel.SetActive(true); 
        }
        else
        {
            resultText.text = "Incorrect";
        }
    }
}
