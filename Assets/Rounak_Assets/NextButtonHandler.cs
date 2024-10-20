using com.GoliveGames.common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextButtonHandler : MonoBehaviour
{
    [SerializeField] private DoorColor doorColor;
    [SerializeField] private int chapterNo;
    [SerializeField] private int levelNo;
    [SerializeField] private Button nextButton;

    private void Start()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(OnNextButtonClick);
        }
    }

    private void OnNextButtonClick()
    {
        if (SceneDataHandlerAndGameSave.Instance != null)
        {
            SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(doorColor, chapterNo, levelNo);
        }
    }
}
