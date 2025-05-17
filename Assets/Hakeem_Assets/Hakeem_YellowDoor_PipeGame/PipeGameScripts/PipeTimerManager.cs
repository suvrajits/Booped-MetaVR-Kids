using com.GoliveGames.common;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PipeTimerManager : MonoBehaviour
{
    public Text timerText;
    public float totalTime = 30f;
    private float currentTime;
    private bool isTimerRunning = true;
    public GameObject restartButton;

    private GameManagers gameManager;

    void Start()
    {
        currentTime = totalTime;
        gameManager = FindObjectOfType<GameManagers>(); 
    }
    public void UpdateStars()
    {
        StarRating.instance.UpdateStars(currentTime,totalTime);
    }
    void Update()
    {
        if (StaticVariables.canStopTimer)
            return;
        if (isTimerRunning)
        {
            currentTime -= Time.deltaTime;
            UpdateTimerUI();

            if (currentTime <= 0)
            {
                
                isTimerRunning = false;
                timerText.text = "Time's Up!";
                ShowRestartButton();
                StopGame(false); 
            }
        }
    }

    void UpdateTimerUI()
    {
        timerText.text = " " + Mathf.RoundToInt(currentTime).ToString();
    }

    void ShowRestartButton()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            restartButton.SetActive(true);
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    [SerializeField] Button retryButton;
    void OnRetryBtnListner()
    {
        //GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "PipeGame");
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 7;
            PlayerProgressionHelper.instance.UpdateProgression(0, 7, LoadNextScene);

        });
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 7);
    }
    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void StopGame(bool gameWon)
    {
        
        gameManager.StopGame(gameWon);
        isTimerRunning = false;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }
}
