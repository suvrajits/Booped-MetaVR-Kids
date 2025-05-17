using com.GoliveGames.common;
using UnityEngine;
using UnityEngine.UI;
public class GameManagers : MonoBehaviour
{
    public GameObject WinText;
    public GameObject NextButton;
    public PipeScript[] pipes;
    public Button Button;
    public PipeTimerManager timerManager;
    int totalPipes = 10;
    int correctedPipes = 0;
    bool gameWon = false;
    [SerializeField] GameObject waterEffect;
    private void Start()
    {
        totalPipes = pipes.Length;
        correctedPipes = 0;
        BGMCtrl.instance?.Play_BGM(true);

        //foreach (var pipe in pipes)
        //{
        //    pipe.CheckPlacement();
        //}
        Debug.Log("Total initial corrected pipes: " + correctedPipes);
    }

    public void correctMove()
    {
        correctedPipes++;
        Debug.Log("---- Correct Move. Corrected pipes: " + correctedPipes);

        if (correctedPipes == totalPipes)
        {
            if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
            {
                StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                gameWon = true;
                Debug.Log("You win!");
                WinText.SetActive(true);
                timerManager.UpdateStars();
                waterEffect.SetActive(true);
                NextButton.SetActive(true);
                StopGame(gameWon);
                //GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "PipeGame");

            }
        }
    }

    public void wrongMove()
    {
        correctedPipes--;
        Debug.Log("---- Wrong Move. Corrected pipes: " + correctedPipes);
    }

    public void SetTotalPipes(int total)
    {
        totalPipes = total;
    }

    public void StopGame(bool gameWon)
    {
        Debug.Log("StopGame method called. Game won: " + gameWon);
        foreach (var pipe in pipes)
        {
            pipe.SetGameActive(false);
        }
        timerManager.StopTimer();
    }

    private void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "PipeGame");
        CheckFail.ResetLFCount();

        Button.onClick.AddListener(() => 
        {
            StaticVariables.unlockedYellowDoorGames = 7;
            PlayerProgressionHelper.instance.UpdateProgression(0, 7,LoadNextScene);
        }
        );
    }

    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 7);
    }
}
