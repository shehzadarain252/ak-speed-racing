using System;

namespace AKSpeedRacing
{
    /// <summary>Static data for one achievement. Real data lives in GameData.cs.</summary>
    [Serializable]
    public class AchievementData
    {
        public string id;
        public string title;
        public string description;
        public string iconName;
        public int rewardCoins;

        public AchievementData(string id, string title, string description, string iconName, int rewardCoins)
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.iconName = iconName;
            this.rewardCoins = rewardCoins;
        }
    }
}
