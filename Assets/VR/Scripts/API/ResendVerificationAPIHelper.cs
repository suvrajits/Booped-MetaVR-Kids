using System.Collections.Generic;
using UnityEngine;

public class ResendVerificationAPIHelper : MonoBehaviour
{
    public void ResendVerification(string email)
    {
        string apiUrl = "http://13.61.176.180/api/auth/resend-verification";

        Dictionary<string, string> formData = new()
        {
            { "email", email },
        };

        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError, OnTimeOut);
    }
    [SerializeField] ResendVerificationPageCtrl resendVerificationPageCtrl;
    private void OnSuccess(string response)
    {
        Debug.Log("Verification mail resent successfully: " + response);
        resendVerificationPageCtrl.OnVerificationSuccess(response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Login: " + error);
        resendVerificationPageCtrl.OnVerificationFailure(error);
    }
    public void OnTimeOut()
    {
        resendVerificationPageCtrl.OnTimeOutCallback();
    }
}
