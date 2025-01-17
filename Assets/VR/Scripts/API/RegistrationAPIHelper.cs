using System.Collections.Generic;
using UnityEngine;

public class RegistrationAPIHelper : MonoBehaviour
{
    [SerializeField] RegistrationPageCtrl registrationPageCtrl;
    public void Register(string name, string email, string password)
    {
        string apiUrl = "http://13.61.176.180/api/register";
        //string apiUrl = "http://13.61.176.180/api/update-progress";

        Dictionary<string, string> formData = new()
        {
            { "name", name },
            { "email", email },
            { "password", password },
        };

        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError, OnTimeOut);
    }

    private void OnSuccess(string response)
    {
        Debug.Log("Registration successfully: " + response);
        registrationPageCtrl.RegistrationSuccessCallback();
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Registration: " + error);
        registrationPageCtrl.RegistrationFailureCallback(error);
    }

    private void OnTimeOut()
    {
        registrationPageCtrl.OnTimeOutCallback();
    }
}
