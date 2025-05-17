using UnityEngine;
using UnityEngine.UI;
using com.GoliveGames.common;

public class Finish : MonoBehaviour
{
    public GameObject winPanel,gamePlayObj; 
    public Image winImage;
  
    public Button nextButton;

    private void Start()
    {
        winPanel.SetActive(false);
        nextButton.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            CompleteLevel();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("---- Finish");
            CompleteLevel();
        }
    }
    private void CompleteLevel()
    {
        if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
        {
            StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
            //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "BlockGame");

            winPanel.SetActive(true);
            if (gamePlayObj)
                gamePlayObj.SetActive(false);
            StarRating.instance.UpdateStars(TimerController.instance.currentTime, TimerController.instance.totalTime);
            //Time.timeScale = 0;
            nextButton.gameObject.SetActive(true);
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
    }

    private void OnNextButtonClicked()
    {
        Time.timeScale = 1;
#if UNITY_IOS || UNITY_ANDROID
        StaticVariables.unlockedYellowDoorGames = 10;
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 10);
        PlayerProgressionHelper.instance.UpdateProgression(0, 10,LoadNextSceneIOS);
#else
        StaticVariables.unlockedYellowDoorGames = 3;
        PlayerProgressionHelper.instance.UpdateProgression(0, 3,LoadNextScene);

#endif
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 3);
    }
    void LoadNextSceneIOS()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 10);
    }
    public void ResetWinState()
    {
        winPanel.SetActive(false);
        nextButton.gameObject.SetActive(false);
    }
}
