using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class TimerScript : MonoBehaviour
{
    public float startTime = 60f;
    public GameObject losingPanel;
    public TextMeshProUGUI timerText;
    public Button[] buttonsToDisable;
    public GameObject activePanel;

    private float currentTime;
    private bool isTimerRunning = true;
    private bool isGameEnded = false;  // New flag to track if the game has ended
    public static TimerScript instance;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }
    public void UpdateStars()
    {
        StarRating.instance.UpdateStars(currentTime, startTime);
    }

    void Start()
    {
        StaticVariables.canStopTimer = true;
        currentTime = startTime;
    }

    void Update()
    {
        if (StaticVariables.canStopTimer)
            return;
        if (isGameEnded) return; 

        if (activePanel.activeSelf)
        {
            isTimerRunning = false;
        }
        else if (!isGameEnded) 
        {
            isTimerRunning = true;
        }

        if (isTimerRunning)
        {
            currentTime -= Time.deltaTime;

            int minutes = Mathf.FloorToInt(currentTime / 60f);
            int seconds = Mathf.FloorToInt(currentTime % 60f);

            timerText.text = string.Format("{0:00}:{1:00}", Mathf.Max(0, minutes), Mathf.Max(0, seconds));

            if (currentTime <= 0)
            {
                currentTime = 0;
                isTimerRunning = false;
                isGameEnded = true;  
                DisableButtons();
                DisplayLosingPanel();
            }
        }
    }

    public void StopTimer()
    {
        isTimerRunning = false;
        isGameEnded = true; 
    }

    void DisableButtons()
    {
        foreach (Button button in buttonsToDisable)
        {
            button.interactable = false;
        }
    }

    void DisplayLosingPanel()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            losingPanel.SetActive(true);
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    [SerializeField] Button retryButton;
    void OnRetryBtnListner()
    {
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "HiddenObjecct");
            StaticVariables.unlockedYellowDoorGames = 5;
            PlayerProgressionHelper.instance.UpdateProgression(0, 5, LoadNextScene);
        });
    }

    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 5);
    }
}
