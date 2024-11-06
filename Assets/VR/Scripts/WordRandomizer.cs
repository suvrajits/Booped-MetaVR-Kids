using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class WordRandomizer : MonoBehaviour
{
    private List<string> allWords = new()
    {
        "Ant",
        "Rat",
        "Ten",
        "Son",
        "Net",
        "Eat",
        "Ran",
        "Are",
        "Set",
        "Sat",
        "Art",
        "Ore",
        "Era",
        "Rate",
        "Sane",
        "Tear",
        "Rent",
        "Note",
        "Earn",
        "Rose",
        "Oats",
        "Nest",
        "Nose",
        "Stare",
        "Rates",
        "Notes",
        "Roast",
        "Earns",
        "Tones",
        "Stone",
        "Stern",
        "Astern",
        "Toners",
        "Sensors"
    };

    public TextMeshProUGUI[] buttonTextFields;
    [SerializeField] private TextMeshProUGUI displayWordText, hintText, timerText, scoreText;
    [SerializeField] private GameObject tickMark, clearButton, messageInfo;
    [SerializeField] private AudioSource audioSource;

    public List<string> possibleWords = new();
    private List<string> matchedWords = new();
    private string formedWord = "";
    private List<char> selectedLetters;
    private float timer = 180f;
    public int score = 0;

    void Start()
    {
        UpdateScore(0);
        RandomizeLetters();
        clearButton.SetActive(false); // Hide clear button initially
        messageInfo.SetActive(false);
    }

    void RandomizeLetters()
    {
        displayWordText.text = "";
        tickMark.SetActive(false);
        audioSource.Stop();

        matchedWords.Clear();
        selectedLetters = GetRandomValidLetters(7);
        possibleWords = FindPossibleWords(selectedLetters);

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

    List<char> GetRandomValidLetters(int letterCount)
    {
        HashSet<char> selectedLettersSet = new HashSet<char>();

        while (selectedLettersSet.Count < letterCount)
        {
            string randomWord = allWords[Random.Range(0, allWords.Count)];
            foreach (char letter in randomWord.ToLower())
            {
                selectedLettersSet.Add(letter);
                if (selectedLettersSet.Count >= letterCount)
                    break;
            }
        }

        return selectedLettersSet.ToList().OrderBy(c => Random.value).ToList();
    }

    List<string> FindPossibleWords(List<char> letters)
    {
        List<string> validWords = new List<string>();

        foreach (string word in allWords)
        {
            if (CanFormWord(word.ToLower(), letters))
            {
                validWords.Add(word.ToLower());
            }
        }

        return validWords;
    }

    bool CanFormWord(string word, List<char> letters)
    {
        List<char> tempLetters = new List<char>(letters);

        foreach (char letter in word)
        {
            if (tempLetters.Contains(letter))
            {
                tempLetters.Remove(letter);
            }
            else
            {
                return false;
            }
        }

        return true;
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

    IEnumerator CheckIfWordMatches()
    {
        string formedWordLower = formedWord.ToLower();
        Debug.Log("---- FormedWord ==== " + formedWordLower);
        if (possibleWords.Contains(formedWordLower) && !matchedWords.Contains(formedWordLower))
        {
            //Debug.Log("---- FormedWord 11111111" + formedWordLower);
            messageInfo.SetActive(false);

            tickMark.SetActive(true);
            clearButton.SetActive(false);
            audioSource.Play();

            UpdateScore(GetPointsForWordLength(formedWord.Length));

            matchedWords.Add(formedWordLower);

            yield return new WaitForSeconds(1f);
            formedWord = "";
            displayWordText.text = "";

            //if (matchedWords.Count >= possibleWords.Count)
            //{
            //    yield return new WaitForSeconds(1f);
            //    RandomizeLetters();
            //}
        }
        else if (matchedWords.Contains(formedWordLower))
        {
            // Word already matched, show message
            messageInfo.SetActive(true);
        }
        else if (formedWord.Length >= selectedLetters.Count+1)
        {
            formedWord = "";
            displayWordText.text = "";
        }

        //yield return new WaitForSeconds(1f);
        tickMark.SetActive(false);
    }

    int GetPointsForWordLength(int length)
    {
        switch (length)
        {
            case 3: return 1;
            case 4: return 2;
            case 5: return 3;
            case 6: return 5;
            case 7: return 10;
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

        //if (possibleWords.Count > 0)
        //{
        //    hintText.text = possibleWords[Random.Range(0, possibleWords.Count)];
        //    audioSource.Play();
        //    Invoke(nameof(DisableHint), 2f);
        //}
    }

    void DisableHint()
    {
        hintText.text = "";
    }
}
