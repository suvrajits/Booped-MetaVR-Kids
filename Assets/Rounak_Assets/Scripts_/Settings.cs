using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public Canvas canvasToOpen;
    public Timer timerScript; 

    void Start()
    {
        canvasToOpen.gameObject.SetActive(false);
    }

    public void OpenCanvas()
    {
        canvasToOpen.gameObject.SetActive(true);
        timerScript.PauseTimer(); 
    }

    public void CloseCanvas()
    {
        canvasToOpen.gameObject.SetActive(false);
        timerScript.ResumeTimer(); 
    }
}

