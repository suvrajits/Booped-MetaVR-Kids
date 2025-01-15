using UnityEngine;
using Assets.SimpleSignIn.Google.Scripts;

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
        GoogleAuth googleAuth = new();

        string idToken = googleAuth.SavedAuth.TokenResponse.IdToken;
        string apiUrl = "http://13.61.176.180/api/update-progress";
        
        WWWForm form = new();
        form.AddField("id_token", idToken);
        form.AddField("door_id", doorID);
        form.AddField("game_id", gameID);
        RequestManager.Instance.PostRequest(apiUrl, form, OnSuccess, OnError);
    }

    private void OnSuccess(string response)
    {
        Debug.Log("Authenticate successfully: " + response);
    }

    private void OnError(string error)
    {
        Debug.LogError("Error Authenticate: " + error);
    }
}
