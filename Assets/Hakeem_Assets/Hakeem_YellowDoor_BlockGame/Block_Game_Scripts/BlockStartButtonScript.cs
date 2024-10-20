using UnityEngine;
using UnityEngine.SceneManagement;

public class BlockStartButtonScript : MonoBehaviour
{
    public void OnStartButtonClick()
    {
#if UNITY_IOS
        SceneManager.LoadScene("BlockGame");
#else
        SceneManager.LoadScene("VR_BlockGame");
#endif
    }
}
