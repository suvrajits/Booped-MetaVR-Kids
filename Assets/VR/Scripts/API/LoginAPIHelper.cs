using System.Collections.Generic;
using UnityEngine;

public class LoginAPIHelper : MonoBehaviour
{
    [SerializeField] LoginPageCtrl loginPageCtrl;
    public void Login(string email, string password)
    {
        string apiUrl = "http://13.61.176.180/api/login";

        Dictionary<string, string> formData = new()
        {
            { "email", email },
            { "password", password },
        };
        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError, OnTimeOut);
    }

    private void OnSuccess(string response)
    {
        Debug.Log("Login successfully: " + response);
        loginPageCtrl.OnLoginSuccess(response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Login: " + error);
        loginPageCtrl.OnLoginFailure(error);
    }
    public void OnTimeOut()
    {
        if(string.IsNullOrEmpty(StaticVariables.userMail))// New Login
        {
            loginPageCtrl.OnTimeOutCallback();
        }
        else
        {
            MainMenuGameManager.Instance.CallAPItogetProgress();
        }
    }
}
