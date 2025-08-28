using com.GoliveGames.common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectFinderGame : MonoBehaviour
{
    public GameObject initPopup, downButtons;
    public GameObject[] hiddenObjects;
    public GameObject winPanel;

    public Button nextButton;

    public TimerScript timerScript;

    private int foundObjectsCount = 0;
    void Start()
    {
        BGMCtrl.instance?.Play_BGM(true);

        Invoke(nameof(ActivateInitPopup), 5f);
        foreach (GameObject obj in hiddenObjects)
        {
            obj.SetActive(true);
            obj.GetComponent<Button>().enabled = false;
        }

        winPanel.SetActive(false);
    }

    void ActivateInitPopup()
    {
        initPopup.SetActive(true);
        foreach (GameObject obj in hiddenObjects)
        {
            obj.GetComponent<Button>().enabled = true;
        }
    }

    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "HiddenObjecct");
        CheckFail.ResetLFCount();

        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 5;
            PlayerProgressionHelper.instance.UpdateProgression(0, 5,LoadNextScene);
        }
        );
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 5);
    }
    public void ObjectFound()
    {
        foundObjectsCount++;
        UpdateScore();
        if (foundObjectsCount == hiddenObjects.Length)
        {
            DisplayWinPanel();
        }
    }
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    public void UpdateScore()
    {
        score += 1000;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }

    void DisplayWinPanel()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
            winPanel.SetActive(true);
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "HiddenObjecct");

            TimerScript.instance.UpdateStars();
            timerScript.StopTimer();
        }
    }
}

