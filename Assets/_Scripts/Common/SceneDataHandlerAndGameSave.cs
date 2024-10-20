using System.Collections.Generic;
using UnityEngine;
using com.GoliveGames.common;
using System.IO;
using Newtonsoft.Json;
using DG.Tweening;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class SceneDataHandlerAndGameSave : MonoBehaviour
{
    public static SceneDataHandlerAndGameSave Instance;

    public static string GameSaveDataLocation;

    [SerializeField] List<string> YellowDoorScenesList = new();
    [SerializeField] List<string> RedDoorScenesList = new();
    [SerializeField] List<string> GreenDoorScenesList = new();
    [SerializeField] List<string> BlackDoorScenesList = new();

    [SerializeField] string MainMenuScene = "StartSplashScreen";

    // List to handle above declared lists
    List<List<string>> AllScenesList = new();


    Tween sceneTween;
    List<string> VR_YellowDoorScenesList = new()
    {
        "VR_HouseRiddleGameplay",
        "VR_StartSceneBlock",
        "FinishingScreen",
        "VR_MapOnTheWall",
        "VR_HiddenObjectGameScene",
        "VR_StateCapitalGameScene",
        "VR_StartScenePipe",
        "VR_StartSceneMemory",
        "VR_MemoryGame",
        "VR_FinishingScene"
    };
    List<string> IOS_YellowDoorScenesList = new()
    {
        "IOS_HouseRiddleGameplay",
        "IOS_StartSceneBlock",
        "FinishingScreen",
        "IOS_MapOnTheWall",
        "IOS_HiddenObjectGameScene",
        "IOS_StateCapitalGameScene",
        "IOS_StartScenePipe",
        "IOS_StartSceneMemory",
        "IOS_MemoryGame",
        "IOS_FinishingScene"
    };
    private void OnEnable()
    {
        YellowDoorScenesList.Clear();
#if UNITY_IOS
        for (int i = 0; i < IOS_YellowDoorScenesList.Count; i++)
        {
            YellowDoorScenesList.Add(IOS_YellowDoorScenesList[i]);
        }
#else
        for (int i = 0; i < VR_YellowDoorScenesList.Count; i++)
        {
            YellowDoorScenesList.Add(VR_YellowDoorScenesList[i]);
        }
#endif
    }

    #region Pre_Requisites

    public static GameSaveData GetGameSaveData()
    {
        GameSaveData gameSaveData = JsonConvert.DeserializeObject<GameSaveData>(File.ReadAllText(GameSaveDataLocation));

        return gameSaveData;
    }

    public static void UpdateGameSaveData(GameSaveData gameSaveData)
    {
        GameSaveData data = GetGameSaveData();

        data = gameSaveData;

        File.WriteAllText(GameSaveDataLocation, JsonConvert.SerializeObject(data));
    }

    // Get door number by color
    public int GetDoorNoByColor(DoorColor doorColor)
    {
        int doorNo = 0;
        switch (doorColor)
        {
            case DoorColor.Yellow: doorNo = 0; break;

            case DoorColor.Red: doorNo = 1; break;

            case DoorColor.Green: doorNo = 2; break;

            case DoorColor.Black: doorNo = 3; break;
        }

        return doorNo;
    }

    public string GetDoorColorByNum(int num)
    {
        string name = "";

        switch (num)
        {
            case 0: name = "Yellow"; break;
            case 1: name = "Red"; break;
            case 2: name = "Green"; break;
            case 3: name = "Black"; break;
        }

        return name;
    }

    public void CreateNewGameData()
    {
        GameSaveData gData = new();
        gData.Doors = new();


        for (int i = 0; i < 4; i++)
        {
            gData.Doors.Add(new());
            gData.Doors[i].doorColor = GetDoorColorByNum(i);

            gData.Doors[i].chapterData = new();
            gData.Doors[i].chapterData.Add(new());

            foreach (CurrentGameChapter list in gData.Doors[i].chapterData)
            {
                list.gameLevels = new();
                list.gameLevels.Add(new());
            }
        }
        File.WriteAllText(GameSaveDataLocation, JsonConvert.SerializeObject(gData, Formatting.Indented));
    }


    #endregion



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

        DontDestroyOnLoad(this);

        #endregion


        #region Check and write game data at save location, if empty, create a new default data

        GameSaveDataLocation = Application.persistentDataPath + "/GameSaveData.txt";

        if (!File.Exists(GameSaveDataLocation))
            CreateNewGameData();

        #endregion
    }

    private void Start()
    {
        #region Lists management

        AllScenesList.Clear();

        AllScenesList.Add(YellowDoorScenesList);
        AllScenesList.Add(RedDoorScenesList);
        AllScenesList.Add(GreenDoorScenesList);
        AllScenesList.Add(BlackDoorScenesList);

        #endregion
    }


    /// <summary>
    /// Load level by chapter and door color directly. Note chapter number and level number start from 0
    /// </summary>
    /// <param name="doorColor"></param>
    /// <param name="chapterNo">Starts from 0</param>
    /// <param name="levelNo">Starts from 0</param>
    public void LoadGameLevelByChapter(DoorColor doorColor, int chapterNo, int levelNo)
    {
        string scene;
        int doorNo = GetDoorNoByColor(doorColor);

        CurrentDoorData dData = GetGameSaveData().Doors[GetDoorNoByColor(doorColor)];


        // levels to be added as per chapter number
        int chapterFactor = 0;

        for (int i = 0; i < chapterNo; i++)
        {
            chapterFactor += dData.chapterData[i].chapterLevelsCount;
        }

        scene = AllScenesList[GetDoorNoByColor(doorColor)][chapterFactor + levelNo];
        Debug.Log("---- Current SceneToLoad= " + scene);


        // Load scene from declared lists
        LoadSceneAsync(scene);
    }


    /// <summary>
    /// Loads the scene by providing scene name
    /// </summary>
    /// <param name="SceneName"></param>
    /// <param name="waitTime"></param>
    public async void LoadSceneAsync(string SceneName, int waitTime = 1)
    {
        Debug.Log(SceneName);
        Debug.Log(SceneManager.GetActiveScene().name);

        await Task.Delay(waitTime * 1000); // wait for waitTime seconds

        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene(SceneName);
        Debug.Log("Next button clicked, attempting to load next scene.");

    }


    [ContextMenu("MainMenu")]
    public async void LoadMainMenuSceneAsync()
    {
        Debug.Log(SceneManager.GetActiveScene().name);

        await Task.Delay(1 * 1000); // wait for 1 second

        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().name);

        // Async load Main Menu
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(MainMenuScene);
        while (!loadOperation.isDone)
        {
            await Task.Yield(); // Wait for the next frame
        }

        MainMenuGameManager.Instance.SetupSelectLevelPanel();

    }


    [ContextMenu("RUN")]
    void testings()
    {
        LoadGameLevelByChapter(DoorColor.Red, 0, 0);
    }



    #region Level progress management


    void CompleteLevel(DoorColor doorColor, int chapterNo, int levelNo)
    {
        GameSaveData gData = GetGameSaveData();


        gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo].gameLevels[levelNo].isComplete = true;

        if (gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo].gameLevels[levelNo + 1] != null)
            gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo].gameLevels[levelNo + 1].isUnlocked = true;


        else if (gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo + 1] != null)
        {
            gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo].isChapterComplete = true;

            gData.Doors[GetDoorNoByColor(doorColor)].chapterData[chapterNo + 1].gameLevels[0].isUnlocked = true;
        }
    }

    public void OnTestBtn()
    {
        SceneManager.LoadSceneAsync("VR_StartSceneMerryGoRound");
    }

    #endregion
}
