using UnityEngine.Networking;

public static class InternetChecker
{
    private const int MaxAttempts = 1;  // Number of attempts
    private const int RetryInterval = 1000;  // Interval between attempts in milliseconds
    private const int RequestTimeout = 5;  // Timeout for each request in seconds

    /// <summary>
    /// Synchronously checks internet availability by attempting to reach a known endpoint three times.
    /// </summary>
    /// <returns>True if the internet is available, otherwise false.</returns>
    public static bool IsInternetAvailable()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get("http://www.google.com"))
            {
                webRequest.timeout = RequestTimeout;

                // Send the web request and wait for the response
                webRequest.SendWebRequest();

                // Wait for the web request to finish
                while (!webRequest.isDone)
                {
                    // Optionally yield or perform other tasks here, but we're blocking the thread here
                }

                // Check if the request is successful using the updated API
                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    return true;  // Internet is available, exit early
                }
            }

            // Wait for retry interval (synchronously)
            System.Threading.Thread.Sleep(RetryInterval);
        }

        return false;  // Internet is not available after all attempts
    }
}
