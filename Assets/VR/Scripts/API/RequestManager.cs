using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RequestManager : MonoBehaviour
{
    // Singleton Instance
    private static RequestManager _instance;
    public static RequestManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Create a new GameObject to hold the instance if not found
                GameObject obj = new GameObject("RequestManager");
                _instance = obj.AddComponent<RequestManager>();
                DontDestroyOnLoad(obj);
            }
            return _instance;
        }
    }

    // Generic method to make a POST request
    public void PostRequest(string url, Dictionary<string, string> formData, Action<string> onSuccess, Action<string> onError)
    {
        StartCoroutine(PostCoroutine(url, formData, onSuccess, onError));
    }
    public void PostRequest(string url, WWWForm form, Action<string> onSuccess, Action<string> onError)
    {
        StartCoroutine(PostRequestCoroutine(url, form, onSuccess, onError));
    }

    // Generic method to make a GET request
    public void GetRequest(string url, Action<string> onSuccess, Action<string> onError)
    {
        StartCoroutine(GetCoroutine(url, onSuccess, onError));
    }

    // Coroutine for POST request
    private IEnumerator PostCoroutine(string url, Dictionary<string, string> formData, Action<string> onSuccess, Action<string> onError)
    {
        Debug.Log("---- API = " + url);
        WWWForm form = new();
        foreach (var field in formData)
        {
            form.AddField(field.Key, field.Value);
        }

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("---- Authenticate : " + request.downloadHandler.text);
                onSuccess?.Invoke(request.downloadHandler.text);
            }
            else
            {
                Debug.LogError("---- Authenticate Error : " + request.downloadHandler.text);
                onError?.Invoke(request.downloadHandler.text);
            }
        }
    }
    private IEnumerator PostRequestCoroutine(string url, WWWForm form, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();
            Debug.Log("result = " + www.result);
            Debug.Log("www = " + www);
            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("ProgressionUpdated : " + www.downloadHandler.text);
                onSuccess(www.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Error ProgressionUpdated : " + www.downloadHandler.text);
                onError(www.error);
            }
        }
    }

    // Coroutine for GET request
    private IEnumerator GetCoroutine(string url, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke(request.downloadHandler.text);
            }
            else
            {
                onError?.Invoke(request.error);
            }
        }
    }
}