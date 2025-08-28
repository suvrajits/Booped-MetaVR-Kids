using UnityEngine;

public class BGMCtrl : MonoBehaviour
{
    public static BGMCtrl instance;
    [SerializeField] AudioSource bgm;

    private void OnEnable()
    {
        if (instance == null)
            instance = this;
    }

    public void Play_BGM(bool status)
    {
        if (status)
        {
            if(bgm)
            {
                if (bgm.isPlaying == false)
                    bgm.Play();
            }
        }
        else
        {
            if (bgm)
            {
                bgm.Stop();
            }
        }
            
    }
}
