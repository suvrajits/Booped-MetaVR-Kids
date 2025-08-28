using UnityEngine;
using UnityEngine.SceneManagement;

public class BlockStartButtonScript : MonoBehaviour
{
    private void Start()
    {
        BGMCtrl.instance.Play_BGM(true);
    }
    public void OnStartButtonClick()
    {
#if UNITY_IOS || UNITY_ANDROID
        SceneManager.LoadScene("BlockGame");
#else
        SceneManager.LoadScene("VR_BlockGame");
#endif
    }
}
