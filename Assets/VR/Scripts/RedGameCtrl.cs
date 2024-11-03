using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using com.GoliveGames.common;

public class RedGameCtrl : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] audios;
    public Button[] starBtns;
    public Animator[] starAnims;

    private void Start()
    {
        GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Red", gameName: "RedGame");

        CheckBtnStatus();
    }

    public void OnStarClicked(int val)
    {
        for (int i = 0; i < starBtns.Length; i++)
        {
            starBtns[i].enabled = false;
            starAnims[i].enabled = false;
        }
        audioSource.clip = audios[val];
        audioSource.Play();
        StartCoroutine(CheckIfAudioFinished(val));
    }
    void CheckBtnStatus()
    {
        bool isAllPlayed = true;

        for (int i = 0; i < starBtns.Length; i++)
        {
            starBtns[i].enabled = starAnims[i].enabled = PlayerPrefs.GetInt("audioStatus_" + i) == 0;
            if (PlayerPrefs.GetInt("audioStatus_" + i) != 1)
            {
                isAllPlayed = false;
                break;
            }
        }
        if (isAllPlayed)
        {
            Debug.Log("---- Display Questions");
            questionsCanvas.SetActive(true);
            DisplayQuestion();
        }
    }

    IEnumerator CheckIfAudioFinished(int val)
    {
        yield return new WaitForSeconds(audioSource.clip.length);
        PlayerPrefs.SetInt("audioStatus_" + val, 1);
        Debug.Log("Audio finished playing!");
        CheckBtnStatus();
    }

    #region Question
    [SerializeField] GameObject questionsCanvas;
    [SerializeField] string[] questions;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] TMP_InputField answerInput;
    [SerializeField] Button nextQuestionBtn;
    [SerializeField] GameObject tickMark;
    [SerializeField] AudioSource tickAudio;

    int currentQuestionIndex;

    void DisplayQuestion()
    {
        questionText.text = questions[currentQuestionIndex];
        answerInput.text = "";
    }

    public void OnNextClick()
    {
        currentQuestionIndex++;
        answerInput.text = string.Empty;
        if (currentQuestionIndex < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            Debug.Log("---- Questions Over");
            StaticVariables.canShowDoorLobby = true;
            StaticVariables.canShowQuizforGreen = false;
            StaticVariables.canShowQuizforRed = false;
            StaticVariables.isGameOver = true;
            GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Red", gameName: "RedGame");

            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Red, 0, 1);
            //SceneManager.LoadSceneAsync("VR_StartSplashScreen");
        }
    }
    #endregion

    private void Update()
    {
        if (questionsCanvas.activeSelf)
        {
            nextQuestionBtn.interactable = answerInput.text.Length > 3;
            tickMark.SetActive(answerInput.text.Length > 3);
            if (answerInput.text.Length == 3)
                tickAudio.Play();
            else
                tickAudio.Stop();
        }
    }
}
