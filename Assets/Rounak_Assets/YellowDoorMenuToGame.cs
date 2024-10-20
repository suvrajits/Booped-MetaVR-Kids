using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class YellowDoorMenuToGame : MonoBehaviour
{


   public Button nextButton;


  
    void Start()
    {
        
    }

    private void OnEnable()
    {
        nextButton.onClick.AddListener(() => SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 0));

    }

  
    void Update()
    {
        
    }
}
