using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WordRandomizer : MonoBehaviour
{
    public TextMeshProUGUI[] buttonTextFields;
    [SerializeField] private TextMeshProUGUI displayWordText, hintText, timerText, scoreText;
    [SerializeField] private GameObject tickMark, clearButton, messageInfo;
    [SerializeField] private AudioSource audioSource;

    private List<string> matchedWords = new();
    private string formedWord = "";
    private List<char> selectedLetters;
    private float timer = 180f;
    public int score = 0;
    public WordGameManager wordGameManager;

    // Predefined valid words
    private List<string> validWords = new List<string>
    {
        "raw", "wards", "ads", "rad", "sad", "saw", "wad", "war", "was",
        "draw", "rads", "wads", "ward", "wars", "award", "draws", "sward", "awards"
    };

    void Start()
    {
        RandomizeLetters();
        clearButton.SetActive(false); // Hide clear button initially
        messageInfo.SetActive(false);
    }
    public bool isAllWordsFormed()
    {
        return matchedWords.Count == validWords.Count;
    }
    void RandomizeLetters()
    {
        displayWordText.text = "";
        tickMark.SetActive(false);
        audioSource.Stop();

        matchedWords.Clear();

        // Predefined letters R, A, S, A, D, W
        selectedLetters = new List<char> { 'R', 'A', 'S', 'A', 'D', 'W' };

        for (int i = 0; i < buttonTextFields.Length; i++)
        {
            if (i < selectedLetters.Count)
            {
                buttonTextFields[i].text = selectedLetters[i].ToString();
            }
            else
            {
                buttonTextFields[i].text = "";
            }
        }

        formedWord = "";
        clearButton.SetActive(false); // Hide the clear button when letters are randomized
    }

    public void OnButtonPressed(int buttonIndex)
    {
        if (buttonIndex < buttonTextFields.Length)
        {
            formedWord += buttonTextFields[buttonIndex].text;
            displayWordText.text = formedWord;

            // Show the clear button when the user starts forming a word
            if (formedWord.Length > 0)
            {
                clearButton.SetActive(true);
            }

            StartCoroutine(CheckIfWordMatches());
        }
    }
    [SerializeField] TextMeshProUGUI textWordsMatched;
    int wordsMatched;
    IEnumerator CheckIfWordMatches()
    {
        string formedWordLower = formedWord.ToLower();

        if (validWords.Contains(formedWordLower) && !matchedWords.Contains(formedWordLower))
        {
            messageInfo.SetActive(false);

            tickMark.SetActive(true);
            clearButton.SetActive(false);
            audioSource.Play();
            wordsMatched++;
            textWordsMatched.text = wordsMatched + " / 18";
            UpdateScore(GetPointsForWordLength(formedWord.Length));

            matchedWords.Add(formedWordLower);
            if(isAllWordsFormed())
            {
                StaticVariables.canStopTimer = true;
                wordGameManager.ShowWinPanel(isAllWordsFormed());
            }
            yield return new WaitForSeconds(1f);
            formedWord = "";
            displayWordText.text = "";

            tickMark.SetActive(false);
        }
        else if (matchedWords.Contains(formedWordLower))
        {
            // Word already matched, show message
            //messageInfo.SetActive(true);
        }
        else if (formedWord.Length >= selectedLetters.Count + 1)
        {
            formedWord = "";
            displayWordText.text = "";
        }
    }

    int GetPointsForWordLength(int length)
    {
        switch (length)
        {
            case 3: return 10;
            case 4: return 20;
            case 5: return 50;
            case 6: return 80;
            case 7: return 120;
            default: return 0;
        }
    }

    void UpdateScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score;
    }

    public void OnClearPressed()
    {
        // Reset the formed word and hide the clear button
        formedWord = "";
        displayWordText.text = "";
        messageInfo.SetActive(false);
        clearButton.SetActive(false); // Hide the clear button again
    }

    public void OnHintPressed()
    {
        // Show a random hint from the valid word list
        string randomHint = validWords[Random.Range(0, validWords.Count)];
        hintText.text = "Hint: " + randomHint;
        audioSource.Play();
        Invoke(nameof(DisableHint), 2f);
    }

    void DisableHint()
    {
        hintText.text = "";
    }
}
