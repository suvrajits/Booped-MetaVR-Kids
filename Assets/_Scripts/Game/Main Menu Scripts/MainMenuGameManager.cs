using com.GoliveGames.common;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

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
    [SerializeField] GameObject loadingObj;
    [SerializeField] GameObject loginPage, gameEnterPage;
    [SerializeField] LoginAPIHelper loginAPIHelper;
    [SerializeField] GameObject apiBufferObj;
    [SerializeField] GameObject apiResponseObj;
    [SerializeField] TextMeshProUGUI apiResponseTxt;

 
    public void SetAPIBufferObj(bool status)
    {
        apiBufferObj.SetActive(status);
    }
    public void EnableApiResponse(string msg)
    {
        apiResponseObj.SetActive(true);
        apiResponseTxt.text = msg;
        Invoke(nameof(DisableApiResponse), 1f);
    }

    void DisableApiResponse()
    {
        apiResponseObj.SetActive(false);
    }
    private void Start()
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

        if(InternetChecker.IsInternetAvailable())
        {
            if (StaticVariables.userName == string.Empty)
            {
                EnableLoginPage();
            }
            else if (StaticVariables.canShowDoorLobby)
            {
                doorLobby?.SetActive(true);
                EnableDoorScreen();
                loginPage.SetActive(false);
                StaticVariables.canShowDoorLobby = false;
                CallAPItogetProgress();
            }
            else
            {
                CallAPItogetProgress();
            }
        }
        else
        {
            EnableLoginPage();
        }
    }

    public void CallAPItogetProgress()
    {
        SetAPIBufferObj(true);
        Debug.LogError("----PW : " + StaticVariables.userPW);
        loginAPIHelper.Login(StaticVariables.userMail, StaticVariables.userPW);
    }

    public void EnableLoginPage()
    {
        if (isGameOver)
            return;
        Debug.Log("---- EnableLoginPage");
        //forestEnvi.SetActive(true);
        loginPage.SetActive(true);
        gameEnterPage.SetActive(false);
    }
    bool isGameOver;
    public ServerPlayerProgress playerProgress;
    void CheckGameProgress()
    {
        playerProgress = apiResponse.player_progress;
        int door_id = playerProgress.door_id;
        int game_id = playerProgress.game_id;
        isGameOver = (door_id == 2 && game_id == 2)|| (door_id == 3 && game_id == 0);
        //if (authManager.GoogleAuth.SavedAuth == null)
        //{
        //    EnableLoginPage();
        //}
        //else
    
        {
            EnableDoorScreen();
            loginPage.SetActive(false);
            gameEnterPage.SetActive(true);

            if (isGameOver) // Full GameOver
            {
             
                doorLobby?.SetActive(true);
            }
            else
            {
                bool status = (door_id == 1 && game_id == 0) || (door_id == 2 && game_id == 0);
                forestEnvi?.SetActive(!status);
                Debug.Log("---- forest Envi = " + !status);
                lockObj?.SetActive(!status);
                doorLobby?.SetActive(status);
                if (!StaticVariables.canShowQuizforRed)
                    limboIntro_GreenDoor.SetActive(status);
                loginPage.SetActive(false);
                if (door_id == 1 && game_id == 0) // Green Door unlock Showing Quiz
                {
                    if (StaticVariables.canShowQuizforGreen)
                        quizCanvasGreen.SetActive(true);

                    doorLobby?.SetActive(true);
                    lockObj?.SetActive(false);
                    quizCanvasRed.SetActive(false);
                }
                else if (door_id == 2 && game_id == 0) // Red Door unlock Showing Quiz
                {
                    //if(StaticVariables.canShowQuizforRed)
                    {
                        quizCanvasGreen.SetActive(false);
                        limboIntro_GreenDoor.SetActive(false);
                        doorLobby?.SetActive(true);
                        lockObj?.SetActive(false);
                        quizCanvasRed.SetActive(true);
                    }
                    //else
                    //{
                    //    forestEnvi.SetActive(false);
                    //    loadingObj.SetActive(true);
                    //    LoadGameBasedOnServerResponse();
                    //}
                }
                else
                {
                    bool isInit = door_id == 0 && game_id == 0;
                    if (!isInit)
                    {
                        forestEnvi.SetActive(false);
                        SetAPIBufferObj(true);
                        loadingObj.SetActive(true);
                        LoadGameBasedOnServerResponse();
                    }
                    else
                    {
                        if (StaticVariables.isYellowGameStarted == 1)
                        {
                            forestEnvi.SetActive(false);
                            SetAPIBufferObj(true);
                            loadingObj.SetActive(true);
                            LoadGameBasedOnServerResponse();
                        }
                    }
                }
            }
        }
    }

    void CheckandEnableScreen()
    {
        EnableDoorScreen();
        if (StaticVariables.isGameOver)
        {
            doorLobby?.SetActive(true);
            //EnableDoorScreen();
        }
        else
        {
            if (StaticVariables.GreenDoorUnlocked == 1 && StaticVariables.canShowQuizforGreen)
            {
                doorLobby?.SetActive(true);
                lockObj?.SetActive(false);
                quizCanvasGreen.SetActive(true);
                quizCanvasRed.SetActive(false);
            }
            if (StaticVariables.RedDoorUnlocked == 1 && StaticVariables.canShowQuizforRed)
            {
                quizCanvasGreen.SetActive(false);
                limboIntro_GreenDoor.SetActive(false);
                doorLobby?.SetActive(true);
                lockObj?.SetActive(false);
                quizCanvasRed.SetActive(true);
            }
            else
            {
                if ((StaticVariables.GreenDoorUnlocked == 1 && !StaticVariables.canShowQuizforGreen) &&
                    StaticVariables.RedDoorUnlocked != 1)
                {
                    // Direct Load Unlocked Green Door Game
                    loadingObj.SetActive(true);
                    Debug.Log("---- Direct Load Green Game = " + StaticVariables.unlockedGreenDoorGames);
                    SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Green, 0, StaticVariables.unlockedGreenDoorGames);
                }
                else if (StaticVariables.RedDoorUnlocked == 1 && !StaticVariables.canShowQuizforRed)
                {
                    loadingObj.SetActive(true);
                    // Direct Load Unlocked Red Door Game
                    SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Red, 0, 0);
                }
                else
                {
                    //EnableDoorScreen();
                    if (StaticVariables.isFirstTime == 0) // for the first time
                    {
                        //if (authManager.GoogleAuth.SavedAuth == null)
                        //{
                        //    loginPage.SetActive(true);
                        //    gameEnterPage.SetActive(false);
                        //}
                        //else
                        //{
                        //    loginPage.SetActive(false);
                        //    gameEnterPage.SetActive(true);
                        //}

                        forestEnvi?.SetActive(!StaticVariables.canShowDoorLobby);
                        lockObj?.SetActive(!StaticVariables.canShowDoorLobby);
                        doorLobby?.SetActive(StaticVariables.canShowDoorLobby);
                        limboIntro_GreenDoor.SetActive(StaticVariables.canShowDoorLobby);
                    }
                    else if (StaticVariables.isFirstTime == 1) /// It is Not First Time
                    {
                        if (!StaticVariables.canShowQuizforGreen && !StaticVariables.canShowQuizforRed)
                        {
                            loadingObj.SetActive(true);
                            LoadGameBasedOnServerResponse();
                            //SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(
                            //    DoorColor.Yellow, 0, StaticVariables.unlockedYellowDoorGames
                            //    );

                        }
                    }
                }
            }
        }

        #region Old_Code
        /*if (StaticVariables.isGameOver)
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
        }*/
        #endregion
    }
    PlayerData apiResponse;
    public void UpdateAPIResponse(PlayerData apiResponse)
    {
        this.apiResponse = apiResponse;

        Debug.Log("#### Got Response from Server = " + apiResponse.player_progress.door_id +
            " && " + apiResponse.player_progress.game_id);

        CheckGameProgress();

    }
    private DoorColor GetDoorColor(int doorId)
    {
        return doorId switch
        {
            0 => DoorColor.Yellow,
            1 => DoorColor.Green,
            2 => DoorColor.Red,
            3 => DoorColor.Black,
            _ => throw new ArgumentException($"Invalid door_id: {doorId}")
        };
    }
    public void LoadGameBasedOnServerResponse()
    {
        SetAPIBufferObj(false);
        ServerPlayerProgress progress = this.apiResponse.player_progress;
        Debug.Log("---- ServerPlayerProgress DoorID = " + progress.door_id + " && GameID = " + progress.game_id);
        DoorColor doorColor = GetDoorColor(progress.door_id);
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(
           doorColor, 0, progress.game_id
           );

    }

    void EnableDoorScreen()
    {
        
        for (int i = 0; i < allDoorObj.Length; i++)
        {
            allDoorObj[i].SetActive(!isGameOver);
        }
        for (int i = 0; i < woodenDoorObj.Length; i++)
        {
            woodenDoorObj[i].SetActive(isGameOver);
        }
        if (isGameOver)
            StaticVariables.EnableBookBtn = 0;
    }

    public void InitScene()
    {
        StaticVariables.isGameOver = false;
        StaticVariables.EnableBookBtn = 0;
        StaticVariables.canShowQuizforGreen = false;
        StaticVariables.canShowQuizforRed = false;
        StaticVariables.canShowDoorLobby = false;
        PlayerPrefs.SetInt("audioStatus_" + 0, 0);
        PlayerPrefs.SetInt("audioStatus_" + 1, 0);
        PlayerProgressionHelper.instance.UpdateProgression(0, 0, ShowGameStartDoor);
        apiResponse.player_progress.door_id = 0;
        apiResponse.player_progress.game_id = 0;
        //PlayerPrefs.DeleteAll();
        //CheckandEnableScreen();
        //CallAPItogetProgress();
        //ShowGameStartDoor();
    }



    void ShowGameStartDoor()
    {
        forestEnvi.SetActive(true);
        doorLobby.SetActive(false);
        for (int i = 0; i < woodenDoorObj.Length; i++)
        {
            woodenDoorObj[i].SetActive(false);
        }
        for (int i = 0; i < allDoorObj.Length; i++)
        {
            allDoorObj[i].SetActive(true);
        }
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
    
    void OnWoodenDoorClick()
    {
        //limboIntroObj.SetActive(StaticVariables.unlockedYellowDoorGames == 0);
        //SetLock(StaticVariables.unlockedYellowDoorGames == 0);
        //Debug.LogError("apiResponse" + apiResponse.player_progress.door_id + " && " + apiResponse.player_progress.game_id);
        limboIntroObj.SetActive(apiResponse.player_progress.door_id == 0 && apiResponse.player_progress.game_id == 0);
        SetLock(apiResponse.player_progress.door_id == 0 && apiResponse.player_progress.game_id == 0);
    }
    public void OnYellowDoorClick()
    {
        PlayDoorOpenSound();
        GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.DoorEnter, door: "Yellow");
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, StaticVariables.unlockedYellowDoorGames);
    }
    [SerializeField] TextMeshProUGUI Text_Warning;
    public void OnGreenDoorClick()
    {
        CancelInvoke(nameof(DisableWarn));
        if (StaticVariables.GreenDoorUnlocked == 1)
        {
            PlayDoorOpenSound();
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
            PlayDoorOpenSound();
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
    [SerializeField] Animator blackDoorAnim;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip growling, doorOpen;
    void PlayScarySound()
    {
        Debug.Log("---- Scary Sound");
        audioSource.clip = growling;
        audioSource.Play();
    }
    Color color;
    [SerializeField] LimboIntro limboIntro;
    public IEnumerator OpenBlackDoor()
    {
        yield return new WaitForSeconds(0);
        color = lockObj.GetComponent<Image>().color;
        lockObj.GetComponent<Image>().color = new Color(color.r, color.g, color.b, 0);
        blackDoorAnim.SetBool("DoorOpen", true);
        blackDoorAnim.SetBool("DoorClose", false);
        PlayDoorOpenSound();
        yield return new WaitForSeconds(1.5f);
        PlayScarySound();
        yield return new WaitForSeconds(2.5f);
        CloseBlackDoor();
        yield return new WaitForSeconds(1);
        lockObj.GetComponent<Image>().color = color;
        yield return new WaitForSeconds(1);
        limboIntro.OnCloseCLick();
    }
    public void PlayDoorOpenSound()
    {
        audioSource.clip = doorOpen;
        audioSource.Play();
    }
    void CloseBlackDoor()
    {
        blackDoorAnim.SetBool("DoorOpen", false);
        blackDoorAnim.SetBool("DoorClose", true);
        audioSource.clip = doorOpen;
        audioSource.Play();
    }
}
