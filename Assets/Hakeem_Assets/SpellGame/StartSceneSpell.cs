using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneSpell : MonoBehaviour
{
    private void Start()
    {
        BGMCtrl.instance?.Play_BGM(true);
    }
    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("VR_MerryGoRoundGame");
    }

}
