using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
public class InternetPopup : MonoBehaviour
{
    public static InternetPopup instance;
    [SerializeField] GameObject internetPopup;
    [SerializeField] Button retryButton;

    private Action retryAction;
    private void OnEnable()
    {
        if (!instance) instance = this;
        internetPopup.SetActive(false);
        retryButton.onClick.AddListener(OnRetryClick);
    }

    private void OnDisable()
    {
        if (instance) instance = null;
    }

    public void EnableInternetPopup(Action retryAction = null)
    {
        internetPopup.SetActive(true);
        this.retryAction = retryAction;
    }
    int retryAttempts = 0;
    public void OnRetryClick()
    {
        retryAttempts++;
        if (retryAttempts < 3)
        {
            if (retryAction != null)
            {
                internetPopup.SetActive(false);
                retryAction.Invoke();
            }
        }
        else
        {
            internetPopup.SetActive(false);
            SceneManager.LoadScene("VR_StartSplashScreen");
        }
    }
}
