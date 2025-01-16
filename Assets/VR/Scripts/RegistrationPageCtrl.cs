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
    public void OnEmailInputChanged()
    {
        string email = mailInput.text;
        if (IsValidEmail(email))
        {
            Debug.Log("---- Valid Email. Please enter your password.");
            passwordInput.interactable = true;
            confirmPWInput.interactable = true;
        }
        else
        {
            //Debug.Log("---- Invalid Email. Please enter a valid email with @gmail.com or @yahoo.com.");
            passwordInput.interactable = false;
            confirmPWInput.interactable = false;
        }
    }
    private bool IsValidEmail(string email)
    {
        // Check if the email contains @gmail.com or @yahoo.com
        return email.EndsWith("@gmail.com") || email.EndsWith("@yahoo.com") ||
            email.EndsWith("@hotmail.com");
    }
    public void OnRegisterClick()
    {
        string password = passwordInput.text;
        string confirmPassword = confirmPWInput.text;

        if (password.Length < 8)
        {
            Debug.Log("---- Password must be at least 8 characters long.");
            MainMenuGameManager.Instance. EnableApiResponse("Password must contain 8 characters");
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
}
