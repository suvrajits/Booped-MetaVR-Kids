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
        StaticVariables.canShowQuizforRed = false;
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Red", gameName: "RedGame");
        BGMCtrl.instance?.Play_BGM(false);
        CheckBtnStatus();
    }

    public void OnStarClicked(int val)
    {
        for (int i = 0; i < starBtns.Length; i++)
        {
            starBtns[i].enabled = false;
            starAnims[i].enabled = false;
        }
        currentQuestionIndex = 0;
        audioSource.clip = audios[val];
        audioSource.Play();
        StartCoroutine(CheckIfAudioFinished(val));
    }
    void CheckBtnStatus()
    {
        bool isAllPlayed = true;
        questionsCanvas.SetActive(false);
        for (int i = 0; i < starBtns.Length; i++)
        {
            starBtns[i].enabled = starAnims[i].enabled = PlayerPrefs.GetInt("audioStatus_" + i) == 0;
            if (PlayerPrefs.GetInt("audioStatus_" + i) != 1)
            {
                isAllPlayed = false;
                break;
            }
        }
        //if (isAllPlayed)
        //{
        //    Debug.Log("---- Display Questions");
        //    questionsCanvas.SetActive(true);
        //    DisplayQuestion(songID);
        //}
    }

    IEnumerator CheckIfAudioFinished(int val)
    {
        yield return new WaitForSeconds(audioSource.clip.length);
        PlayerPrefs.SetInt("audioStatus_" + val, 1);
        Debug.Log("Audio finished playing!");
        DisplayQuestion(val);
        //CheckBtnStatus();
    }

    #region Question
    [SerializeField] GameObject questionsCanvas;
    [SerializeField] string[] questionsFindHome, questionsEeazyPeazy;
    [SerializeField] string blurbMsg;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] TMP_InputField answerInput;
    [SerializeField] Button nextQuestionBtn;
    [SerializeField] GameObject tickMark;
    [SerializeField] AudioSource tickAudio;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] GameObject textField, nextSceneBtn;

    int currentQuestionIndex;

    void DisplayQuestion(int val)
    {
        songID = val;
        Debug.Log("---- Display Questions");
        questionsCanvas.SetActive(true);
        if (val == 0)
            questionText.text = questionsFindHome[currentQuestionIndex];
        else
            questionText.text = questionsEeazyPeazy[currentQuestionIndex];
        answerInput.text = "";
    }
    int songID, starCount;
    [SerializeField] RedDoorGameAPIHelper redDoorGameAPIHelper;
    public void OnNextClick()
    {
        string starName = songID == 0 ? "Find My Way" : "Eazy Peazy";
        string ans = answerInput.text;
        int qnNum = (currentQuestionIndex + 1);
        redDoorGameAPIHelper.SubmitAnswer(starName, qnNum.ToString(), ans);

        currentQuestionIndex++;
        answerInput.text = string.Empty;
        int totalQn = songID == 0 ? questionsFindHome.Length : questionsEeazyPeazy.Length;
        if (currentQuestionIndex < totalQn)
        {
            DisplayQuestion(songID);
        }
        else
        {
            starCount++;
            Debug.Log("---- Questions Over");
            if (starCount == 2)
            {
                headingText.text = "";
                textField.SetActive(false);
                questionText.text = blurbMsg;
                nextQuestionBtn.gameObject.SetActive(false);
                nextSceneBtn.SetActive(true);
            }
            else
            {
                CheckBtnStatus();
            }
        }
    }

    public void OnNextSceneLoad()
    {
        nextSceneBtn.GetComponent<Button>().interactable = false;
        StaticVariables.canShowDoorLobby = true;
        StaticVariables.canShowQuizforGreen = false;
        StaticVariables.canShowQuizforRed = false;
        StaticVariables.isGameOver = true;
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Red", gameName: "RedGame");
        PlayerProgressionHelper.instance.UpdateProgression(2, 1, LoadNextScene);
    }
    #endregion
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Red, 0, 1);
    }
    private void Update()
    {
        if (questionsCanvas.activeSelf)
        {
            nextQuestionBtn.interactable = answerInput.text.Length > 6;
            tickMark.SetActive(answerInput.text.Length > 6);
            if (answerInput.text.Length == 6)
                tickAudio.Play();
            else
                tickAudio.Stop();
        }
    }
}
