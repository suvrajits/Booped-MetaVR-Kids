using UnityEngine;
public class StaticVariables
{
    public static bool canShowDoorLobby = false;
    public static bool canShowQuizforGreen = false;
    public static bool canShowQuizforRed = false;
    public static bool isGameOver = false;
    public static bool canStopTimer = false;

    public enum e_GameState
    {
        GamePlay,LC,LF
    }
    public static e_GameState m_GameState;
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
