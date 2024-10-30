using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class AsyncTextLoader : MonoBehaviour
{
    public enum e_DoorFinishType
    {
        YellowFinish,
        GreenFinish,
        RedFinish
    }
    public e_DoorFinishType m_DoorFinishType;
    [SerializeField] Button[] chapterBtns;
    public string[] textFileNames;

    public TextMeshProUGUI textPage1;
    public TextMeshProUGUI textPage2;
    public float pageHeight;
    public float loadChunkSize = 5000;
    public float loadInterval = 0.1f;
    public Button prevButton;
    public Button nextButton;

    private string[] textChunks;
    private int currentChunkIndex = 0;
    private int totalChunks = 0;
    private bool isNewChapter = false;
    private Stack<int> pageHistory = new();


    void Start()
    {
        StartCoroutine(PreloadTextFileAsync(textFileNames[(int)m_DoorFinishType]));
        UpdateButtons();
        Check_ChapterBtns();
    }

    void Check_ChapterBtns()
    {
        for (int i = 0; i < chapterBtns.Length; i++)
        {
            chapterBtns[i].interactable = false;
        }

        for (int i = 0; i <= (int)m_DoorFinishType; i++)
        {
            chapterBtns[i].interactable = true;
        }
    }

    public void OnChapterClick(int val)
    {
        currentChunkIndex = 0;
        pageHistory.Clear();
        StartCoroutine(PreloadTextFileAsync(textFileNames[val]));
    }

    // Coroutine to preload the text file asynchronously from the Resources folder
    IEnumerator PreloadTextFileAsync(string fileName)
    {
        // Load the text file from Resources
        TextAsset textAsset = Resources.Load<TextAsset>(fileName);
        if (textAsset != null)
        {
            string allText = "";
            allText = textAsset.text; // Get the text content from the TextAsset
            textChunks = SplitIntoChunks(allText, (int)loadChunkSize); // Split the text into manageable chunks
            totalChunks = textChunks.Length;

            // Display the first chunk immediately
            DisplayCurrentChunk();

            yield return null; // Wait a frame after loading the first chunk
        }
        else
        {
            Debug.LogError("Text file not found in Resources folder: " + fileName);
        }
    }

    // Split the text into smaller chunks for lazy loading
    private string[] SplitIntoChunks(string text, int chunkSize)
    {
        int chunkCount = Mathf.CeilToInt((float)text.Length / chunkSize);
        string[] chunks = new string[chunkCount];

        for (int i = 0; i < chunkCount; i++)
        {
            int start = i * chunkSize;
            int length = Mathf.Min(chunkSize, text.Length - start);
            chunks[i] = text.Substring(start, length);
        }

        return chunks;
    }

    public void ShowNextPage()
    {
        if (currentChunkIndex < totalChunks - 1)
        {
            pageHistory.Push(currentChunkIndex); // Store the current page index for back navigation
            currentChunkIndex++; // Move to the next chunk
            DisplayCurrentChunk();
        }
        else
        {
            Debug.Log("End of text reached.");
        }

        UpdateButtons(); // Update button states
    }

    public void ShowPrevPage()
    {
        if (pageHistory.Count > 0)
        {
            currentChunkIndex = pageHistory.Pop(); // Retrieve the previous chunk index
            DisplayCurrentChunk();
        }
        else
        {
            Debug.Log("No previous pages.");
        }

        UpdateButtons(); // Update button states
    }

    private void DisplayCurrentChunk()
    {
        if (currentChunkIndex < totalChunks)
        {
            // Clear previous text before showing the next chunk
            textPage1.text = "";
            textPage2.text = "";

            // Load the current chunk of text
            string chunk = textChunks[currentChunkIndex];

            // Check if we are starting a new chapter
            string chapterText = "";
            if (isNewChapter)
            {
                chapterText = GetChapterHeading(ref chunk); // Get chapter heading
                isNewChapter = false; // Reset new chapter flag
            }

            // Divide the chunk between the two pages
            string page1Text = GetPageText(chunk, textPage1, pageHeight);
            textPage1.text = chapterText + "\n" + page1Text;

            // Get the remaining text and display on page 2
            string remainingText = chunk.Substring(page1Text.Length).TrimStart();
            string page2Text = GetPageText(remainingText, textPage2, pageHeight);

            // Check if a new chapter begins in the remaining text
            if (ContainsChapter(remainingText))
            {
                page2Text = GetPageTextBeforeChapter(remainingText, out string newChapterText);
                textPage2.text = page2Text;

                // Ensure new chapter starts on the next page
                isNewChapter = true;
            }
            else
            {
                textPage2.text = page2Text;
            }
        }
    }

    // Update the state of the buttons (enable/disable)
    private void UpdateButtons()
    {
        // Disable the previous button if we are on the first chunk (no previous pages)
        if (currentChunkIndex == 0)
        {
            prevButton.interactable = false;
        }
        else
        {
            prevButton.interactable = true;
        }

        // Disable the next button if we are on the last chunk
        if (currentChunkIndex >= totalChunks - 1)
        {
            nextButton.interactable = false;
        }
        else
        {
            nextButton.interactable = true;
        }
    }

    // Get the chapter heading if it exists in the text
    private string GetChapterHeading(ref string chunk)
    {
        int chapterIndex = chunk.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase);
        if (chapterIndex != -1)
        {
            int endIndex = chunk.IndexOf('\n', chapterIndex); // Find the end of the line
            if (endIndex != -1)
            {
                string chapterHeading = chunk.Substring(chapterIndex, endIndex - chapterIndex).Trim();
                chunk = chunk.Remove(chapterIndex, endIndex - chapterIndex); // Remove the heading from the chunk
                return $"<align=middle><b>{chapterHeading}</b></align>"; // Format for TextMeshPro
            }
        }
        return ""; // No chapter heading found
    }

    // Get the text that fits in the text field
    private string GetPageText(string fullText, TextMeshProUGUI textField, float maxHeight)
    {
        if (string.IsNullOrEmpty(fullText))
            return "";

        string displayedText = fullText;
        textField.text = displayedText;

        // Adjust text until it fits within the given height
        while (textField.preferredHeight > maxHeight && displayedText.Length > 0)
        {
            displayedText = displayedText.Substring(0, displayedText.Length - 1);
            textField.text = displayedText;
        }

        return displayedText;
    }

    // Check if the text contains a chapter heading
    private bool ContainsChapter(string text)
    {
        return text.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase) != -1;
    }

    // Get the text up to the chapter heading, and return the chapter heading separately
    private string GetPageTextBeforeChapter(string text, out string chapterHeading)
    {
        chapterHeading = "";
        int chapterIndex = text.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase);
        if (chapterIndex != -1)
        {
            chapterHeading = text.Substring(chapterIndex); // Extract chapter heading
            return text.Substring(0, chapterIndex); // Return text before chapter heading
        }

        return text; // No chapter heading found
    }
}
