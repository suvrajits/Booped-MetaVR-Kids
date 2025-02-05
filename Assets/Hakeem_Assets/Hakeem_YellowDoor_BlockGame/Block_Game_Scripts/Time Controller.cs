using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class TimerController : MonoBehaviour
{
    public float totalTime = 30f;
    public float currentTime;
    public TextMeshProUGUI timerText;
    public Button restartButton;
    public GameObject losePanel, gamePlayObj, winPanel;
    public Image loseImage;
    public static TimerController instance;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    void Start()
    {
        StaticVariables.m_GameState = StaticVariables.e_GameState.GamePlay;
        StaticVariables.canStopTimer = true;
        currentTime = totalTime;
        restartButton.gameObject.SetActive(false);
        losePanel.SetActive(false);
        Time.timeScale = 1;
    }

    void Update()
    {
        if (StaticVariables.canStopTimer || StaticVariables.m_GameState != StaticVariables.e_GameState.GamePlay)
            return;

        if (isTimeUp)
            return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            TimeUp();
        }
    }

    void UpdateTimerUI()
    {
        timerText.text = "Time: " + Mathf.Round(currentTime).ToString();
    }
    bool isTimeUp;
    void TimeUp()
    {
        isTimeUp = true;
        Debug.Log("Time's up! Game Over!");
        ShowLosePanel();
        if (gamePlayObj)
            gamePlayObj.SetActive(false);
        restartButton.gameObject.SetActive(true);
    }

    void ShowLosePanel()
    {
        if (StaticVariables.m_GameState==StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            losePanel.SetActive(true);
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    void OnRetryBtnListner()
    {
        restartButton.onClick = new Button.ButtonClickedEvent();
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
#if UNITY_IOS || UNITY_ANDROID
            StaticVariables.unlockedYellowDoorGames = 10;
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 10);
        PlayerProgressionHelper.instance.UpdateProgression(0, 10,LoadNextSceneIOS);
#else
            StaticVariables.unlockedYellowDoorGames = 3;
            PlayerProgressionHelper.instance.UpdateProgression(0, 3, LoadNextScene);
#endif
        });
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 3);
    }
    void LoadNextSceneIOS()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 10);
    }
    public void ResetTimer()
    {
        currentTime = totalTime;
        restartButton.gameObject.SetActive(false);
        losePanel.SetActive(false);
    }
}
