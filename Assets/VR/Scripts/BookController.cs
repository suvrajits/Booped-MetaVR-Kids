using UnityEngine;
using UnityEngine.UI;

public class BookController : MonoBehaviour
{
    public enum e_DoorFinishType
    {
        YellowFinish,
        GreenFinish,
        RedFinish
    }

    public e_DoorFinishType m_DoorFinishType;

    [SerializeField] Button[] chapterBtns;
    [SerializeField] Image leftPage;  // Reference to the left page Image
    [SerializeField] Image rightPage; // Reference to the right page Image
    [SerializeField] Button nextButton;  // Reference to the Next button
    [SerializeField] Button prevButton;  // Reference to the Prev button
    [SerializeField] Sprite[] yellowFinishPages, greenFinishPages, redFinishPages;  // Array of Sprites for the pages

    private int currentIndex = 0;  // Index to track current page pair
    private Sprite[] currentChapterPages;
    [SerializeField] bool isHomePage;
    private void OnEnable()
    {
        for (int i = 0; i < chapterBtns.Length; i++)
        {
            chapterBtns[i].interactable = false;
        }
    }
    void Start()
    {
        
        // Assign button actions
        for (int i = 0; i < chapterBtns.Length; i++)
        {
            int chapterIndex = i; // Cache the index to avoid closure issues
            chapterBtns[chapterIndex].onClick.AddListener(() => OnChapterButtonClick(chapterIndex));
        }
        ConfigureChapterButtons();
        LoadPagesForCurrentType(); // Load pages for the initial type
    }

    private void ConfigureChapterButtons()
    {
        if (!isHomePage)
        {
            for (int i = 0; i <= (int)m_DoorFinishType; i++)
            {
                chapterBtns[i].interactable = true;
            }
        }
        else
        { 
            Debug.Log(" #### door_id =" + MainMenuGameManager.Instance.playerProgress.door_id);
            if (MainMenuGameManager.Instance.playerProgress.door_id > 0)
            {
                m_DoorFinishType = (e_DoorFinishType)(MainMenuGameManager.Instance.playerProgress.door_id - 1);
                for (int i = 0; i <= (int)m_DoorFinishType; i++)
                {
                    chapterBtns[i].interactable = true;
                }
            }
        }
    }

    private void LoadPagesForCurrentType()
    {
        if (m_DoorFinishType == e_DoorFinishType.YellowFinish)
            currentChapterPages = yellowFinishPages;
        else if (m_DoorFinishType == e_DoorFinishType.GreenFinish)
            currentChapterPages = greenFinishPages;
        else
            currentChapterPages = redFinishPages;

        ResetToFirstPage(); // Reset to the first page when type changes
    }

    private void ResetToFirstPage()
    {
        currentIndex = 0;
        UpdatePages();
        UpdateButtons();
    }

    public void NextPage()
    {
        if (currentIndex < currentChapterPages.Length)
        {
            currentIndex += 2;  // Move to the next pair of pages
            UpdatePages();
            UpdateButtons();
        }
    }

    public void PrevPage()
    {
        if (currentIndex > 0)
        {
            currentIndex -= 2;  // Move to the previous pair of pages
            UpdatePages();
            UpdateButtons();
        }
    }

    private void UpdatePages()
    {
        // Update left page
        if (currentIndex < currentChapterPages.Length)
        {
            leftPage.sprite = currentChapterPages[currentIndex];
            leftPage.gameObject.SetActive(true); // Ensure the page is visible
        }
        else
        {
            leftPage.sprite = null;
            leftPage.gameObject.SetActive(false); // Hide if no sprite
        }

        // Update right page
        if (currentIndex + 1 < currentChapterPages.Length)
        {
            rightPage.sprite = currentChapterPages[currentIndex + 1];
            rightPage.gameObject.SetActive(true); // Ensure the page is visible
        }
        else
        {
            rightPage.sprite = null;
            rightPage.gameObject.SetActive(false); // Hide if no sprite
        }
    }

    private void UpdateButtons()
    {
        // Disable Prev button if on the first pages
        prevButton.interactable = currentIndex > 0;

        // Disable Next button if no more pages
        nextButton.interactable = currentIndex + 1 < currentChapterPages.Length;
    }

    private void OnChapterButtonClick(int chapterIndex)
    {
        // Change the page set based on the chapter index
        if (chapterIndex == 0) currentChapterPages = yellowFinishPages;
        else if (chapterIndex == 1) currentChapterPages = greenFinishPages;
        else if (chapterIndex == 2) currentChapterPages = redFinishPages;

        ResetToFirstPage(); // Start from the beginning of the selected chapter
    }
}
