using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class HouseRiddleGameOver : MonoBehaviour
{
    [Header("Buttons to Assign in Inspector")]
    public Button[] buttons;

    [Header("Panel to Show")]
    public GameObject panel;

    private void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }

        foreach (Button button in buttons)
        {
            if (button != null)
            {
                button.onClick.AddListener(ShowPanel);
            }
        }
    }

    private void ShowPanel()
    {
        if (panel != null)
        {
            panel.SetActive(true);
        }
    }
}
