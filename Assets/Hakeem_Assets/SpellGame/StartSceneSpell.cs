using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneSpell : MonoBehaviour
{
    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("VR_MerryGoRoundGame");
    }

}
