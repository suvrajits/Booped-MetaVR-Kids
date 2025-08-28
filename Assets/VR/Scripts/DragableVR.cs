using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // For XR Ray Interactor
using UnityEngine.EventSystems;
using System.Linq;
using UnityEngine.UI;

public class DraggableVR : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform targetObject; // The target to snap to
    public float snappingDistance = 50.0f;
    public GameObject winPanel;
    private static bool isGameWon = false;
    public GameTimer gameTimer;
    private Canvas canvas;
    private RectTransform rectTransform;

    private XRRayInteractor rayInteractor; // Reference to the ray interactor
    Vector3 startPos;
    [SerializeField] Image stateImage;
    GameObject textObj;
    Color orgColor;
    private void Start()
    {
        orgColor = GetComponent<Image>().color;
        stateImage = GetComponent<Image>();
        textObj = transform.GetChild(0).transform.gameObject;
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
        stateImage.color = new Color(orgColor.r,orgColor.g,orgColor.b,0);
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        startPos = transform.localPosition;
        // Find the XRRayInteractor on the controller (assign in the Inspector or dynamically)
        rayInteractor = FindObjectOfType<XRRayInteractor>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isGameWon) return;

        // Start dragging the UI element (if using Ray Interactor)
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isGameWon) return;
        // Move the UI element based on ray interaction
        Vector3 worldPos;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out worldPos))
        {
            rectTransform.position = worldPos;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isGameWon) return;

        // Check snapping condition
        float distanceToTarget = Vector3.Distance(rectTransform.position, targetObject.position);

        if (distanceToTarget <= snappingDistance)
        {
            rectTransform.position = targetObject.position;
            stateImage.color = orgColor;
            textObj.SetActive(false);
            gameTimer.correctAnsAudio.Play();
            gameTimer.UpdateScore();
        }
        else
        {
            rectTransform.localPosition = startPos; // Reset to start position
            textObj.SetActive(true);
            stateImage.color = new Color(orgColor.r, orgColor.g, orgColor.b, 0);
            gameTimer.correctAnsAudio.Stop();
        }

        CheckForWinCondition();
    }

    private void CheckForWinCondition()
    {
        DraggableVR[] allDraggables = FindObjectsOfType<DraggableVR>();
        bool allSnapped = allDraggables.All(d => Vector3.Distance(d.rectTransform.position, d.targetObject.position) <= d.snappingDistance);

        if (allSnapped)
        {
            Debug.Log("---- all Snapped");
            isGameWon = true;
            if (winPanel != null)
            {
                if(StaticVariables.m_GameState==StaticVariables.e_GameState.GamePlay)
                {
                    StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                    //GameAnalyticsCtrl.instance?.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "MapOnTheWall");

                    gameTimer.StopTimer();
                    winPanel.SetActive(true);
                    GameTimer.instance.UpdateStars();
                }
            }
        }
    }
}
