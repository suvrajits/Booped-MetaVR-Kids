using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RegistrationPageCtrl : MonoBehaviour
{
    [SerializeField] RegistrationAPIHelper registrationAPIHelper;
    [SerializeField] TMP_InputField nameInput, mailInput, passwordInput, confirmPWInput;
    [SerializeField] Button registerBtn;
    [SerializeField] GameObject registrationPage, verificationPage;

    [SerializeField] VerificationPageCtrl verificationPageCtrl;
    [SerializeField] ResendVerificationPageCtrl resendverificationPageCtrl;

    public void OnEmailInputChanged()
    {
        passwordInput.interactable = true;
        confirmPWInput.interactable = true;
    }

    public void OnRegisterClick()
    {
        string password = passwordInput.text;
        string confirmPassword = confirmPWInput.text;

        if (password.Length < 8)
        {
            Debug.Log("---- Password must be at least 8 characters long.");
            MainMenuGameManager.Instance.EnableApiResponse("Password must contain 8 characters");
            return;
        }

        if (password == confirmPassword)
        {
            Debug.Log("---- Open Login Page");
            verificationPageCtrl.email = mailInput.text;
         


            MainMenuGameManager.Instance.SetAPIBufferObj(true);
            registrationAPIHelper.Register(nameInput.text, mailInput.text, password);
        }
        else
        {
            Debug.Log("---- Passwords do not match.");
            MainMenuGameManager.Instance.EnableApiResponse("Password Missmatched");
        }
    }
    public void RegistrationSuccessCallback()
    {
        verificationPage.SetActive(true);
        registrationPage.SetActive(false);
        PlayerPrefs.DeleteAll();
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
    }
    public void RegistrationFailureCallback(string error)
    {
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
        APIResponse errorResponse = JsonUtility.FromJson<APIResponse>(error);

        if (errorResponse.status == 0)
        {
            //if(errorResponse.message== "The email has already been taken.")
            {
                MainMenuGameManager.Instance.EnableApiResponse(errorResponse.message);
            }
        }
    }
    public void OnTimeOutCallback()
    {
        //Show the Reg Page
        LoginModule.instance.EnableRegistrationPage();
    }
}
