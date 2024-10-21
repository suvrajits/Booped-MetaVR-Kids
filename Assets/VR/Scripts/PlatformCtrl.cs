using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlatformCtrl : MonoBehaviour
{
    [SerializeField] GameObject vrControls,mobileControls;
    [SerializeField] Canvas canvas;
    [SerializeField] Camera mobileCam;
    void Start()
    {
#if UNITY_IOS
        EnableMobileControls();
#else
        EnableVRControls();
#endif
    }

    void EnableMobileControls()
    {
        vrControls.SetActive(false);
        mobileControls.SetActive(true);
        if(canvas)
        {
            canvas.worldCamera = mobileCam;
        }
    }

    void EnableVRControls()
    {
        vrControls.SetActive(true);
        mobileControls.SetActive(false);
    }
}
