using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LimboIntro : MonoBehaviour
{
    public bool isLimboIntro;
    public List<string> introMsgs;
    public Button nextBtn, closeBtn;
    public TextMeshProUGUI uiText;
    public string fullText = "This is the typewriter effect.";
    public float delay = 0.01f; // Time between each character
    int id = -1;
    [SerializeField] GameObject popup;

    private void Start()
    {
        OnNextClick();
    }

    public void OnNextClick()
    {
        if (id < introMsgs.Count - 1)
        {
            id++;
            fullText = introMsgs[id];
            uiText.text = fullText;
            nextBtn.interactable = true;
            //StartCoroutine(ShowText());
        }
        else
        {
            Debug.Log("---- ");
            if (isLimboIntro)
            {
                MainMenuGameManager.Instance.StartCoroutine(MainMenuGameManager.Instance.OpenBlackDoor());
                popup.SetActive(false);
               // Invoke(nameof(MainMenuGameManager.Instance.PlayScarySound), 1.5f);
            }
            else
                closeBtn.onClick.Invoke();
            id = 0;
        }
        //nextBtn.interactable = false;
    }

    public void OnCloseCLick()
    {
        closeBtn.onClick.Invoke();
    }
    IEnumerator ShowText()
    {
        uiText.text = ""; // Clear the text initially
        foreach (char letter in fullText)
        {
            uiText.text += letter; // Add one character at a time
            yield return new WaitForSeconds(delay); // Wait for the delay time
        }
        nextBtn.interactable = true;
    }
}
