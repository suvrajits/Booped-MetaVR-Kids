using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using System.Collections.Generic;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class SpellGameManager : MonoBehaviour
{
    public TextMeshProUGUI[] wordOptions;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI messageText;

    public GameObject winPanel; 
    public GameObject losePanel; 
    public Button restartButton;
    public Button nextButton;

    public List<string> correctWords = new List<string> { "Succeed", "Potatoes", "Belief", "Receive", "Unbelievable", "Sheriff" };
    private Dictionary<string, List<string>> wordVariants = new Dictionary<string, List<string>>()
    {
        { "Succeed", new List<string> { "Suceed", "Sucede", "Sucedee", "Succeed" } },
        { "Potatoes", new List<string> { "Potatos", "Potattos", "Patatoes", "Potatoes" } },
        { "Belief", new List<string> { "Beleif", "Balief", "Belieef", "Belief" } },
        { "Receive", new List<string> { "Recieve", "Racieve", "Recieeve", "Receive" } },
        { "Unbelievable", new List<string> { "Unbelivable", "Unbelivable", "Unbeleivable", "Unbelievable" } },
        { "Sheriff", new List<string> { "Shariff", "Sherife", "Sherriff", "Sheriff" } }
    };
    private List<string> usedWords = new List<string>();
    private string currentCorrectWord;
    private int wrongAttempts;
    private int correctWordCount;
    private float timer;
    private const float timeLimit = 50f;

    void Start()
    {
        StaticVariables.canStopTimer = true;
        restartButton.onClick.AddListener(StartGame); 
        StartGame();
        BGMCtrl.instance?.Play_BGM(true);

    }
    bool canTimerRun;
    void Update()
    {
        if (StaticVariables.canStopTimer)
            return;
        if (!canTimerRun)
            return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Round(timer).ToString();
        }
        else
        {
            GameOver();
        }
    }

    void StartGame()
    {
        canTimerRun = true;
        winPanel.SetActive(false); 
        losePanel.SetActive(false); 
        usedWords.Clear();
        wrongAttempts = 0;
        correctWordCount = 0;
        timer = timeLimit;
        messageText.text = "";
        SetWords();
    }

    void SetWords()
    {
        if (correctWordCount == correctWords.Count)
        {
            WinGame();
            return;
        }

        do
        {
            currentCorrectWord = correctWords[Random.Range(0, correctWords.Count)];
        } while (usedWords.Contains(currentCorrectWord));

        usedWords.Add(currentCorrectWord);

        List<string> options = new List<string>(wordVariants[currentCorrectWord]);
        options.Shuffle();

        for (int i = 0; i < wordOptions.Length; i++)
        {
            wordOptions[i].text = options[i];
            int index = i;  
            wordOptions[i].GetComponentInParent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
            wordOptions[i].GetComponentInParent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            HandleWordClick(index));
        }
    }
    [SerializeField] AudioSource correctAns;
    void HandleWordClick(int index)
    {
        OnWordClick(wordOptions[index].text, wordOptions[index].gameObject);
    }
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;
    public void UpdateScore()
    {
        score += 1000;
        if (scoreText)
            scoreText.text = "Score: " + score;
    }
    void OnWordClick(string selectedWord,GameObject go)
    {
        if (selectedWord == currentCorrectWord)
        {
            correctWordCount++;
            UpdateScore();
            if (correctWordCount == correctWords.Count)
            {
                WinGame();
            }
            else
            {
                messageText.text = "Correct!";
                Invoke("SetWords", 0.5f);
                correctAns.Play();
            }
        }
        else
        {
            wrongAttempts++;
            if (wrongAttempts >= 3)
            {
                GameOver();
            }
            else
            {
                messageText.text = "Wrong! Attempts left: " + (3 - wrongAttempts);
                iTween.ShakePosition(go.gameObject, iTween.Hash("x", 0.3f, "time", 0.2f));
            }
        }
    }

    void WinGame()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
            canTimerRun = false;
            winPanel.SetActive(true);
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Green", gameName: "MerryGoGame");

            StarRating.instance.UpdateStars(timer, timeLimit);
        }
    }

    void GameOver()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            canTimerRun = false;
            losePanel.SetActive(true);
            CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
        }
    }
    void OnRetryBtnListner()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "MerryGoGame");
        restartButton.onClick = new Button.ButtonClickedEvent();
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedGreenDoorGames = 2;
            PlayerProgressionHelper.instance.UpdateProgression(1, 2, LoadNextScene);

        });
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, 2);
    }
    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "MerryGoGame");

        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedGreenDoorGames = 2;
            PlayerProgressionHelper.instance.UpdateProgression(1, 2, LoadNextScene);
        }
        );
    }
}

public static class ListExtensions
{
    private static System.Random rng = new System.Random();

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
   
}
