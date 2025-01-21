using UnityEngine;
using System;
public class CheckFail : MonoBehaviour
{
    static int lfCount = 0;
    public static void CheckLF(Action OnRetryBtn)
    {
        lfCount++;
        if (lfCount == 2)
        {
            lfCount = 0;
            OnRetryBtn?.Invoke();
        }
    }
}
