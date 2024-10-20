using UnityEngine;
using UnityEngine.SceneManagement;

public class MemoryStartButtonScript : MonoBehaviour
{
    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("VR_MemoryGame");
    }
}
