using UnityEngine;

public class PlayerProgressionHelper : MonoBehaviour
{
    public static PlayerProgressionHelper instance;
    private void OnEnable()
    {
        if (!instance) instance = this;
        DontDestroyOnLoad(this);
    }

    private void OnDisable()
    {
        if (instance) instance = null;
    }

    public void UpdateProgression(int doorID, int gameID)
    {
        string apiUrl = "http://13.61.176.180/api/update-progress";
        
        WWWForm form = new();
        form.AddField("email", StaticVariables.userMail);
        form.AddField("password", StaticVariables.userPW);
        form.AddField("door_id", doorID);
        form.AddField("game_id", gameID);

        RequestManager.Instance.PostRequest(apiUrl, form, OnSuccess, OnError, OnTimeOut);
    }

    private void OnSuccess(string response)
    {
        Debug.Log("UpdateProgression successfully: " + response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Authenticate: " + error);
    }
    public void OnTimeOut()
    {
        Debug.Log("TimeOut for Ressponse");
    }
}
