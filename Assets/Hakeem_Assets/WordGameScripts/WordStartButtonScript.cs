using UnityEngine;
using UnityEngine.SceneManagement;

public class WordStartButtonScript : MonoBehaviour
{

    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("VR_WordGame");
    }

}
