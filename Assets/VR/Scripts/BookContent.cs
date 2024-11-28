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

    //private void OnValidate()
    //{
    //    //SetupContent();
    //}

    private void Awake()
    {
        content = textFiles[(int)m_DoorFinishType].text;
        UpdatePagination();

        if (leftSide.text == content)
            return;
        SetupContent();
        UpdatePagination();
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
        content = "";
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
        leftPagination.text = leftSide.pageToDisplay.ToString();
        rightPagination.text = rightSide.pageToDisplay.ToString();
    }

    public void PreviousPage()
    {
        if (leftSide.pageToDisplay < 1)
        {
            leftSide.pageToDisplay = 1;
            return;
        }

        if (leftSide.pageToDisplay - 2 > 1)
            leftSide.pageToDisplay -= 2;
        else
            leftSide.pageToDisplay = 1;

        rightSide.pageToDisplay = leftSide.pageToDisplay + 1;

        UpdatePagination();
    }

    public void NextPage()
    {
        if (rightSide.pageToDisplay >= rightSide.textInfo.pageCount)
            return;

        if (leftSide.pageToDisplay >= leftSide.textInfo.pageCount - 1)
        {
            leftSide.pageToDisplay = leftSide.textInfo.pageCount - 1;
            rightSide.pageToDisplay = leftSide.pageToDisplay + 1;
        }
        else
        {
            leftSide.pageToDisplay += 2;
            rightSide.pageToDisplay = leftSide.pageToDisplay + 1;
        }

        UpdatePagination();
    }
}
