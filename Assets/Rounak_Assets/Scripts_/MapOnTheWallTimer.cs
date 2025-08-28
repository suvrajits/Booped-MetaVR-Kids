using UnityEngine;
using TMPro;
using UnityEngine.UI;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public float startTime = 60f;
    private float currentTime;
    public TextMeshProUGUI timerText;
    public GameObject losePanel;
    public GameObject activePanel;
    public Button nextButton, retryButton;

    private bool isTimerRunning = false;
    private bool isGameEnded = false;
    public static GameTimer instance;
    public AudioSource correctAnsAudio;
    private void Awake()
    {
        if (!instance)
            instance = this;
    }
    void Start()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "MapOnTheWall");
        BGMCtrl.instance?.Play_BGM(true);
        CheckFail.ResetLFCount();

        StaticVariables.canStopTimer = true;
        currentTime = startTime;
        isTimerRunning = true;
        losePanel.SetActive(false);
    }
    public void UpdateStars()
    {
        StarRating.instance.UpdateStars(currentTime,startTime);
    }

    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    public void UpdateScore()
    {
        score += 1000;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }

    #region Scene Changer
    private void OnEnable()
    {
        Debug.Log("OnEnable called, setting up nextButton listener.");
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(() =>
            {
                //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "MapOntheWall");
                StaticVariables.unlockedYellowDoorGames = 4;
                PlayerProgressionHelper.instance.UpdateProgression(0, 4, LoadNextScene);

            });
        }
        else
        {
            Debug.LogError("Next button is not assigned in the Inspector.");
        }
    }
    #endregion
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 4);
    }
    void Update()
    {
        if (StaticVariables.canStopTimer || StaticVariables.m_GameState!=StaticVariables.e_GameState.GamePlay)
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
            if (currentTime > 0)
            {
                currentTime -= Time.deltaTime;
                UpdateTimerDisplay(currentTime);
            }
            else
            {
                currentTime = 0;
                isTimerRunning = false;
                UpdateTimerDisplay(currentTime);
                TimerEnded();
            }
        }
    }

    public void StopTimer()
    {
        isTimerRunning = false;
        isGameEnded = true; 
    }

    void UpdateTimerDisplay(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void TimerEnded()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            Debug.Log("Timer has ended!");
            losePanel.SetActive(true);
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
            isGameEnded = true;
        }
    }
    void OnRetryBtnListner()
    {
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "MapOntheWall");
            StaticVariables.unlockedYellowDoorGames = 4;
            PlayerProgressionHelper.instance.UpdateProgression(0, 4, LoadNextScene);
        });
    }
}
