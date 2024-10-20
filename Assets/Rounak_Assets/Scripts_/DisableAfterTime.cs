using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableAfterTime : MonoBehaviour
{
    public float disableAfterTime = 5.0f;
    private bool isEnabled = true;
    private Coroutine disableCoroutine;

    void Start()
    {
        disableCoroutine = StartCoroutine(DisableAfterTimeCoroutine());
    }

    IEnumerator DisableAfterTimeCoroutine()
    {
        yield return new WaitForSeconds(disableAfterTime);

        if (isEnabled)
        {
            gameObject.SetActive(false);
        }
    }
    public void ResetDisableTimer()
    {
        if (disableCoroutine != null)
        {
            StopCoroutine(disableCoroutine);
        }
        disableCoroutine = StartCoroutine(DisableAfterTimeCoroutine());
        isEnabled = true;
        gameObject.SetActive(true); 
    }

    public void DisableGameObject()
    {
        if (disableCoroutine != null)
        {
            StopCoroutine(disableCoroutine);
        }
        isEnabled = false;
        gameObject.SetActive(false);
    }
}
