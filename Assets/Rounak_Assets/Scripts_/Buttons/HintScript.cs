using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintScript : MonoBehaviour
{

    public GameObject HintPanel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void OpenHint()
    {
        if(HintPanel != null)
        {
            HintPanel.SetActive(true);
        }
        else { Debug.LogWarning("Hint Panel is not assigned!"); }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
