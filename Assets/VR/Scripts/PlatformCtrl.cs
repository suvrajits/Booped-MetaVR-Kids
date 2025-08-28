using UnityEngine;

public class PlatformCtrl : MonoBehaviour
{
    [SerializeField] GameObject vrControls,mobileControls;
    [SerializeField] Canvas canvas,canvas1;
    [SerializeField] Camera mobileCam;
    void Start()
    {
#if UNITY_IOS || UNITY_ANDROID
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
        if(canvas1)
            canvas1.worldCamera = mobileCam;

    }

    void EnableVRControls()
    {
        vrControls.SetActive(true);
        mobileControls.SetActive(false);
    }
}
