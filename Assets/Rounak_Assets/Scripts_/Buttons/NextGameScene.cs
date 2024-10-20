using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextGameScene : MonoBehaviour
{
    public Button NextButton;
    public int chapterNumber = 0; 

    void Start()
    {

    }

    private void OnEnable()
    {
        NextButton.onClick.AddListener(() => SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, chapterNumber));
    }

    void Update()
    {

    }
}

