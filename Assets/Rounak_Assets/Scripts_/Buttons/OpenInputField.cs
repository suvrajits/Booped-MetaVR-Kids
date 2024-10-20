using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenInputField : MonoBehaviour
{
    public GameObject objectToEnable;

    public void OnButtonClick()
    {
        if (objectToEnable != null)
        {
            objectToEnable.SetActive(true);
        }
        else
        {
            Debug.LogWarning("No object assigned to be enabled!");
        }
    }
}

