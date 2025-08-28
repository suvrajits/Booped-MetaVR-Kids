using com.GoliveGames.common;
using UnityEngine;
using UnityEngine.UI;

public class MapOnTheWallGameManager : MonoBehaviour
{
    public Button nextButton;

    private void OnEnable()
    {
        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 4;
            PlayerProgressionHelper.instance.UpdateProgression(0, 4, LoadNextScene);
        }
        );
    }

    void LoadNextScene()
    {
            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 4);
    }
}
