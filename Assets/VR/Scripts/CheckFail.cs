using UnityEngine;
using System;
public class CheckFail : MonoBehaviour
{
    static int lfCount = 0;
    static string currentGameName;
    public static void CheckLF(Action OnRetryBtn, string gameName)
    {
        if (currentGameName != gameName)
        {
            currentGameName = gameName;
            lfCount = 0;
        }

        lfCount++;
        if (lfCount == 9999)
        {
            lfCount = 0;
            OnRetryBtn?.Invoke();
        }
    }
    public static void ResetLFCount()
    {
        //lfCount = 0;
    }
}
