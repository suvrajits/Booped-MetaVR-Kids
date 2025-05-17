using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Linq;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector]
    public Vector3 startPosition;
    private Transform parentToReturnTo = null;

    public Transform targetObject;
    public float snappingDistance = 50.0f;
    public GameObject winPanel;
    private static bool isGameWon = false;
    public GameTimer gameTimer;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isGameWon) return;

        startPosition = this.transform.position;
        parentToReturnTo = this.transform.parent;
        this.transform.SetParent(this.transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isGameWon) return;

        this.transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isGameWon) return;

        this.transform.SetParent(parentToReturnTo);

        float distanceToTarget = Vector3.Distance(this.transform.position, targetObject.position);

        if (distanceToTarget <= snappingDistance)
        {
            this.transform.position = targetObject.position;
        }
        else
        {
            this.transform.position = startPosition;
        }

        CheckForWinCondition();
    }

    private void CheckForWinCondition()
    {
        Draggable[] allDraggables = FindObjectsOfType<Draggable>();
        bool allSnapped = allDraggables.All(d => Vector3.Distance(d.transform.position, d.targetObject.position) <= d.snappingDistance);

        if (allSnapped)
        {
            Debug.Log("---- all Snapped");
            isGameWon = true;
            if (winPanel != null)
            {
                if (StaticVariables.m_GameState == StaticVariables.e_GameState.GamePlay)
                {
                    StaticVariables.m_GameState = StaticVariables.e_GameState.LC;
                    //GameAnalyticsCtrl.instance.LogEvent(GameAnalyticsCtrl.e_EventType.GameEnd, door: "Yellow", gameName: "MapOnTheWall");

                    gameTimer.StopTimer();
                    winPanel.SetActive(true);
                    GameTimer.instance.UpdateStars();
                }
            }
        }
    }
}
