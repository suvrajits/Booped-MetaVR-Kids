using UnityEngine;
using UnityEngine.SceneManagement;

public class PipeStartButtonScript : MonoBehaviour
{
    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("VR_PipeGame");
    }
}
