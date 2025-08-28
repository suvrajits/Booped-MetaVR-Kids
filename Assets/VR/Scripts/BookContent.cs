using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookContents : MonoBehaviour
{
    public enum e_DoorFinishType
    {
        YellowFinish,
        GreenFinish,
        RedFinish
    }

    public e_DoorFinishType m_DoorFinishType;
    [SerializeField] Button[] chapterBtns;
    public TextAsset[] textFiles;

    [TextArea(10, 20)] [SerializeField] private string content;

    [Space] [SerializeField] private TMP_Text leftSide;
    [SerializeField] private TMP_Text rightSide;
    [Space] [SerializeField] private TMP_Text leftPagination;
    [SerializeField] private TMP_Text rightPagination;

    private int[] chapterPageOffsets;

    private void Awake()
    {
        CalculatePageOffsets();
        content = textFiles[(int)m_DoorFinishType].text;

        SetupContent();
        UpdatePagination();
        Check_ChapterBtns();
    }

    void CalculatePageOffsets()
    {
        chapterPageOffsets = new int[textFiles.Length];
        int cumulativePages = 0;

        for (int i = 0; i < textFiles.Length; i++)
        {
            content = textFiles[i].text;

            // Temporarily assign text to calculate page count
            leftSide.text = content;
            leftSide.ForceMeshUpdate();
            int pageCount = leftSide.textInfo.pageCount;

            chapterPageOffsets[i] = cumulativePages;
            cumulativePages += pageCount;
        }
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
        content = textFiles[val].text;
        SetupContent();

        leftSide.pageToDisplay = 1;
        rightSide.pageToDisplay = 2;
        UpdatePagination();
    }

    private void SetupContent()
    {
        leftSide.text = content;
        rightSide.text = content;
    }

    private void UpdatePagination()
    {
        int currentChapterIndex = (int)m_DoorFinishType;
        int offset = chapterPageOffsets[currentChapterIndex];

        leftPagination.text = (leftSide.pageToDisplay + offset).ToString();
        rightPagination.text = (rightSide.pageToDisplay + offset).ToString();
    }

    public void PreviousPage()
    {
        if (leftSide.pageToDisplay <= 1)
        {
            leftSide.pageToDisplay = 1;
            return;
        }

        leftSide.pageToDisplay = Mathf.Max(1, leftSide.pageToDisplay - 2);
        rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

        UpdatePagination();
    }

    public void NextPage()
    {
        if (rightSide.pageToDisplay >= rightSide.textInfo.pageCount)
            return;

        leftSide.pageToDisplay = Mathf.Min(leftSide.textInfo.pageCount - 1, leftSide.pageToDisplay + 2);
        rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

        UpdatePagination();
    }
}
