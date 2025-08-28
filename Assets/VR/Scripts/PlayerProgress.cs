using UnityEngine;

public class PlayerProgress : MonoBehaviour
{
    public int levelNum;
    public static PlayerProgress instance;

    private void OnEnable()
    {
        if (!instance)
            instance = this;
    }
    private void OnDisable()
    {
        if (instance)
            instance = null;
    }

    public void SavePlayerProgress(bool isYellow)
    {
        int unlockedGames, totalGames;

        unlockedGames = isYellow ? StaticVariables.unlockedYellowDoorGames : StaticVariables.unlockedGreenDoorGames;
        totalGames = isYellow ? StaticVariables.totalYellowDoorGames : StaticVariables.totalGreenDoorGames;

        if (levelNum == unlockedGames && unlockedGames < totalGames)
        {
            if(isYellow)
            {
                StaticVariables.unlockedYellowDoorGames++;
                Debug.Log("---- Yellow Unlocked = " + StaticVariables.unlockedYellowDoorGames);
            }
            else
            {
                StaticVariables.unlockedGreenDoorGames++;
                Debug.Log("---- Green Unlocked = " + StaticVariables.unlockedGreenDoorGames);
            }
        }
    }
}
