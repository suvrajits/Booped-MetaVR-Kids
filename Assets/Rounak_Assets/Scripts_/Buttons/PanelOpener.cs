using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelOpener : MonoBehaviour
{
    public GameObject panelToOpen;

    private void Start()
    {
       /* if (panelToOpen != null)
        {
            panelToOpen.SetActive(false);
        }*/
    }

    public void OpenPanel()
    {
        if (panelToOpen != null)
        {
            panelToOpen.SetActive(true);
        }
        else
        {
            Debug.LogError("Panel to open is not assigned!");
        }
    }
    public void ClosePanel()
    {
        if (panelToOpen != null)
        {
            panelToOpen.SetActive(false);
        }
        else
        {
            Debug.LogError("Panel to close is not assigned!");
        }
    }
}
