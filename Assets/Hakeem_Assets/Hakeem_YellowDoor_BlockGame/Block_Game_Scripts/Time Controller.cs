using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerController : MonoBehaviour
{
    public float totalTime = 30f;
    public float currentTime;
    public TextMeshProUGUI timerText;
    public Button restartButton;
    public GameObject losePanel,gamePlayObj; 
    public Image loseImage;
    public static TimerController instance;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    void Start()
    {
        currentTime = totalTime;
        restartButton.gameObject.SetActive(false);
        losePanel.SetActive(false);
        Time.timeScale = 1; 
    }

    void Update()
    {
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
        if(gamePlayObj)
            gamePlayObj.SetActive(false);
        restartButton.gameObject.SetActive(true);
        //Time.timeScale = 0; 
    }

    void ShowLosePanel()
    {
        losePanel.SetActive(true);
       
    }

    public void ResetTimer()
    {
        currentTime = totalTime;
        restartButton.gameObject.SetActive(false);
        losePanel.SetActive(false);
    }
}
