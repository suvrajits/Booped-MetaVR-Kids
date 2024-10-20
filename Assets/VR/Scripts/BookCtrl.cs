using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;

public class BookCtrl : MonoBehaviour
{
    [SerializeField] GameObject book, openBookContent;
    [SerializeField] TextMeshProUGUI page1Msg, page2Msg;
    [SerializeField] List<string> msgs;
    [SerializeField] Button nextBtn;

    string fullText = "This is the typewriter effect.";
    Vector3 bookScale = new(7.4f, 7.4f, 4.5f);
    private void Start()
    {
        
    }
    public void OnOpenBook()
    {
        book.SetActive(true);
        iTween.ScaleTo(book, iTween.Hash("scale", bookScale, "time", 0.8f, "easetype", iTween.EaseType.easeInBack,
            "oncomplete", "EnableContent", "oncompletetarget", this.gameObject));
        book.GetComponent<Button>().enabled = false;
    }

    void EnableContent()
    {
        openBookContent.SetActive(true);
        OnNextClick();
    }

    int id = 0;
    public void OnNextClick()
    {
        if (id < msgs.Count - 1)
        {
            id++;
            Debug.Log("---- ID = " + id);
            fullText = msgs[id];

            if (id == 0)
                StartCoroutine(ShowTextforPage_1());
            else if (id % 2 == 0)
            {
                StartCoroutine(ShowTextforPage_2());
            }
            else
            {
                StartCoroutine(ShowTextforPage_1());
                page2Msg.text = "";
            }
        }
        else
        {
            Debug.Log("---- Over");
            nextBtn.interactable = true;
            //closeBtn.onClick.Invoke();
            id = 0;
        }
        nextBtn.interactable = false;
    }

    IEnumerator ShowTextforPage_1()
    {
        page1Msg.text = ""; // Clear the text initially
        foreach (char letter in fullText)
        {
            page1Msg.text += letter; // Add one character at a time
            yield return new WaitForSeconds(0.02f); // Wait for the delay time
        }
        OnNextClick();
        //nextBtn.interactable = true;
    }
    IEnumerator ShowTextforPage_2()
    {
        yield return new WaitForSeconds(0.5f);
        page2Msg.text = ""; // Clear the text initially
        foreach (char letter in fullText)
        {
            page2Msg.text += letter; // Add one character at a time
            yield return new WaitForSeconds(0.02f); // Wait for the delay time
        }
        nextBtn.interactable = true;
    }
}
