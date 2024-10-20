using UnityEngine;
using TMPro;

public class LetterButton : MonoBehaviour
{
    public char[] mopedLetters;
    public char[] opensLetters;
    public char[] harryLetters;
    public char[] shoesLetters;
    public char[] dubaiLetters;

    public WordGameManager wordGameManager;
    private char[] currentLetters;

    private void Start()
    {
        UpdateLetterArray();
    }

    public void UpdateLetterArray()
    {
        if (wordGameManager != null)
        {
            switch (wordGameManager.CurrentWordIndex)
            {
                case 0:
                    currentLetters = mopedLetters;
                    break;
                case 1:
                    currentLetters = opensLetters;
                    break;
                case 2:
                    currentLetters = harryLetters;
                    break;
                case 3:
                    currentLetters = shoesLetters;
                    break;
                case 4:
                    currentLetters = dubaiLetters;
                    break;
                default:
                    currentLetters = null;
                    break;
            }

            SetButtonLetter();
        }
        else
        {
            Debug.LogError("WordGameManager reference is null. Cannot update letter array.");
        }
    }

    private void SetButtonLetter()
    {
        if (currentLetters != null && currentLetters.Length > 0)
        {
            GetComponentInChildren<TextMeshProUGUI>().text = currentLetters[0].ToString();
        }
    }

    public void OnClick()
    {
        if (wordGameManager != null && currentLetters != null)
        {
            wordGameManager.AddLetter(currentLetters[0]);
        }
        else
        {
            Debug.LogError("WordGameManager reference or currentLetters array is null. Cannot handle button click.");
        }
    }
}