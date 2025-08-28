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

    // Timeout duration in seconds
    private const float TimeoutDuration = 3f;

    // Generic method to make a POST request
    public void PostRequest(string url, Dictionary<string, string> formData, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        if (InternetChecker.IsInternetAvailable())
            StartCoroutine(PostCoroutine(url, formData, onSuccess, onError, onTimeout));
        else
        {
            Debug.Log("---- Show No Internet Popup");
            InternetPopup.instance.EnableInternetPopup(() =>
            PostRequest(url, formData, onSuccess, onError, onTimeout)
            );
        }
    }

    public void PostRequest(string url, WWWForm form, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        if (InternetChecker.IsInternetAvailable())
            StartCoroutine(PostRequestCoroutine(url, form, onSuccess, onError, onTimeout));
        else
        {
            Debug.Log("---- Show No Internet Popup");
            InternetPopup.instance.EnableInternetPopup(() =>
            PostRequest(url, form, onSuccess, onError, onTimeout)
            );
        }
    }

    // Generic method to make a GET request
    public void GetRequest(string url, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        StartCoroutine(GetCoroutine(url, onSuccess, onError, onTimeout));
    }

    // Coroutine for POST request with Dictionary
    private IEnumerator PostCoroutine(string url, Dictionary<string, string> formData, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        Debug.Log("----POST: API: " + url);
        WWWForm form = new();
        foreach (var field in formData)
        {
            form.AddField(field.Key, field.Value);
            Debug.Log($"----POST: Key: {field.Key}, Value: {field.Value}");
        }

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            bool isTimeout = false;

            // Start the timeout coroutine
            Coroutine timeoutCoroutine = StartCoroutine(TimeoutCoroutine(() => isTimeout = true, onTimeout));

            yield return request.SendWebRequest();

            // Stop the timeout coroutine if the request completes
            StopCoroutine(timeoutCoroutine);

            if (!isTimeout)
            {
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
    }

    private IEnumerator PostRequestCoroutine(string url, WWWForm form, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            bool isTimeout = false;

            // Start the timeout coroutine
            Coroutine timeoutCoroutine = StartCoroutine(TimeoutCoroutine(() => isTimeout = true, onTimeout));

            yield return www.SendWebRequest();

            // Stop the timeout coroutine if the request completes
            StopCoroutine(timeoutCoroutine);

            if (!isTimeout)
            {
                if (www.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("ProgressionUpdated : " + www.downloadHandler.text);
                    onSuccess?.Invoke(www.downloadHandler.text);
                }
                else
                {
                    Debug.LogError("Error ProgressionUpdated : " + www.downloadHandler.text);
                    onError?.Invoke(www.downloadHandler.text);
                }
            }
        }
    }

    // Coroutine for GET request
    private IEnumerator GetCoroutine(string url, Action<string> onSuccess, Action<string> onError, Action onTimeout)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            bool isTimeout = false;

            // Start the timeout coroutine
            Coroutine timeoutCoroutine = StartCoroutine(TimeoutCoroutine(() => isTimeout = true, onTimeout));

            yield return request.SendWebRequest();

            // Stop the timeout coroutine if the request completes
            StopCoroutine(timeoutCoroutine);

            if (!isTimeout)
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    onSuccess?.Invoke(request.downloadHandler.text);
                }
                else
                {
                    onError?.Invoke(request.downloadHandler.text);
                }
            }
        }
    }

    // Timeout Coroutine
    private IEnumerator TimeoutCoroutine(Action onTimeoutTriggered, Action onTimeout)
    {
        yield return new WaitForSeconds(TimeoutDuration);
        onTimeoutTriggered?.Invoke();
        onTimeout?.Invoke();
    }
}
