using UnityEngine;

public class ClosePanel : MonoBehaviour
{
    public GameObject panel;
    public GameObject[] gameObjectsToCheck;
    public GameObject gamePlayObj;
    public void CloseObject()
    {
        StaticVariables.canStopTimer = false;
        StaticVariables.m_GameState = StaticVariables.e_GameState.GamePlay;
        if (panel != null)
        {
            panel.SetActive(false);
            if(gamePlayObj)
                gamePlayObj.SetActive(true);
        }
        else
        {
            Debug.LogError("panel not assigned");
        }

        if (gameObjectsToCheck != null && gameObjectsToCheck.Length > 0)
        {
            foreach (var obj in gameObjectsToCheck)
            {
                if (obj != null && obj.activeSelf)
                {
                    obj.SetActive(false);
                }
            }
        }
        else
        {
            Debug.LogWarning("no panels in array");
        }
    }
}
