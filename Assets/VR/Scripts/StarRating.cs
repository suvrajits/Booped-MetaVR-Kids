using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class StarRating : MonoBehaviour
{
    public static StarRating instance;

    public Image[] stars;
    [SerializeField] TextMeshProUGUI scoreText;
    private void Awake()
    {
        if (!instance)
            instance = this;
    }
    public void UpdateStars(float remainingTime,float totalTime)
    {
        float timePercentage = (remainingTime / totalTime) * 100; // Calculate percentage of time left

        // Update stars based on remaining time
        if (timePercentage >= 50)
        {
            ShowStars(3);
            scoreText.text = "Score : 3000";
        }
        else if (timePercentage >= 30 && timePercentage < 50)
        {
            ShowStars(2);
            scoreText.text = "Score : 2000";

        }
        else if (timePercentage > 0 && timePercentage < 30)
        {
            ShowStars(1);
            scoreText.text = "Score : 1000";

        }
        else
        {
            ShowStars(0);
            scoreText.text = "Score : 0";
        }
    }

    // Function to enable the appropriate number of stars
    void ShowStars(int starCount)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].enabled = i < starCount;
        }
    }
}
