using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneMonkeyBar : MonoBehaviour
{
    public void OnStartButtonClick()
    {
        StaticVariables.canShowQuizforGreen = false;
        SceneManager.LoadScene("VR_MonkeyBarGame");
    }
}
