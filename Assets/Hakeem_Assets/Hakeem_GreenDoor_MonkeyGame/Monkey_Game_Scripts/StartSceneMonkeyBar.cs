using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneMonkeyBar : MonoBehaviour
{
    private void Start()
    {
        BGMCtrl.instance?.Play_BGM(true);
    }
    public void OnStartButtonClick()
    {
        StaticVariables.canShowQuizforGreen = false;
        SceneManager.LoadScene("VR_MonkeyBarGame");
    }
}
