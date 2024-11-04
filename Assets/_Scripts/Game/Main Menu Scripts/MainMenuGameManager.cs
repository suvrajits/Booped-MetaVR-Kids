using com.GoliveGames.common;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MainMenuGameManager : MonoBehaviour
{
    public static MainMenuGameManager Instance;
    [SerializeField] GameObject SplashPanel;
    [SerializeField] GameObject LevelSelectPanel;
    [SerializeField] GameObject lockObj;
    [SerializeField] GameObject forestEnvi, doorLobby, quizCanvasGreen, quizCanvasRed, limboIntro_GreenDoor;
    [SerializeField] GameObject[] allDoorObj, woodenDoorObj;
    [SerializeField] Button YellowDoorButton;
    [SerializeField] Button GreenDoorButton;
    [SerializeField] Animator yellowDoorAnim;
    private void Awake()
    {
        #region Static instance declaration 

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        #endregion
        //if(!StaticVariables.canShowQuiz)
        //StaticVariables.canShowQuizforGreen = true;
        //StaticVariables.canShowDoorLobby = true;
        //StaticVariables.canShowQuizforRed = true;
        //StaticVariables.isGameOver = true;
        CheckandEnableScreen();
    }

    void CheckandEnableScreen()
    {
        if (StaticVariables.isGameOver)
        {
            doorLobby?.SetActive(true);
            EnableDoorScreen();
        }
        else
        {
            EnableDoorScreen();
            if (!StaticVariables.canShowQuizforGreen && !StaticVariables.canShowQuizforRed)
            {
                forestEnvi?.SetActive(!StaticVariables.canShowDoorLobby);
                lockObj?.SetActive(!StaticVariables.canShowDoorLobby);
                doorLobby?.SetActive(StaticVariables.canShowDoorLobby);
                limboIntro_GreenDoor.SetActive(StaticVariables.canShowDoorLobby);
            }
            if (StaticVariables.canShowQuizforGreen)
            {
                doorLobby?.SetActive(true);
                lockObj?.SetActive(false);
                quizCanvasGreen.SetActive(true);
                quizCanvasRed.SetActive(false);
            }
            if (StaticVariables.canShowQuizforRed)
            {
                quizCanvasGreen.SetActive(false);
                limboIntro_GreenDoor.SetActive(false);
                doorLobby?.SetActive(true);
                lockObj?.SetActive(false);
                quizCanvasRed.SetActive(true);
            }
            if (!StaticVariables.canShowDoorLobby && !StaticVariables.canShowQuizforGreen)
            {
                Invoke(nameof(EnableDirectionPopup), 1f);
            }
        }

    }
    void EnableDoorScreen()
    {
        for (int i = 0; i < allDoorObj.Length; i++)
        {
            allDoorObj[i].SetActive(!StaticVariables.isGameOver);
        }
        for (int i = 0; i < woodenDoorObj.Length; i++)
        {
            woodenDoorObj[i].SetActive(StaticVariables.isGameOver);
        }
    }

    public void InitScene()
    {
        StaticVariables.isGameOver = false;
        StaticVariables.canShowQuizforGreen = false;
        StaticVariables.canShowQuizforRed = false;
        StaticVariables.canShowDoorLobby = false;
        PlayerPrefs.SetInt("audioStatus_" + 0, 0);
        PlayerPrefs.SetInt("audioStatus_" + 1, 0);
        CheckandEnableScreen();
    }

    [SerializeField] GameObject directionPopup;
    void EnableDirectionPopup()
    {
        directionPopup?.SetActive(true);
    }

    private void OnEnable()
    {
        //SceneDataHandlerAndGameSave handler = SceneDataHandlerAndGameSave.Instance;
        //YellowDoorButton.onClick.RemoveAllListeners();
        //YellowDoorButton.onClick.AddListener(() => handler.LoadGameLevelByChapter(DoorColor.Yellow, 0, 0));
        //GreenDoorButton.onClick.RemoveAllListeners();
        //GreenDoorButton.onClick.AddListener(() => handler.LoadGameLevelByChapter(DoorColor.Green, 0, 0));
    }
    [SerializeField] GameObject limboIntroObj;
    public void OnWoodenDoorClick()
    {
        limboIntroObj.SetActive(StaticVariables.unlockedYellowDoorGames == 0);
        SetLock(StaticVariables.unlockedYellowDoorGames == 0);
    }
    public void OnYellowDoorClick()
    {
        GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.DoorEnter, door: "Yellow");
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, StaticVariables.unlockedYellowDoorGames);
    }
    [SerializeField] TextMeshProUGUI Text_Warning;
    public void OnGreenDoorClick()
    {
        CancelInvoke(nameof(DisableWarn));
        if (StaticVariables.GreenDoorUnlocked == 1)
        {
            GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.DoorEnter, door: "Green");
            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, StaticVariables.unlockedGreenDoorGames);
        }
        else
        {
            Text_Warning.text = "Complete the games in the yellow door to proceed!";
            Invoke(nameof(DisableWarn), 2f);
            Debug.Log("---- Clear All Yellow Door Games");
        }
    }

    public void OnRedDoorClick()
    {
        CancelInvoke(nameof(DisableWarn));

        if (StaticVariables.RedDoorUnlocked == 1)
        {
            GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.DoorEnter, door: "Red");
            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Red, 0, 0);
        }
        else
        {
            Text_Warning.text = "Complete the games in the Green door to proceed!";
            Invoke(nameof(DisableWarn), 2f);
            Debug.Log("---- Clear All Green Door Games");
        }
    }

    private void DisableWarn()
    {
        Text_Warning.text = "";
    }
    public void SetupSelectLevelPanel()
    {
        SplashPanel.SetActive(false);
        LevelSelectPanel.SetActive(true);
    }

    public void SetLock(bool status)
    {
        lockObj.SetActive(status);
        yellowDoorAnim.enabled = !status;
    }
    [Header("========= Black Door =============")]
    [SerializeField] GameObject blackDoorPivot;

    public void BlackDoorOpen()
    {
        //iTween.RotateTo()
    }
}
