using UnityEngine;
public class StaticVariables
{
    public static bool canShowDoorLobby = false;
    public static bool canShowQuizforGreen = false;
    public static bool canShowQuizforRed = false;
    public static bool isGameOver = false;
    public static bool canStopTimer = false;
    public static bool isBookOpened = false;

    public static int totalYellowDoorGames = 10;
    public static int totalGreenDoorGames = 4;


    public enum e_GameState
    {
        GamePlay,LC,LF
    }
    public static e_GameState m_GameState;


    public static string userMail
    {
        get
        {
            return PlayerPrefs.GetString("UserMail", "");
        }
        set
        {
            PlayerPrefs.SetString("UserMail", value);
        }
    }
    public static string userName
    {
        get
        {
            return PlayerPrefs.GetString("UserName", "");
        }
        set
        {
            PlayerPrefs.SetString("UserName", value);
        }
    }
    public static string userPW
    {
        get
        {
            return PlayerPrefs.GetString("UserPW", "");
        }
        set
        {
            PlayerPrefs.SetString("UserPW", value);
        }
    }

    public static int isFirstTime
    {
        get
        {
            return PlayerPrefs.GetInt("IsFirstTime", 0);
        }
        set
        {
            PlayerPrefs.SetInt("IsFirstTime", value);
        }
    }

    public static int isYellowGameStarted
    {
        get
        {
            return PlayerPrefs.GetInt("isYellowGameStarted", 0);
        }
        set
        {
            PlayerPrefs.SetInt("isYellowGameStarted", value);
        }
    }
    public static int unlockedYellowDoorGames
    {
        get
        {
            return PlayerPrefs.GetInt("yellowDoorGames", 0);
        }
        set
        {
            PlayerPrefs.SetInt("yellowDoorGames", value);
        }
    }
    public static int unlockedGreenDoorGames
    {
        get
        {
            return PlayerPrefs.GetInt("greenDoorGames", 0);
        }
        set
        {
            PlayerPrefs.SetInt("greenDoorGames", value);
        }
    }

    public static int EnableBookBtn
    {
        get
        {
            return PlayerPrefs.GetInt("enableBookBtn", 0);
        }
        set
        {
            PlayerPrefs.SetInt("enableBookBtn", value);
        }
    }
    public static int GreenDoorUnlocked
    {
        get
        {
            return PlayerPrefs.GetInt("greenDoorUnlocked", 0);
        }
        set
        {
            PlayerPrefs.SetInt("greenDoorUnlocked", value);
        }
    }
    public static int RedDoorUnlocked
    {
        get
        {
            return PlayerPrefs.GetInt("redDoorUnlocked", 0);
        }
        set
        {
            PlayerPrefs.SetInt("redDoorUnlocked", value);
        }
    }
}
