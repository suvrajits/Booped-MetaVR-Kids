using UnityEngine;
using TMPro;
using UnityEngine.UI;
using com.GoliveGames.common;
using System.Collections;
using UnityEngine.SceneManagement;
public class QuestionManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string questionText;
        public string[] correctAnswers;
    }

    public Question[] questions;
    private int currentQuestionIndex = 0;
    private int wrongAnswerCount = 0;

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI incorrectMessageText;
    public TextMeshProUGUI correctMessageText; // Added for correct message
    public TMP_InputField answerInput;
    public Button checkAnswerButton;
    public GameObject winPanel;
    public GameObject losePanel;
    public Button nextButton;

    void Start()
    {
        StaticVariables.m_GameState = StaticVariables.e_GameState.GamePlay;
        if (questions.Length > 0)
        {
            DisplayQuestion();
        }

        checkAnswerButton.onClick.AddListener(CheckAnswer);
        BGMCtrl.instance?.Play_BGM(true);

    }

    void DisplayQuestion()
    {
        questionText.text = questions[currentQuestionIndex].questionText;
        answerInput.text = "";
        incorrectMessageText.text = "";
        correctMessageText.text = ""; // Clear correct message
    }

    void CheckAnswer()
    {
        string playerAnswer = answerInput.text.Trim().ToLower();
        bool isCorrect = false;

        foreach (string correctAnswer in questions[currentQuestionIndex].correctAnswers)
        {
            if (playerAnswer == correctAnswer.ToLower())
            {
                isCorrect = true;
                break;
            }
        }

        if (isCorrect)
        {
            StartCoroutine(HandleCorrectAnswer());
        }
        else
        {
            wrongAnswerCount++;
            if (wrongAnswerCount >= 3)
            {
                ShowLosePanel();
                //GameOver(false);
            }
            else
            {
                incorrectMessageText.text = "Incorrect! Try again.";
            }
        }
    }

    IEnumerator HandleCorrectAnswer()
    {
        correctMessageText.text = "Correct!"; // Show correct message
        UpdateScore();
        yield return new WaitForSeconds(2f); // Wait for 2 seconds

        currentQuestionIndex++;
        wrongAnswerCount = 0;

        if (currentQuestionIndex < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            ShowWinPanel();
            //GameOver(true);
        }
    }
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    void UpdateScore()
    {
        score += 1000;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }
    [SerializeField] GameObject quizPanel, gameOverPanel, retryButton, quizMainCanvas;
    [SerializeField] TextMeshProUGUI textWinInfo;

    void GameOver(bool isWin)
    {
        Debug.Log("Game Over");
        quizPanel?.SetActive(false);
        gameOverPanel.SetActive(true);
        //StaticVariables.canShowDoorLobby = false;
        checkAnswerButton.interactable = false;
        //StaticVariables.canShowQuizforRed = !isWin;
        nextButton.gameObject.SetActive(isWin);
        retryButton.gameObject.SetActive(!isWin);
        //if (isWin)
        //    textWinInfo.text = "Well, look at that! You got them all right. The Red door will open automatically";
        //else
        //    textWinInfo.text = "Seems like you got some answers wrong... try again!";
    }
    void ShowWinPanel()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
            winPanel.SetActive(true);
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Green", gameName: "QuizGame");

            checkAnswerButton.interactable = false;
        }
    }

    void ShowLosePanel()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            losePanel.SetActive(true);
            checkAnswerButton.interactable = false;
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    void OnRetryBtnListner()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "QuizGame");
        Button restartButton = retryButton.GetComponent<Button>();
        restartButton.onClick = new Button.ButtonClickedEvent();
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedGreenDoorGames = 3;
            PlayerProgressionHelper.instance.UpdateProgression(1, 3, LoadNextScene);
        });
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, 3);
    }
    public void OnNextClick()
    {
        //quizMainCanvas?.SetActive(false);
        StaticVariables.unlockedGreenDoorGames = 3;
        PlayerProgressionHelper.instance.UpdateProgression(1, 3, LoadNextScene);
    }

    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "QuizGame");

        retryButton.GetComponent<Button>().onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
    }
}
