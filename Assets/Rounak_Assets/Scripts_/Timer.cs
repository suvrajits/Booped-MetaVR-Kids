using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float countdownTime = 60f;
    public float currentTime;
    private bool isTimerRunning = false;
    private bool isGameEnded = false;  
    public GameObject GameOverPanel;
    public GameObject pausePanel; 

    void Start()
    {
        StartTimer();
    }
    public void UpdateStars()
    {
        StarRating.instance.UpdateStars(currentTime,countdownTime);
    }
    void Update()
    {
        if (StaticVariables.canStopTimer)
            return;
        if (isGameEnded) return; 

        if (pausePanel.activeSelf)
        {
            PauseTimer();
        }
        else if (!isGameEnded) 
        {
            ResumeTimer();
        }

        if (isTimerRunning)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                currentTime = 0;
                isTimerRunning = false;
                isGameEnded = true;  
                StopTimer();
            }
            UpdateTimerText(currentTime);
        }
    }

    void StartTimer()
    {
        currentTime = countdownTime;
        isTimerRunning = true;
    }

    void UpdateTimerText(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        string timeString = string.Format("{0:00}:{1:00}", minutes, seconds);
        timerText.text = "Time: " + timeString;
    }

    public void StopTimer()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
            isTimerRunning = false;
            isGameEnded = true;
            GameOverPanel.SetActive(true);
        }
    }

    public void PauseTimer()
    {
        isTimerRunning = false;
    }

    public void ResumeTimer()
    {
        if (!isGameEnded) 
        {
            isTimerRunning = true;
        }
    }
}
