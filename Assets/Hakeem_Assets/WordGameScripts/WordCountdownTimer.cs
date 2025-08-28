using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WordCountdownTimer : MonoBehaviour
{
    public float totalTime = 30f;
    private float timeRemaining;
    public TextMeshProUGUI timerText;
    public WordGameManager wordGameManager;
    public WordRandomizer wordRandomizer;
    private bool isTimerRunning = false;

    public Button pauseResumeButton; 
    public Sprite pauseIcon; 
    public Sprite resumeIcon; 

    void Start()
    {
        StaticVariables.canStopTimer = true;
        ResetTimer();
    }
    public void UpdateStars()
    {
        StarRating.instance.UpdateStars(timeRemaining,totalTime);
    }
    void Update()
    {
        if (StaticVariables.canStopTimer)
            return;
        if (isTimerRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay();
            }
            else
            {
                StopTimer();
                timeRemaining = 0;
               // wordGameManager.ShowRestartButton();
                //wordGameManager.ShowWinPanel(wordRandomizer.score >= 11);
                wordGameManager.ShowWinPanel(wordRandomizer.isAllWordsFormed());
                //wordGameManager.ShowWinPanel(true);
            }
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StartTimer()
    {
        isTimerRunning = true;
        UpdateButtonIcon(); 
    }

    public void StopTimer()
    {
        isTimerRunning = false;
        UpdateButtonIcon(); 
    }

    public void ResetTimer()
    {
        timeRemaining = totalTime;
        UpdateTimerDisplay();
        StartTimer();
    }

    public bool IsTimerRunning()
    {
        return isTimerRunning;
    }

    public void ToggleTimer()
    {
        if (isTimerRunning)
        {
            StopTimer();
        }
        else
        {
            StartTimer();
        }
    }

    private void UpdateButtonIcon()
    {
        if (isTimerRunning)
        {
            pauseResumeButton.image.sprite = pauseIcon; 
        }
        else
        {
            pauseResumeButton.image.sprite = resumeIcon; 
        }
    }
}