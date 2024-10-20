using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReadInput : MonoBehaviour
{
    private string input;
    public Text resultText;
    public GameObject inputFieldGameObject; 
    public void ReadStringInput(string s)
    {
        input = s;
        Debug.Log(input);

        if (input.ToUpper() == "NEW YORK")
        {
            resultText.text = "Correct!";
        }
        else
        {
            resultText.text = "Incorrect!";
        }

        StartCoroutine(DisableGameObjectAfterDelay(inputFieldGameObject, 3f)); 
    }

    private IEnumerator DisableGameObjectAfterDelay(GameObject gameObjectToDisable, float delay)
    {
        yield return new WaitForSeconds(delay);

        gameObjectToDisable.SetActive(false);
    }
}
