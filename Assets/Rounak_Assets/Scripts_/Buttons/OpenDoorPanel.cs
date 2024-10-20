using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoorPanel : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void OnClicky()
    {
        SceneDataHandlerAndGameSave.Instance.LoadMainMenuSceneAsync();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
