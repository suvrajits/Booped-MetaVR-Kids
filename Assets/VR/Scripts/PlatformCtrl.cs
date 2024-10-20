using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformCtrl : MonoBehaviour
{
    [SerializeField] GameObject vrControls,mobileControls;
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
    }

    void EnableVRControls()
    {
        vrControls.SetActive(true);
        mobileControls.SetActive(false);
    }
}
