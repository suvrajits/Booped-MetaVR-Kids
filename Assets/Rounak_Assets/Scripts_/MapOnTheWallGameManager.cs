using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapOnTheWallGameManager : MonoBehaviour
{

    public Button nextButton;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnEnable()
    {
        nextButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 4;
            PlayerProgressionHelper.instance.UpdateProgression(0, 4);

            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 4);
        }
        );
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
