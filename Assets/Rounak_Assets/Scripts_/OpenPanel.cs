using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPanel : MonoBehaviour
{
    public GameObject PanelOpen;


    public void ReqOpenPanel()
    {
        PanelOpen.SetActive(true);
    }
}
