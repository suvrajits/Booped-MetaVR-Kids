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
    [SerializeField] Sprite[] yellowFinishPages,greenFinishPages,redFinishPages;  // Array of Sprites for the pages

    private int currentIndex = 0;  // Index to track current page pair
    Sprite[] currentChapterPages;
    void Start()
    {
        if (m_DoorFinishType == e_DoorFinishType.YellowFinish)
            currentChapterPages = yellowFinishPages;
        else if (m_DoorFinishType == e_DoorFinishType.GreenFinish)
            currentChapterPages = greenFinishPages;
        else
            currentChapterPages = redFinishPages;

        UpdatePages();  // Set initial pages
        UpdateButtons(); // Update button states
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
        nextButton.interactable = currentIndex + 1 < currentChapterPages.Length-1;
    }
}
