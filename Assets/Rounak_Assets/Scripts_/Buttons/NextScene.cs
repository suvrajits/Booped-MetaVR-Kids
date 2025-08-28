using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextScene : MonoBehaviour
{
    public Button nextButton;
    void Start()
    {

    }

    private void OnEnable()
    {
        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 6;
            PlayerProgressionHelper.instance.UpdateProgression(0, 6, LoadNextScene);
        }
        );
    }
    void LoadNextScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 6);
    }
}
