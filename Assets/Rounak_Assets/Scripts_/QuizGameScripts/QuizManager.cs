using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public bool isGreenDoorQuiz;
    public List<QuestionsAndAnswers> QnA;
    public GameObject[] options;
    public TextMeshProUGUI QuestionTxt;
    public GameObject quizPanel,quizMainCanvas;
    public GameObject gameOverPanel;
    public GameObject correctPanel;
    public GameObject wrongPanel;
    public Sprite correctAnswerSprite;
    public Sprite wrongAnswerSprite;
    public Button nextButton,retryButton;

    private Sprite[] originalSprites; 
    private int currentQuestionIndex = -1; 
    private List<int> askedQuestions = new List<int>();
    public float panelDisplayTime = 2f; 

    private void Start()
    {
        gameOverPanel.SetActive(false);
        correctPanel.SetActive(false);
        wrongPanel.SetActive(false);

        originalSprites = new Sprite[options.Length];
        for (int i = 0; i < options.Length; i++)
        {
            originalSprites[i] = options[i].GetComponent<Image>().sprite;
        }

        GenerateQuestion();
    }

    public void Answer(bool isCorrect, GameObject selectedOption)
    {
        if (isCorrect)
        {
            StartCoroutine(HandleCorrectAnswer(selectedOption));
        }
        else
        {
            StartCoroutine(HandleWrongAnswer(selectedOption));
        }
    }
    int correctAnsCount = 0;
    private IEnumerator HandleCorrectAnswer(GameObject selectedOption)
    {
        Debug.Log("Correct function called");
        correctAnsCount++;
        askedQuestions.Add(currentQuestionIndex); 
        selectedOption.GetComponent<Image>().sprite = correctAnswerSprite; 
        correctPanel.SetActive(true);
        UpdateScore();
        yield return new WaitForSeconds(panelDisplayTime); 

        correctPanel.SetActive(false); 
        if (askedQuestions.Count < QnA.Count)
        {
            GenerateQuestion();
        }
        else
        {
            bool isWin = correctAnsCount == 5;
            GameOver(isWin);
        }
    }
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    void UpdateScore()
    {
        score += 10;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }
    private IEnumerator HandleWrongAnswer(GameObject selectedOption)
    {
        Debug.Log("Wrong function called");
        askedQuestions.Add(currentQuestionIndex); 
        selectedOption.GetComponent<Image>().sprite = wrongAnswerSprite; 

       
        int correctAnswerIndex = QnA[currentQuestionIndex].CorrectAnswer;
        options[correctAnswerIndex].GetComponent<Image>().sprite = correctAnswerSprite;

        wrongPanel.SetActive(true); 

        yield return new WaitForSeconds(panelDisplayTime); 

        wrongPanel.SetActive(false);
        if (askedQuestions.Count < QnA.Count)
        {
            GenerateQuestion();
        }
        else
        {
            GameOver(false);
        }
    }

    void SetAnswers()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QnA[currentQuestionIndex].Answers[i];

            if (QnA[currentQuestionIndex].CorrectAnswer == i)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
            }
        }
    }

    void GenerateQuestion()
    {
        do
        {
            currentQuestionIndex = Random.Range(0, QnA.Count);
        } while (askedQuestions.Contains(currentQuestionIndex));

        QuestionTxt.text = QnA[currentQuestionIndex].Question;
        ResetButtonSprites();
        SetAnswers();
    }

    void ResetButtonSprites()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<Image>().sprite = originalSprites[i];
        }
    }

    [SerializeField] TextMeshProUGUI textWinInfo;
    void GameOver(bool isWin)
    {
        Debug.Log("Game Over");
        quizPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        StaticVariables.canShowDoorLobby = false;
        StaticVariables.canShowQuizforGreen = !isWin;
        nextButton.gameObject.SetActive(isWin);
        retryButton.gameObject.SetActive(!isWin);
        if (isWin)
        {
            if(isGreenDoorQuiz)
            {
                textWinInfo.text = "Well, look at that! You got them all right. The Green door will open automatically";
            }
            else
            {
                textWinInfo.text = "Well, look at that! You got them all right. The Red door will open automatically";
                StaticVariables.canShowQuizforRed = false;
            }
        }
        else
        {
            textWinInfo.text = "Seems like you got some answers wrong... try again!";
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    void OnRetryBtnListner()
    {
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            if (isGreenDoorQuiz)
                OnNextClickforGreenDoor();
            else
                OnNextClickforRedDoor();
        });
    }
    private void OnEnable()
    {
        //nextButton?.onClick.AddListener(() => OnNextClick());
        retryButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
    }

    public void OnNextClickforGreenDoor()
    {
        quizMainCanvas.SetActive(false);
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, 0);
    }

    public void OnNextClickforRedDoor()
    {
        quizMainCanvas.SetActive(false);
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Red, 0, 0);
    }
}
