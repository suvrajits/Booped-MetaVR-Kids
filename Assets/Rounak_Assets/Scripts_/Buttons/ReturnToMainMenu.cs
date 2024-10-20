using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainMenu : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    public string panelName = "MainMenuPanel";

    public void OnButtonClick()
    {
        SceneManager.LoadScene(mainMenuSceneName);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuSceneName)
        {
            GameObject panel = GameObject.Find(panelName);
            if (panel != null)
            {
                panel.SetActive(true);
            }
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
