using System.Collections.Generic;
using UnityEngine;

namespace com.GoliveGames.common
{
    public enum DoorColor
    {
        Yellow,
        Red,
        Green,
        Black
    }

    public class GameSaveData
    {
        public List<CurrentDoorData> Doors;
    }

    public class CurrentDoorData
    {
        public string doorColor { get; set; }
        public List<CurrentGameChapter> chapterData { get; set; }
        public bool isDoorComplete { get; set; }
    }

    public class CurrentGameChapter
    {
        public List<CurrentChapterLevelData> gameLevels { get; set; }
        public bool isChapterComplete { get; set; }
        public int chapterLevelsCount { get; set; }
    }


    public class CurrentChapterLevelData
    {
        public bool isUnlocked { get; set; }
        public bool isComplete { get; set; }
    }


}