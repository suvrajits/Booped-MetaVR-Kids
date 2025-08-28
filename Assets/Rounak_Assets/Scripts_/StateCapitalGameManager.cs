using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public enum GameState
{
    Playing,
    Paused,
    GameOver
}

public class StateCapitalGameManager : MonoBehaviour
{
    #region Variables

    public Button CheckStateCapital;

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI resultText;

    public InputField answerInput;

    public GameObject objectToEnable;

    private int correctAnswersCount = 0;

    public static StateCapitalGameManager Instance;

    public GameState currentState = GameState.Playing;
    public Button pauseButton;
    public Button resumeButton;
    public GameObject gameOverObject;
    public GameObject victoryObject;
    public Timer timer;
    public Button[] QuestionButtons;
    public Button nextButton;
    public Button nextButton2;
    int CurrentButtonNumber;

    private bool allQuestionsCorrect = false;

    #endregion

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        StaticVariables.canStopTimer = true;
    }
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    public void UpdateScore()
    {
        score += 1000;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }

    #region Dictionary

    private Dictionary<string, string> stateCapitals = new Dictionary<string, string>()
    {
        {"Wyoming", "Cheyenne"},
        {"Texas", "Austin"},
        {"Kansas", "Topeka"},
        {"California", "Sacramento"},
        {"Tennessee", "Nashville"},
        {"Alaska", "Juneau"},
        {"Hawaii", "Honolulu"},
        {"Indiana", "Indianapolis"},
        {"Florida", "Tallahassee"},
        {"Oregon", "Salem"},
        {"North Carolina", "Raleigh"},
        {"Montana", "Helena"},
        {"Georgia", "Atlanta"},
        {"Colorado", "Denver"},
        {"Arizona", "Phoenix"},
        {"Kentucky", "Frankfort"},
        {"Nebraska", "Lincoln"},
        {"North Dakota", "Bismarck"},
        {"Louisiana", "Baton Rouge"},
        {"Utah", "Salt Lake City"},
    };

    #endregion

    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "StateCapitalGame");
        BGMCtrl.instance?.Play_BGM(true);
        CheckFail.ResetLFCount();

        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 6;
            PlayerProgressionHelper.instance.UpdateProgression(0, 6, LoadNextScene);
        }
        );
        nextButton2.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            //StaticVariables.unlockedYellowDoorGames = 6;
            //PlayerProgressionHelper.instance.UpdateProgression(0, 6, LoadNextScene);
        }
        );
    }
    void  LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 6);
    }
    // Start is called before the first frame update
    void Start()
    {

        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(PauseButtonClick);
        }


        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(ResumeButtonClick);
        }

        CheckStateCapital.onClick.AddListener(GenerateQuestion);


    }

    #region Game States
    void PauseButtonClick()
    {
        if (currentState == GameState.Playing)
        {
            PauseGame();
        }
    }

    void ResumeButtonClick()
    {
        if (currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        //Time.timeScale = 0f;
        currentState = GameState.Paused;

    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        currentState = GameState.Playing;

    }

    public void GameOver()
    {
        currentState = GameState.GameOver;


        if (gameOverObject != null)
        {
            Debug.Log("Game Object is Present");
        }
        if (timer != null)
        {
            timer.StopTimer();
        }

    }

    #endregion

    // Update is called once per frame
    void Update()
    {

        if (currentState == GameState.Playing && allQuestionsCorrect)
        {
            OpenVictoryObject();
            GameOver();
        }

    }
    #region Open The Input Field
    public void OnButtonClick()
    {
        if (objectToEnable != null)
        {
            objectToEnable.SetActive(true);
        }
        else
        {
            Debug.LogWarning("No object assigned to be enabled!");
        }
    }

    #endregion


    #region State Capital Gameplay
    public void OpenQuestionBox(string stateName)
    {
        string capital = stateCapitals[stateName];

        questionText.text = "What is the capital of " + stateName + "?";
        Debug.Log(stateName);

        CheckStateCapital.onClick.RemoveAllListeners();
        CheckStateCapital.onClick.AddListener(() => CheckStateCapitalName(capital));
    }

    void GenerateQuestion()
    {
        Debug.LogError("Error: GenerateQuestion should not be called directly.");
    }

    void CheckStateCapitalName(string capitalName)
    {

        string answer = answerInput.text.Trim();
        answer = answer.ToLower();

        if (answer.Equals(capitalName.ToLower()))
        {
            resultText.text = "Correct!";
            UpdateScore();
            Debug.Log("Correct!");
            correctAnswersCount++;
            QuestionButtons[CurrentButtonNumber].interactable = false;
            CheckStateCapital.interactable = false;

            if (correctAnswersCount == 20)
            {
                allQuestionsCorrect = true;
            }

        }
        else
        {
            resultText.text = "Incorrect! The correct answer is " + capitalName;
            Debug.Log("Incorrect! The correct answer is " + capitalName);
        }

        StartCoroutine(DisableGameObjectAfterDelay(objectToEnable, 1.2f));
    }

    private IEnumerator DisableGameObjectAfterDelay(GameObject gameObjectToDisable, float delay)
    {
        yield return new WaitForSeconds(delay);

        questionText.text = "";
        resultText.text = "";
        answerInput.text = "";
        CheckStateCapital.interactable = true;

        gameObjectToDisable.SetActive(false);
    }

    #endregion


    public void SetAllQuestionsCorrect(bool value)
    {
        allQuestionsCorrect = value;
    }
    private void OpenVictoryObject()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "StateCapitalGame");

            StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
            if (victoryObject != null)
            {
                victoryObject.SetActive(true);
                timer.UpdateStars();
            }
        }

    }

    public void AssignButtonNumber(int number)
    {
        CurrentButtonNumber = number;
    }

}


