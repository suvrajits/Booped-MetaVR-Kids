using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookContents : MonoBehaviour
{
    public enum e_DoorFinishType
    {
        YellowFinish, // Chapters 1-5
        GreenFinish,  // Chapters 6-10
        RedFinish     // Chapters 11-16
    }

    public e_DoorFinishType m_DoorFinishType;
    [SerializeField] Button[] chapterBtns;
    public TextAsset[] textFiles;

    [TextArea(10, 20)] [SerializeField] private string content;

    [Space] [SerializeField] private TMP_Text leftSide;
    [SerializeField] private TMP_Text rightSide;
    [Space] [SerializeField] private TMP_Text leftPagination;
    [SerializeField] private TMP_Text rightPagination;

    private int currentChapterIndex;
    private int[] chapterRanges;

    private void Awake()
    {
        InitializeChapterRanges();
        currentChapterIndex = GetStartChapterIndex();
        LoadChapterContent(currentChapterIndex);

        SetupContent();
        UpdatePagination();
        //Check_ChapterBtns();
    }

    void InitializeChapterRanges()
    {
        chapterRanges = new int[]
        {
            0, 5, // YellowFinish: Chapters 1-5
            5, 10, // GreenFinish: Chapters 6-10
            10, 16 // RedFinish: Chapters 11-16
        };
    }

    int GetStartChapterIndex()
    {
        return chapterRanges[(int)m_DoorFinishType * 2];
    }

    int GetEndChapterIndex()
    {
        return chapterRanges[(int)m_DoorFinishType * 2 + 1];
    }

    void LoadChapterContent(int chapterIndex)
    {
        if (chapterIndex < 0 || chapterIndex >= textFiles.Length)
        {
            Debug.LogError("Invalid chapter index.");
            return;
        }

        content = textFiles[chapterIndex].text;
    }

    void Check_ChapterBtns()
    {
        for (int i = 0; i < chapterBtns.Length; i++)
        {
            chapterBtns[i].interactable = false;
        }

        int start = GetStartChapterIndex();
        int end = GetEndChapterIndex();

        for (int i = start; i < end; i++)
        {
            chapterBtns[i].interactable = true;
        }
    }

    public void OnChapterClick(int val)
    {
        currentChapterIndex = val;
        LoadChapterContent(currentChapterIndex);

        leftSide.pageToDisplay = 1;
        rightSide.pageToDisplay = 2;

        SetupContent();
        UpdatePagination();
    }

    private void SetupContent()
    {
        leftSide.text = content;
        rightSide.text = content;
    }

    private void UpdatePagination()
    {
        leftPagination.text = leftSide.pageToDisplay.ToString();
        rightPagination.text = rightSide.pageToDisplay.ToString();
    }

    public void PreviousPage()
    {
        if (leftSide.pageToDisplay <= 1)
        {
            if (currentChapterIndex > GetStartChapterIndex())
            {
                currentChapterIndex--;
                LoadChapterContent(currentChapterIndex);

                leftSide.pageToDisplay = leftSide.textInfo.pageCount - 1;
                rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

                SetupContent();
            }
            else
            {
                leftSide.pageToDisplay = 1;
            }
            return;
        }

        leftSide.pageToDisplay = Mathf.Max(1, leftSide.pageToDisplay - 2);
        rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

        UpdatePagination();
    }

    public void NextPage()
    {
        if (rightSide.pageToDisplay >= rightSide.textInfo.pageCount)
        {
            if (currentChapterIndex < GetEndChapterIndex() - 1)
            {
                currentChapterIndex++;
                LoadChapterContent(currentChapterIndex);

                leftSide.pageToDisplay = 1;
                rightSide.pageToDisplay = 2;

                SetupContent();
            }
            return;
        }

        leftSide.pageToDisplay = Mathf.Min(leftSide.textInfo.pageCount - 1, leftSide.pageToDisplay + 2);
        rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

        UpdatePagination();
    }
}