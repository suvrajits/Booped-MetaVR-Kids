using System.Collections.Generic;
using UnityEngine;

public class VerificationAPIHelper : MonoBehaviour
{
    public void Verify(string email, string code)
    {
        string apiUrl = "http://13.61.176.180/api/verify-code";

        Dictionary<string, string> formData = new()
        {
            { "email", email },
            { "code", code },
        };

        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError, OnTimeOut);
    }
    [SerializeField] VerificationPageCtrl verificationPageCtrl;
    private void OnSuccess(string response)
    {
        Debug.Log("Verify successfull: " + response);
        verificationPageCtrl.OnVerificationSuccess(response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Login: " + error);
        verificationPageCtrl.OnVerificationFailure(error);
    }
    public void OnTimeOut()
    {
        verificationPageCtrl.OnTimeOutCallback();
    }
}
