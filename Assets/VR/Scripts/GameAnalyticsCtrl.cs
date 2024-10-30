using UnityEngine;
using GameAnalyticsSDK;
using System;

public class GameAnalyticsCtrl : MonoBehaviour
{

    public static GameAnalyticsCtrl instance;
    public enum e_EventType
    {
        SessionStart,
        SessionEnd,
        GameStart,
        GameEnd,
        DoorEnter,
        DoorComplete
    }

    public e_EventType m_EventType;

    private DateTime sessionStartTime;
    private DateTime gameStartTime;

    private void OnEnable()
    {
        if (!instance)
            instance = this;

        GameAnalytics.Initialize();
    }
    private void OnDisable()
    {
        if (instance)
            instance = null;
    }
    void Start()
    {
        Application.logMessageReceived += HandleLog;
        sessionStartTime = DateTime.Now;
        LogEvent(e_EventType.SessionStart);
    }

    public void LogEvent(e_EventType eventType, string gameName = "", string door = "")
    {
        switch (eventType)
        {
            case e_EventType.SessionStart:
                GameAnalytics.NewDesignEvent("SessionStart");
                break;

            case e_EventType.SessionEnd:
                GameAnalytics.NewDesignEvent("SessionEnd");
                double sessionDuration = (DateTime.Now - sessionStartTime).TotalSeconds;
                GameAnalytics.NewDesignEvent($"SessionLength:{sessionDuration}");
                break;

            case e_EventType.GameStart:
                gameStartTime = DateTime.Now;
                GameAnalytics.NewDesignEvent($"GameStart:Game_" + gameName);
                break;

            case e_EventType.GameEnd:
                GameAnalytics.NewDesignEvent($"GameEnd:Game_" + gameName);
                double gamePlayDuration = (DateTime.Now - gameStartTime).TotalSeconds;
                GameAnalytics.NewDesignEvent($"GamePlayTime:{gameName}", gamePlayDuration);
                break;

            case e_EventType.DoorEnter:
                GameAnalytics.NewDesignEvent($"DoorEnter:Door_" + door);
                break;

            case e_EventType.DoorComplete:
                GameAnalytics.NewDesignEvent($"DoorComplete:Door_" + door);
                break;
        }
    }
    private void HandleLog(string logString, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            GameAnalytics.NewErrorEvent(GAErrorSeverity.Critical, logString + "\n" + stackTrace);
        }
    }
    private void OnApplicationQuit()
    {
        LogEvent(e_EventType.SessionEnd);
    }

    public void TriggerEvent()
    {
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "World_01", "Stage_01", "Level_Progress");
        GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "World_01", "Stage_01", "Level_Progress", 200);
    }
}
