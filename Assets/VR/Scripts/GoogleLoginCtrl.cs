using System.Collections;
using UnityEngine;
using System.Threading.Tasks;
using Firebase.Extensions;
using UnityEngine.UI;
using Google;
using UnityEngine.SceneManagement;

public class GoogleLoginCtrl : MonoBehaviour
{
    public string GooglewebAPI = "";

    private GoogleSignInConfiguration configuration;

    Firebase.DependencyStatus dependencyStatus = Firebase.DependencyStatus.UnavailableOther;
    Firebase.Auth.FirebaseAuth auth;
    Firebase.Auth.FirebaseUser user;

    public Text userNameTex, userEmailText;
    public Image userProfilePic;
    public string imageURL;

    public GameObject loginScreen, profileScreen;

    private void Awake()
    {
        configuration = new GoogleSignInConfiguration
        {
            WebClientId = GooglewebAPI,
            RequestIdToken = true
        };
    }

    private void Start()
    {
        InitFirebase();
    }
    public void LoadGame()
    {
        SceneManager.LoadSceneAsync("VR_StartSplashScreen");
    }
    void InitFirebase()
    {
        auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        Debug.Log("Firebase initialized successfully.");
    }

    public void GoogleSigninClick()
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        GoogleSignIn.Configuration.RequestEmail = true;
        GoogleSignIn.DefaultInstance.SignIn().ContinueWith(OnGoogleAuthFinished);
    }

    [System.Obsolete]
    void OnGoogleAuthFinished(Task<GoogleSignInUser> task)
    {
        if (task.IsFaulted)
        {
            Debug.LogError("---- IsFaulted ");
        }
        else if (task.IsCanceled)
        {
            Debug.LogError("---- IsCanceled");
        }
        else
        {
            Firebase.Auth.Credential credential = Firebase.Auth.GoogleAuthProvider.GetCredential(task.Result.IdToken,null);

            auth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("SignInAndRetrieveDataWithCredentialAsync was canceled.");
                    return;
                }
                if (task.IsFaulted)
                {
                    Debug.LogError("SignInAndRetrieveDataWithCredentialAsync encountered an error: " + task.Exception);
                    return;
                }

                user = auth.CurrentUser;
                userNameTex.text = user.DisplayName;
                userEmailText.text = user.Email;

                loginScreen.SetActive(false);
                profileScreen.SetActive(true);

                StartCoroutine(LoadImage(CheckImageURL(user.PhotoUrl.ToString())));
            });
        }
    }

    private string CheckImageURL(string url)
    {
        Debug.LogError("---- CheckImageURL = " + url);

        if (!string.IsNullOrEmpty(url))
        {
            if (string.IsNullOrEmpty(url))
            {
                return url;
            }
            return imageURL;
        }
        return "";
    }

    [System.Obsolete]
    IEnumerator LoadImage(string imgURL)
    {
        WWW www = new WWW(imgURL);
        yield return www;
        Debug.LogError("---- LoadImageURL = " + imgURL);
        userProfilePic.sprite = Sprite.Create(www.texture,new Rect(0,0,www.texture.width,www.texture.height), new Vector2(0,0));
    }

}
