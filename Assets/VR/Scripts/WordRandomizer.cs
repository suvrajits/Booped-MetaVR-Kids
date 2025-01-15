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
        "Sensors",
        "Fit",
        "Ifs",
        "Its",
        "Oft",
        "Sis",
        "Sit",
        "Sot",
        "Fist",
        "Fits",
        "Sift",
        "Sits",
        "Soft",
        "Sots",
        "Toss",
        "Fists",
        "Foist",
        "Sifts",
        "Foists",
        "Helmet",
        "Eel",
        "Elm",
        "Hew",
        "Lee",
        "Let",
        "Met",
        "Tee",
        "The",
        "Heel",
        "Helm",
        "Heme",
        "Meet",
        "Melt",
        "Mete",
        "Team",
        "Thee",
        "Them",
        "Theme",
        "Not",
        "Raw",
        "Wards",
        "Ads",
        "Rad",
        "Sad",
        "Saw",
        "Wad",
        "War",
        "Was",
        "Draw",
        "Rads",
        "Wads",
        "Ward",
        "Wars",
        "Award",
        "Draws",
        "Sward",
        "Awards"
    };


    public TextMeshProUGUI[] buttonTextFields;
    [SerializeField] private TextMeshProUGUI displayWordText, hintText, timerText, scoreText;
    [SerializeField] private GameObject tickMark, clearButton, messageInfo;
    [SerializeField] private AudioSource audioSource;

    private List<string> matchedWords = new();
    private string formedWord = "";
    private List<char> selectedLetters;
    private float timer = 180f;
    public int score = -1;

    void Start()
    {
        //UpdateScore(0);
        RandomizeLetters();
        clearButton.SetActive(false); // Hide clear button initially
        messageInfo.SetActive(false);
        BGMCtrl.instance?.Play_BGM(true);
    }

    void RandomizeLetters()
    {
        displayWordText.text = "";
        tickMark.SetActive(false);
        audioSource.Stop();

        matchedWords.Clear();
        selectedLetters = GetRandomValidLetters(7);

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
        List<string> lowerCaseAllWords = allWords.Select(word => word.ToLower()).ToList();

        if (lowerCaseAllWords.Contains(formedWordLower) && !matchedWords.Contains(formedWordLower))
        {
            messageInfo.SetActive(false);

            tickMark.SetActive(true);
            clearButton.SetActive(false);
            audioSource.Play();

            UpdateScore(GetPointsForWordLength(formedWord.Length));

            matchedWords.Add(formedWordLower);

            yield return new WaitForSeconds(1f);
            formedWord = "";
            displayWordText.text = "";

            tickMark.SetActive(false);
        }
        else if (matchedWords.Contains(formedWordLower))
        {
            // Word already matched, show message
            messageInfo.SetActive(true);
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
        score += 1;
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
        // Show a random hint from the word list
        //List<string> lowerCaseAllWords = allWords.Select(word => word.ToLower()).ToList();
        //string randomHint = lowerCaseAllWords[Random.Range(0, lowerCaseAllWords.Count)];
        //hintText.text = randomHint;
        //audioSource.Play();
        //Invoke(nameof(DisableHint), 2f);
    }

    void DisableHint()
    {
        hintText.text = "";
    }
}
