using System.Collections.Generic;
using UnityEngine;

public class RedDoorGameAPIHelper : MonoBehaviour
{
    public void SubmitAnswer(string star_name, string question_number,string answer)
    {
        string apiUrl = "http://13.61.176.180/api/submit-answer";

        Dictionary<string, string> formData = new()
        {
            { "email", StaticVariables.userMail },
            { "password", StaticVariables.userPW },
            { "star_name", star_name },
            { "question_number", question_number},
            { "answer", answer },
        };

        RequestManager.Instance.PostRequest(apiUrl, formData, OnSuccess, OnError, OnTimeOut);
    }
    private void OnSuccess(string response)
    {
        Debug.Log("Verify successfull: " + response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Login: " + error);
    }
    public void OnTimeOut()
    {
    }
}
