using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoogleAuthHelper : MonoBehaviour
{
    public void Authenticate(string idToken)
    {
        string apiUrl = "http://13.61.176.180/api/login/google";

        Dictionary<string, string> formData = new()
        {
            { "id_token", idToken },
        };

        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError);
    }

    private void OnSuccess(string response)
    {
        Debug.Log("Authenticate successfully: " + response);
        ApiResponse apiresponse = JsonUtility.FromJson<ApiResponse>(response);
        MainMenuGameManager.Instance.UpdateAPIResponse(apiresponse);
        //MainMenuGameManager.Instance.LoadGameBasedOnServerResponse(apiresponse.player_progress);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Authenticate: " + error);
        MainMenuGameManager.Instance.EnableLoginPage();
    }
}
