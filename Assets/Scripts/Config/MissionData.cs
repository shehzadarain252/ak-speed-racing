using System;

namespace AKSpeedRacing
{
    public enum MissionType
    {
        Distance,          // Drive X metres in one race
        CollectCoins,      // Collect X coins in one race
        NearMiss,          // Perform X near misses in one race
        UseNitro,          // Use nitro X times in one race
        ReachSpeed,        // Reach X km/h at least once in a race
        FinishWithoutCrash,// Drive X metres without crashing
        ReachScore,        // Score X points in one race
        EndlessDistance,   // Drive X metres in Endless mode
        TotalDistance,     // Drive X metres across all races (lifetime)
        TotalCoins         // Collect X coins across all races (lifetime)
    }

    /// <summary>Static data for one mission. Real data lives in GameData.cs.</summary>
    [Serializable]
    public class MissionData
    {
        public string id;
        public string title;
        public string description;
        public MissionType type;
        public float targetValue;
        public int rewardCoins;
        public int requiredLevel; // Mission index that must be completed first (0 = unlocked)

        public MissionData(string id, string title, string description, MissionType type,
            float targetValue, int rewardCoins, int requiredLevel)
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.type = type;
            this.targetValue = targetValue;
            this.rewardCoins = rewardCoins;
            this.requiredLevel = requiredLevel;
        }
    }
}
