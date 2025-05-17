using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using com.GoliveGames.common;

public class GameControllerScript : MonoBehaviour
{
    public const int columns = 4;
    public const int rows = 4;
    public const float Xspace = 160f;
    public const float Yspace = 160f;

    [SerializeField] private CanvasImageScript startObject;
    [SerializeField] private Sprite[] images;
    [SerializeField] private Sprite imageUnknown;

    private const int MaxAttempts = 10;

    private List<CanvasImageScript> allImages = new List<CanvasImageScript>();
    private List<CanvasImageScript> matchedImages = new List<CanvasImageScript>();

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text attemptsText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private RectTransform fireTarget;
    [SerializeField] private Button sendToFireButton;
    public GameObject nextButton;
    public GameObject restartButton;

    private CanvasImageScript firstOpen;
    private CanvasImageScript secondOpen;

    private int score = 0;
    private int attempts = 0;

    private int[] Randomiser(int[] locations)
    {
        int[] array = locations.Clone() as int[];
        for (int i = 0; i < array.Length; i++)
        {
            int temp = array[i];
            int j = Random.Range(i, array.Length);
            array[i] = array[j];
            array[j] = temp;
        }
        return array;
    }

    private void Start()
    {
        CheckFail.ResetLFCount();

        StaticVariables.canStopTimer = true;
        sendToFireButton.gameObject.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        BGMCtrl.instance?.Play_BGM(true);

        int[] locations = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7 };
        locations = Randomiser(locations);

        float offsetX = (columns - 1) * Xspace / 2;
        float offsetY = (rows - 1) * Yspace / 2;

        for (int i = 0; i < columns; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                CanvasImageScript gameImage;
                if (i == 0 && j == 0)
                {
                    gameImage = startObject;
                }
                else
                {
                    gameImage = Instantiate(startObject, startObject.transform.parent);
                }

                int index = j * columns + i;
                int id = locations[index];
                gameImage.ChangeSprite(id, images[id]);

                float positionX = (Xspace * i) - offsetX;
                float positionY = (Yspace * j) - offsetY;

                gameImage.GetComponent<RectTransform>().anchoredPosition = new Vector3(positionX, positionY, 0);
                gameImage.gameController = this;
                gameImage.fireTarget = fireTarget;

                allImages.Add(gameImage);
            }
        }

        foreach (var image in allImages)
        {
            image.SetToUnknownState();
        }

        sendToFireButton.onClick.AddListener(MoveMatchedImagesToFire);
    }

    public bool canOpen
    {
        get { return secondOpen == null; }
    }

    public void imageOpened(CanvasImageScript image)
    {
        if (firstOpen == null)
        {
            firstOpen = image;
        }
        else
        {
            secondOpen = image;
            StartCoroutine(CheckGuessed());
        }
    }

    private IEnumerator CheckGuessed()
    {
        foreach (var img in allImages)
        {
            img.GetComponent<Button>().interactable = false;
        }

        yield return new WaitForSeconds(0.5f);

        if (firstOpen.spriteId == secondOpen.spriteId)
        {
            score++;
            scoreText.text = "MATCHED: " + score;

            matchedImages.Add(firstOpen);
            matchedImages.Add(secondOpen);

            allImages.Remove(firstOpen);
            allImages.Remove(secondOpen);

            sendToFireButton.gameObject.SetActive(true);

            if (allImages.Count == 0)
            {
                if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
                {
                    StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                    MoveMatchedImagesToFire();
                    yield return new WaitForSeconds(1.5f);
                    StaticVariables.GreenDoorUnlocked = 1;
                    //PlayerProgressionHelper.instance.UpdateProgression(1, 0,Dummy);
                    winPanel.SetActive(true);
                    StarRating.instance.UpdateStars(80, 100);
                    //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "MemoryGame");
                    nextButton.SetActive(true);
                }
            }
        }
        else
        {
            firstOpen.Close();
            secondOpen.Close();

            attempts++;
            attemptsText.text = "ATTEMPTS: " + attempts;

            foreach (var img in allImages)
            {
                img.GetComponent<Button>().interactable = true;
            }
        }

        firstOpen = null;
        secondOpen = null;

        if (attempts >= MaxAttempts && allImages.Count > 0)
        {
            if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
            {
                StaticVariables.m_GameState = StaticVariables.e_GameState.LF;
                losePanel.SetActive(true);
                restartButton.SetActive(true);
                CheckFail.CheckLF(OnRetryBtnListner, SceneManager.GetActiveScene().name);
            }
        }
    }
    void Dummy()
    {

    }
    void LoadNetScene()
    {
        SceneDataHandlerAndGameSave.Instance.LoadGameLevelByChapter(DoorColor.Yellow, 0, 9);
    }
    void OnRetryBtnListner()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "MemoryGame");
        Button retryButton = restartButton.GetComponent<Button>();
        retryButton.onClick = new Button.ButtonClickedEvent();
        retryButton.onClick.RemoveAllListeners();
        retryButton.onClick.AddListener(() =>
        {
            StaticVariables.unlockedYellowDoorGames = 9;
            PlayerProgressionHelper.instance.UpdateProgression(0, 9, LoadNetScene);

        });
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToggleHint()
    {
        hintText.gameObject.SetActive(!hintText.gameObject.activeSelf);
    }

    public void MoveMatchedImagesToFire()
    {
        StartCoroutine(MoveMatchedImages());
    }
    public AudioSource fireAudio;
    private IEnumerator MoveMatchedImages()
    {
        foreach (var img in matchedImages)
        {
            img.MoveToFire();
        }

        matchedImages.Clear();
        sendToFireButton.gameObject.SetActive(false);
        fireAudio.Play();
        yield return new WaitForSeconds(1.5f); 

        foreach (var img in allImages)
        {
            img.GetComponent<Button>().interactable = true;
        }
    }

    public void OnEnable()
    {
        //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameStart, door: "Yellow", gameName: "MemoryGame");

        Button nextButtonComponent = nextButton.GetComponent<Button>();
        if (nextButtonComponent != null)
        {
            //StaticVariables.canShowQuizforGreen = true;
            nextButtonComponent.onClick.AddListener(() =>
            {
                StaticVariables.unlockedYellowDoorGames = 9;
                PlayerProgressionHelper.instance.UpdateProgression(0, 9, LoadNetScene);
                //PlayerProgressionHelper.instance.UpdateProgression(1, 0, Dummy);
            }
            );;
        }
        else
        {
            Debug.LogError("nextButton does not have a Button component attached.");
        }

        Button restartButtonComponent = restartButton.GetComponent<Button>();
        if (restartButtonComponent != null)
        {
            restartButtonComponent.onClick.AddListener(RestartGame);
        }
        else
        {
            Debug.LogError("restartButton does not have a Button component attached.");
        }
    }
}
