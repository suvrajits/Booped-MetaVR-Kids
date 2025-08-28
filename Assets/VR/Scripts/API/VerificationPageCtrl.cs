using TMPro;
using UnityEngine;

public class VerificationPageCtrl : MonoBehaviour
{
    [SerializeField] VerificationAPIHelper apiHelper;
    [SerializeField] TMP_InputField verificationCodeInput;
    public string email;
    [SerializeField] GameObject loginPage,verifcationPage;
    private void Start()
    {
        
    }
    public void OnVerifyClick()
    {
        if (string.IsNullOrEmpty(verificationCodeInput.text))
            return;
        MainMenuGameManager.Instance.SetAPIBufferObj(true);
        apiHelper.Verify(email,verificationCodeInput.text);
    }

    public void OnVerificationSuccess(string response)
    {
        loginPage.SetActive(true);
        verifcationPage.SetActive(false);
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
    }

    public void OnVerificationFailure(string response)
    {
        MainMenuGameManager.Instance.SetAPIBufferObj(false);
        ErrorResponse errorResponse = JsonUtility.FromJson<ErrorResponse>(response);
        MainMenuGameManager.Instance.EnableApiResponse(errorResponse.error);
    }
    public void OnTimeOutCallback()
    {
        LoginModule.instance.EnableVerificationPage();
    }
}
