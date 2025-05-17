using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.GoliveGames.common;
using UnityEngine.SceneManagement;

public class HouseGameManager : MonoBehaviour
{
    public TextMeshProUGUI myText;
    public GameObject panel;
    public GameObject VictoryPanel;
    public GameObject IncorrectPanel;
    public string expectedText;
    public float delay = 2.0f;
    public Button nextButton,retryButton;
    public GameObject[] MailBoxPanels;
    private int levelNum = 0;
    public void CheckTextAndDisplayResult()
    {
        if (myText != null)
        {
            if (myText.text == expectedText)
            {
                myText.text = "Correct!";
                StartCoroutine(DisplayVictoryPanelAfterDelay());
            }
            else
            {
                CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
                myText.text = "Incorrect!";
                if (IncorrectPanel != null)
                {
                    IncorrectPanel.SetActive(true);
                }
                else
                {
                    Debug.LogError("IncorrectPanel GameObject is not assigned.");
                }
                StartCoroutine(DisablePanelAfterDelay());
            }
        }
        else
        {
            Debug.LogError("TextMeshProUGUI is not assigned.");
        }
    }

    void OnRetryBtnListner()
    {
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "HouseRiddle");
            StaticVariables.unlockedYellowDoorGames = 1;
            PlayerProgressionHelper.instance.UpdateProgression(0,1, LoadNextScene);
        });
    }

    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow",gameName:"HouseRiddle");
        StaticVariables.isFirstTime = 1;
        StaticVariables.isYellowGameStarted = 1;
        CheckFail.ResetLFCount();

        BGMCtrl.instance?.Play_BGM(true);
        nextButton.onClick.AddListener(() =>
        {
            //GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "HouseRiddle");
            StaticVariables.unlockedYellowDoorGames = 1;
            PlayerProgressionHelper.instance.UpdateProgression(0, 1,LoadNextScene);
        });
        retryButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 1);
    }
    private IEnumerator DisplayVictoryPanelAfterDelay()
    {
        //PlayerProgress.instance.SavePlayerProgress(true);
        yield return new WaitForSeconds(delay);
        VictoryPanel.SetActive(true);
        StartCoroutine(DisablePanelAfterDelay());
    }

    private IEnumerator DisablePanelAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        if (panel != null)
        {
            panel.SetActive(false);
        }
        else
        {
            Debug.LogError("Panel GameObject is not assigned.");
        }

        if (MailBoxPanels != null && MailBoxPanels.Length > 0)
        {
            foreach (var obj in MailBoxPanels)
            {
                if (obj != null && obj.activeSelf)
                {
                    obj.SetActive(false);
                }
            }
        }
        else
        {
            Debug.LogWarning("MailBoxPanels not assigned");
        }

        if (IncorrectPanel != null)
        {
            IncorrectPanel.SetActive(false);
        }
    }
}
