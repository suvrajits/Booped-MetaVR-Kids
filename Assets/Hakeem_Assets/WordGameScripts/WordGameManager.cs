using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class WordGameManager : MonoBehaviour
{
    public TextMeshProUGUI currentWordText;
    public TextMeshProUGUI messageText;
    public GameObject losePanel;
    public GameObject winPanel;
    public Button nextButton;

    //private string[] targetWords = { "MOPED", "OPENS", "HARRY", "SHOES", "DUBAI" };
    private string[] targetWords = { "Ant", "Rat", "Ten", "Son", "Net","Eat","Ran","Are","Set","Sat","Art","Ore","Era",
    "Rate","Sane","Tear","Rent","Note","Earn","Rose","Oats","Nest","Nose",
    "Stare","Rates","Notes","Roast","Earns","Tones","Stone","Sterm",
    "Senetors","Astern","Toners"};

    private int currentWordIndex = 0;
    private string currentWord = "";

    private int[] wrongLetterClicksPerWord = new int[5];
    private int[] lastWordIndex = new int[26];

    public int maxWrongLetterClicks = 3;
    private bool isConfirmationPanelActive = false;
    public GameObject confirmationPanel;

    private bool isAllWordsFormed = false;

    public WordCountdownTimer countdownTimer;

    public int CurrentWordIndex
    {
        get { return currentWordIndex; }
    }

    void Start()
    {
        if (losePanel != null)
            losePanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);
    }
    void Dummy()
    {

    }
    public void ShowWinPanel(bool status)
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {

            winPanel.SetActive(status);
            losePanel.SetActive(!status);
            if (countdownTimer != null)
            {
                countdownTimer.StopTimer();
                if (status)
                    countdownTimer.UpdateStars();
            }

            if (status)
            {
                //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Green", gameName: "WordGame");

                StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                StaticVariables.RedDoorUnlocked = 1;
                //PlayerProgressionHelper.instance.UpdateProgression(2, 0, Dummy);
            }
            else
            {
                StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
                CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
            }
        }
    }
    [SerializeField] Button restartButton;
    void OnRetryBtnListner()
    {
        Debug.LogError("###########################");
        restartButton.onClick = new Button.ButtonClickedEvent();
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() =>
        {
            losePanel.SetActive(false);
            OnNexClick();
        });
    }
    public void AddLetter(char letter)
    {
        if (currentWordIndex < 0 || currentWordIndex >= targetWords.Length)
        {
            Debug.LogError("Invalid currentWordIndex: " + currentWordIndex);
            return;
        }

        int currentIndex = targetWords[currentWordIndex].IndexOf(letter) + 1;
        if (currentIndex == 0)
        {
            wrongLetterClicksPerWord[currentWordIndex]++;
            if (wrongLetterClicksPerWord[currentWordIndex] >= maxWrongLetterClicks)
            {

                //ShowRestartButton();
            }
        }
        else
        {

            currentWord += letter;
            currentWordText.text = currentWord;

            if (currentWord == targetWords[currentWordIndex])
            {
                StartCoroutine(DisplayWordAndProceed());
            }
            else
            {

            }
        }
    }
    [SerializeField] GameObject tickMark;
    [SerializeField] AudioSource audioSource;
    private IEnumerator DisplayWordAndProceed()
    {
        yield return new WaitForSeconds(1.0f);

        currentWordIndex++;
        Debug.Log("---- currentWordIndex");
        tickMark.SetActive(true);
        audioSource.Play();
        if (currentWordIndex < targetWords.Length)
        {
            currentWord = "";
            currentWordText.text = "";

            LetterButton[] letterButtons = FindObjectsOfType<LetterButton>();
            foreach (LetterButton button in letterButtons)
            {
                button.UpdateLetterArray();
            }
        }
        else
        {

            messageText.text = "";
            isAllWordsFormed = true;

            if (countdownTimer != null)
                countdownTimer.StopTimer();


            if (winPanel != null)
            {
                winPanel.SetActive(true);
                countdownTimer.UpdateStars();
            }

        }
        yield return new WaitForSeconds(1.0f);
        tickMark.SetActive(false);
        audioSource.Stop();
    }

    public void RestartGame()
    {
        for (int i = 0; i < wrongLetterClicksPerWord.Length; i++)
        {
            wrongLetterClicksPerWord[i] = 0;
        }

        currentWordIndex = 0;
        currentWord = "";
        currentWordText.text = "";
        isAllWordsFormed = false;

        LetterButton[] letterButtons = FindObjectsOfType<LetterButton>();
        foreach (LetterButton button in letterButtons)
        {
            button.UpdateLetterArray();
        }

        if (losePanel != null)
            losePanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (countdownTimer != null)
            countdownTimer.ResetTimer();
    }

    public void ExitGame()
    {
        if (!isConfirmationPanelActive)
        {
            confirmationPanel.SetActive(true);
            isConfirmationPanelActive = true;
        }
    }

    public void ConfirmExit(bool shouldExit)
    {
        Debug.Log("Exit confirmation received: " + shouldExit);
        confirmationPanel.SetActive(false);
        isConfirmationPanelActive = false;

        if (shouldExit)
        {
            Debug.Log("Exiting game...");
            Application.Quit();
        }
    }

    public void ShowRestartButton()
    {
        if (losePanel != null)
            losePanel.SetActive(true);
    }
    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "WordGame");

        nextButton.onClick.AddListener(() => OnNexClick());
    }
    [SerializeField] GameObject treasureBox;
    void OnNexClick()
    {
        winPanel.SetActive(false);
        treasureBox.SetActive(true);
    }

    public void OnTreasureClick()
    {
        //StaticVariables.canShowQuizforRed = true;
        StaticVariables.unlockedGreenDoorGames = 4;
        PlayerProgressionHelper.instance.UpdateProgression(1, 4, LoadNextScene);
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, 4);
    }
}