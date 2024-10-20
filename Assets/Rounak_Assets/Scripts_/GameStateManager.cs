using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum gameState
{
    Playing,
    Paused,
    GameOver
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public gameState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetState(gameState.Playing); 
    }

    public void SetState(gameState state)
    {
        CurrentState = state;

        switch (CurrentState)
        {
            case gameState.Playing:
                Time.timeScale = 1f; 
                break;
            case gameState.Paused:
                Time.timeScale = 0f; 
                break;
            case gameState.GameOver:
                //Time.timeScale = 0f; 
                break;
        }

        Debug.Log("Current game state: " + CurrentState);
    }

    public void PauseGame()
    {
        SetState(gameState.Paused);
    }

    public void ResumeGame()
    {
        SetState(gameState.Playing);
    }

    public void EndGame()
    {
        SetState(gameState.GameOver);
    }
}

