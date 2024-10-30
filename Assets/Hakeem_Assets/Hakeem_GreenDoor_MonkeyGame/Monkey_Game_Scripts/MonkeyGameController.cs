using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using com.GoliveGames.common;

public class MonkeyGameController : MonoBehaviour
{
    public static MonkeyGameController Instance;

    public MonkeyNumberButton[] numberButtons;
    public GameObject losePanel;
    public GameObject winPanel;
    public UnityEngine.UI.Button restartButton;
    public TextMeshProUGUI correctAttemptsText;
    public TextMeshProUGUI chancesLeftText;
    public Button nextButton;

    private List<int> numbers = new List<int> { 6, 7, 10, 3, 9, 4 };
    private MonkeyNumberButton firstSelected;
    private MonkeyNumberButton secondSelected;
    private int successfulAttempts;
    private int failedAttempts;
    private int consecutiveFailures;

    private void Start()
    {
        Instance = this;
        losePanel.SetActive(false);
        winPanel.SetActive(false);
        restartButton.gameObject.SetActive(false);
        correctAttemptsText.text = "Correct Attempts: 0";
        chancesLeftText.text = "Chances Left: 3";
        ShuffleNumbers();
        ResetGame();
    }

    public void OnNumberClick(MonkeyNumberButton clickedButton)
    {
        if (firstSelected == null)
        {
            firstSelected = clickedButton;
        }
        else if (secondSelected == null && firstSelected != clickedButton)
        {
            secondSelected = clickedButton;
            CheckMatch();
        }
    }

    private void CheckMatch()
    {
        int sum = firstSelected.number + secondSelected.number;
        if (sum == 13)
        {
            Debug.Log("Matched!");
            successfulAttempts++;
            consecutiveFailures = 0;
            correctAttemptsText.text = "Correct Attempts: " + successfulAttempts;

            if (successfulAttempts >= 3)
            {
                if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
                {
                    StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                    winPanel.SetActive(true);
                    GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Green", gameName: "MonkeyBarGame");

                    StarRating.instance.UpdateStars(80, 100);
                    restartButton.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            Debug.Log("Not Matched!");
            failedAttempts++;
            consecutiveFailures++;
            chancesLeftText.text = "Chances Left: " + (3 - consecutiveFailures);

            if (consecutiveFailures >= 3)
            {
                if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
                {
                    StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
                    losePanel.SetActive(true);
                    restartButton.gameObject.SetActive(true);
                    ShuffleNumbers();
                }
            }
        }
        ResetSelection();
    }

    private void ResetSelection()
    {
        firstSelected = null;
        secondSelected = null;
    }

    private void ShuffleNumbers()
    {
        numbers.Shuffle();
        for (int i = 0; i < numberButtons.Length; i++)
        {
            numberButtons[i].SetNumber(numbers[i]);
        }
    }

    public void ResetGame()
    {
        Debug.Log("Resetting Game!");
        successfulAttempts = 0;
        failedAttempts = 0;
        consecutiveFailures = 0;
        correctAttemptsText.text = "Correct Attempts: 0";
        chancesLeftText.text = "Chances Left: 3";
        losePanel.SetActive(false);
        winPanel.SetActive(false);
        restartButton.gameObject.SetActive(false);
        ShuffleNumbers();
        ResetSelection();
    }
    private void OnEnable()
    {
        GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Green", gameName: "MonkeyBarGame");

        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedGreenDoorGames = 1;
            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, 1);
        });
    }
}
