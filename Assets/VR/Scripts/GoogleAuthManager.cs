using UnityEngine;
using UnityEngine.UI;
using Assets.SimpleSignIn.Google.Scripts;
using System.Collections;
using UnityEngine.Networking;
using System.IO;
using TMPro;

public class GoogleAuthManager : MonoBehaviour
{
    public GoogleAuth GoogleAuth;
    public Text Log;
    [SerializeField] Image profilePicture;
    [SerializeField] TextMeshProUGUI userName;
    [SerializeField] Button btnSignIn, btnSignOut;
    private string localFilePath;
    private string storedUserIdPath;
    bool isFirstTime;

    public void Start()
    {
        //Application.logMessageReceived += (condition, _, _) => Log.text += condition + '\n';

        GoogleAuth = new GoogleAuth();
        GoogleAuth.TryResume(OnSignIn, OnGetTokenResponse);

        localFilePath = Path.Combine(Application.persistentDataPath, "profile_picture.png");
        storedUserIdPath = Path.Combine(Application.persistentDataPath, "user_id.txt");

        if (IsLogin())
        {
            isFirstTime = false;
            btnSignOut.interactable = true;
            OnSignIn(success: true, error: null, GoogleAuth.SavedAuth.UserInfo);
        }
        else
        {
            isFirstTime = true;
            btnSignOut.interactable = false;
        }
    }

    public void SignIn()
    {
        if (GoogleAuth.SavedAuth == null || GoogleAuth.SavedAuth.UserInfo == null)
        {
            GoogleAuth.SignIn(OnSignIn, caching: true);
        }
        else
        {
            Debug.Log("---- Already Sign In");
            OnSignIn(success: true, error: null, GoogleAuth.SavedAuth.UserInfo);
        }
    }

    public void SignOut()
    {
        GoogleAuth.SignOut(revokeAccessToken: true);
        //Output.text = "Not signed in";
        //userName.text = "New Text";
        //profilePicture.sprite = null;
        btnSignIn.interactable = true;
        btnSignOut.interactable = false;
        //StaticVariables.IsLoggedIn = 0;
    }

    bool IsLogin()
    {
        if (GoogleAuth.SavedAuth != null)
            return true;
        return false;
    }

    public void GetAccessToken()
    {
        GoogleAuth.GetTokenResponse(OnGetTokenResponse);
    }
    [SerializeField] GoogleAuthHelper googleAuthHelper;
    private void OnSignIn(bool success, string error, UserInfo userInfo)
    {
        //Output.text = success ? $"Hello, {userInfo.name}!" : error;

        if (success)
        {
            string currentUserId = userInfo.sub; // Use a unique identifier for the user
            //userName.text = userInfo.name;
            btnSignIn.interactable = false;
            btnSignOut.interactable = true;
            //if (isFirstTime)
            //{
            //    StaticVariables.IsLoggedIn = 1;
            //}

            //loginRequest.SendGoogleLoginRequest(GoogleAuth.SavedAuth.TokenResponse.IdToken);
            //RequestManager.Instance.PostRequest(GameConst.GAMEAUTHURL,);
            Debug.Log("---- IDTOKEN = " + GoogleAuth.SavedAuth.TokenResponse.IdToken);
            googleAuthHelper.Authenticate(GoogleAuth.SavedAuth.TokenResponse.IdToken);
            //if (IsNewUser(currentUserId)) //Enable when we need Image
            //{
            //    StartCoroutine(DownloadImage(userInfo.picture, currentUserId));
            //}
            //else
            //{
            //    LoadImageFromLocal();
            //}
        }
    }

    private void OnGetTokenResponse(bool success, string error, TokenResponse tokenResponse)
    {
        //Output.text = success ? $"Access token: {tokenResponse.AccessToken}" : error;
        if (success)
        {
            Debug.Log("---- Already Login");
        }
        if (!success) return;

        var jwt = new JWT(tokenResponse.IdToken);

        Debug.Log($"JSON Web Token (JWT) Payload: {jwt.Payload}");

        jwt.ValidateSignature(GoogleAuth.ClientId, OnValidateSignature);
    }

    private void OnValidateSignature(bool success, string error)
    {
        //Output.text += Environment.NewLine;
        //Output.text += success ? "JWT signature validated" : error;
    }

    public void Navigate(string url)
    {
        Application.OpenURL(url);
    }

    private IEnumerator DownloadImage(string url, string userId)
    {
        using (UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error downloading image: " + webRequest.error);
            }
            else
            {
                Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                profilePicture.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero); ;

                // Save the image locally
                SaveImageLocally(texture);

                // Save the user ID locally
                File.WriteAllText(storedUserIdPath, userId);
            }
        }
    }

    private bool IsNewUser(string userId)
    {
        if (!File.Exists(storedUserIdPath)) return true;

        string storedUserId = File.ReadAllText(storedUserIdPath);
        return storedUserId != userId;
    }

    private void LoadImageFromLocal()
    {
        if (File.Exists(localFilePath))
        {
            byte[] imageBytes = File.ReadAllBytes(localFilePath);
            Texture2D texture = new Texture2D(2, 2); // Create a small dummy texture to load into
            if (texture.LoadImage(imageBytes))
            {
                profilePicture.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            }
            else
            {
                Debug.LogError("Failed to load image from local storage.");
            }
        }
        else
        {
            Debug.LogError("No local image found.");
        }
    }

    private void SaveImageLocally(Texture2D texture)
    {
        byte[] imageBytes = texture.EncodeToPNG();
        File.WriteAllBytes(localFilePath, imageBytes);
        Debug.Log("Image saved to: " + localFilePath);
    }
}
