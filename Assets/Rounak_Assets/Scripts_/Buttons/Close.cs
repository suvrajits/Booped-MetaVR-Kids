using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CloseCanvasOnClick : MonoBehaviour
{
    public Canvas canvasToClose; 

    private void Start()
    {
        Button button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(CloseCanvas);
        }
        else
        {
            Debug.LogWarning("No Button component found on GameObject.");
        }
    }

    private void CloseCanvas()
    {
        if (canvasToClose != null)
        {
            canvasToClose.gameObject.SetActive(false); 
        }
        else
        {
            Debug.LogWarning("No canvas assigned.");
        }
    }
}
