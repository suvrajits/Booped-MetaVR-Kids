using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginModule : MonoBehaviour
{
    public static LoginModule instance;
    [SerializeField] GameObject registrationPage, verificationPage, loginPage, resendVerificatinoPage;

    private void OnEnable()
    {
        if (instance == null)
            instance = this;
    }
    private void OnDisable()
    {
        if (instance)
            instance = null;
    }
    public void EnableRegistrationPage()
    {
        registrationPage.SetActive(true);
        verificationPage.SetActive(false);
        resendVerificatinoPage.SetActive(false);
        loginPage.SetActive(false);
    }
    public void EnableVerificationPage()
    {
        registrationPage.SetActive(false);
        verificationPage.SetActive(true);
        resendVerificatinoPage.SetActive(false);
        loginPage.SetActive(false);
    }
    public void EnableLoginPage()
    {
        registrationPage.SetActive(false);
        verificationPage.SetActive(false);
        resendVerificatinoPage.SetActive(false);
        loginPage.SetActive(true);
    }
    public void EnableResendVerificationPage()
    {
        registrationPage.SetActive(false);
        verificationPage.SetActive(false);
        loginPage.SetActive(false);
        resendVerificatinoPage.SetActive(true);
    }
}
