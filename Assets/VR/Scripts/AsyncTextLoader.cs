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
    public Button prevButton;
    public Button nextButton;
    public TextMeshProUGUI pageNumber1;
    public TextMeshProUGUI pageNumber2;

    private string[] textChunks;
    private int currentChunkIndex = 0;
    private int totalChunks = 0;
    private int currentPageNumber = 1;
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
        currentPageNumber = 1;
        pageHistory.Clear();
        StartCoroutine(PreloadTextFileAsync(textFileNames[val]));
    }

    IEnumerator PreloadTextFileAsync(string fileName)
    {
        TextAsset textAsset = Resources.Load<TextAsset>(fileName);
        if (textAsset != null)
        {
            string allText = textAsset.text;
            allText = AddParagraphBreaksForDialogue(allText);
            textChunks = SplitIntoChunks(allText, (int)loadChunkSize);
            totalChunks = textChunks.Length;

            DisplayCurrentChunk();
            yield return null;
        }
        else
        {
            Debug.LogError("Text file not found in Resources folder: " + fileName);
        }
    }

    private string AddParagraphBreaksForDialogue(string text)
    {
        return text.Replace("Basil:", "\n\nBasil:");
    }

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
            pageHistory.Push(currentChunkIndex);
            currentChunkIndex++;
            currentPageNumber++;
            DisplayCurrentChunk();
        }
        else
        {
            Debug.Log("End of text reached.");
        }

        UpdateButtons();
    }

    public void ShowPrevPage()
    {
        if (pageHistory.Count > 0)
        {
            currentChunkIndex = pageHistory.Pop();
            currentPageNumber--;
            DisplayCurrentChunk();
        }
        else
        {
            Debug.Log("No previous pages.");
        }

        UpdateButtons();
    }

    private void DisplayCurrentChunk()
    {
        if (currentChunkIndex < totalChunks)
        {
            textPage1.text = "";
            textPage2.text = "";

            string chunk = textChunks[currentChunkIndex];
            string chapterText = "";

            if (isNewChapter)
            {
                chapterText = GetChapterHeading(ref chunk);
                isNewChapter = false;
            }

            // Page 1
            string page1Text = GetPageText(chunk, textPage1, pageHeight);
            textPage1.text = chapterText + "\n" + page1Text;

            // Remaining text for Page 2
            string remainingText = chunk.Substring(page1Text.Length).TrimStart();

            if (ContainsChapter(remainingText))
            {
                string beforeChapterText = GetPageTextBeforeChapter(remainingText, out string newChapterText);
                textPage2.text = beforeChapterText;
                remainingText = newChapterText;
                isNewChapter = true;
            }
            else
            {
                string page2Text = GetPageText(remainingText, textPage2, pageHeight);
                textPage2.text = page2Text;
                remainingText = remainingText.Substring(page2Text.Length).TrimStart();
            }

            // Overflow handling
            if (remainingText.Length > 0)
            {
                if (currentChunkIndex < totalChunks - 1)
                {
                    textChunks[currentChunkIndex + 1] = remainingText + textChunks[currentChunkIndex + 1];
                }
                else
                {
                    List<string> chunkList = new List<string>(textChunks);
                    chunkList.Add(remainingText);
                    textChunks = chunkList.ToArray();
                    totalChunks = textChunks.Length;
                }
            }

            pageNumber1.text = $"{currentPageNumber}";
            pageNumber2.text = $"{currentPageNumber + 1}";
        }
    }

    private void UpdateButtons()
    {
        prevButton.interactable = currentChunkIndex > 0;
        nextButton.interactable = currentChunkIndex < totalChunks - 1;
    }

    private string GetChapterHeading(ref string chunk)
    {
        int chapterIndex = chunk.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase);
        if (chapterIndex != -1)
        {
            int endIndex = chunk.IndexOf('\n', chapterIndex);
            if (endIndex != -1)
            {
                string chapterHeading = chunk.Substring(chapterIndex, endIndex - chapterIndex).Trim();
                chunk = chunk.Remove(chapterIndex, endIndex - chapterIndex);
                return $"<align=middle><b>{chapterHeading}</b></align>";
            }
        }
        return "";
    }

    private string GetPageText(string fullText, TextMeshProUGUI textField, float maxHeight)
    {
        if (string.IsNullOrEmpty(fullText))
            return "";

        string displayedText = fullText;
        textField.text = displayedText;

        while (textField.preferredHeight > maxHeight && displayedText.Length > 0)
        {
            int lastSpace = displayedText.LastIndexOf(' ');
            if (lastSpace == -1) break;

            displayedText = displayedText.Substring(0, lastSpace);
            textField.text = displayedText;
        }

        return displayedText;
    }

    private bool ContainsChapter(string text)
    {
        return text.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase) != -1;
    }

    private string GetPageTextBeforeChapter(string text, out string chapterHeading)
    {
        chapterHeading = "";
        int chapterIndex = text.IndexOf("Chapter", System.StringComparison.OrdinalIgnoreCase);
        if (chapterIndex != -1)
        {
            chapterHeading = text.Substring(chapterIndex);
            return text.Substring(0, chapterIndex);
        }

        return text;
    }
}
