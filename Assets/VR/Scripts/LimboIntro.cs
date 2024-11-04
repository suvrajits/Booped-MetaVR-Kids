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
    [SerializeField] bool isInit;
    [SerializeField] AudioSource scarySound;
    private void Start()
    {
        OnNextClick();
    }

    public void OnNextClick()
    {
        if (id < introMsgs.Count - 1)
        {
            id++;

            if (id == 11 && isInit)
                Invoke(nameof(PlayScarySound), 1f);
            else
                if (scarySound) scarySound.Stop();

            fullText = introMsgs[id];
            StartCoroutine(ShowText());
        }
        else
        {
            if (isLimboIntro)
                MainMenuGameManager.Instance.BlackDoorOpen();
            else
                closeBtn.onClick.Invoke();
            id = 0;
        }
        nextBtn.interactable = false;
    }
    void PlayScarySound()
    {
        Debug.Log("---- Scary Sound");
        scarySound.Play();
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
