using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginPageCtrl : MonoBehaviour
{
    [SerializeField] LoginAPIHelper apiHelper;
    [SerializeField] TMP_InputField mailInput, passwordInput;
    [SerializeField] Button loginBtn;
    [SerializeField] GameObject verificationPage,logInPage;

    public void OnLoginClick()
    {
        if (string.IsNullOrEmpty(mailInput.text) || string.IsNullOrEmpty(passwordInput.text))
            return;
        MainMenuGameManager.Instance.SetAPIBufferObj(true);
        apiHelper.Login(mailInput.text,passwordInput.text);
    }
    public void OnLoginSuccess(string response)
    {
        // Store in the PlayerPref- mail and pw
        PlayerData apiresponse = JsonUtility.FromJson<PlayerData>(response);
        PlayerPrefs.DeleteAll();

        StaticVariables.userPW = passwordInput.text;
        StaticVariables.userMail = apiresponse.email;
        StaticVariables.userName = apiresponse.name;
        MainMenuGameManager.Instance.UpdateAPIResponse(apiresponse);
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
    }
    public void OnLoginFailure(string error)
    {
        APIResponse errorResponse = JsonUtility.FromJson<APIResponse>(error);
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
        if (errorResponse.status == 0)
        {
            MainMenuGameManager.Instance.EnableApiResponse(errorResponse.message);
            verificationPage.SetActive(true);
        }
    }
    public void OnTimeOutCallback()
    {
        LoginModule.instance.EnableLoginPage();
    }
    public void OnLogout()
    {
        StaticVariables.userMail = string.Empty;
        StaticVariables.userName = string.Empty;
        StaticVariables.userPW = string.Empty;
        logInPage.SetActive(true);
        mailInput.text = "";
        passwordInput.text = "";
    }

    
}
