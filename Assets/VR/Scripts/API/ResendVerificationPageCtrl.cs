using TMPro;
using UnityEngine;

public class ResendVerificationPageCtrl : MonoBehaviour
{
    [SerializeField] ResendVerificationAPIHelper apiHelper;
    [SerializeField] TMP_InputField mailInput;
    [SerializeField] GameObject loginPage,verifcationPage;
    private void Start()
    {
        
    }
    public void OnSendVerificationClick()
    {
        if (string.IsNullOrEmpty(mailInput.text))
            return;
        MainMenuGameManager.Instance.SetAPIBufferObj(true);
        apiHelper.ResendVerification(mailInput.text);
    }

    public void OnVerificationSuccess(string response)
    {
        LoginModule.instance.EnableLoginPage();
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
        LoginModule.instance.EnableResendVerificationPage();
    }
}
