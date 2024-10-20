using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenObject : MonoBehaviour
{
    public ObjectFinderGame objectFinderGame;
    public GameObject gameObjectToDisable; 

    void Start()
    {
        objectFinderGame = GameObject.FindObjectOfType<ObjectFinderGame>();
    }

    public void FoundByPlayer()
    {
        gameObject.SetActive(false);

        if (gameObjectToDisable != null)
        {
            gameObjectToDisable.SetActive(false);
            Debug.Log("Assigned GameObject disabled: " + gameObjectToDisable.name);
        }
        objectFinderGame.ObjectFound();
    }
}
