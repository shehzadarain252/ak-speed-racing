namespace AKSpeedRacing
{
    /// <summary>
    /// Static game tables: 6 cars, 20 missions, 12 achievements, upgrade
    /// costs and the 7-day daily reward cycle. All real data — no placeholders.
    /// </summary>
    public static class GameData
    {
        public static readonly CarData[] Cars = new CarData[]
        {
            new CarData("velocity",   "Velocity",   0,     160f, 6f, 6f, 5f, "#D7263D", true),
            new CarData("falcon_gt",  "Falcon GT",  1500,  180f, 7f, 7f, 6f, "#1B6FD0", false),
            new CarData("thunder_x",  "Thunder X",  4000,  200f, 7f, 8f, 7f, "#F2A007", false),
            new CarData("night_hawk", "Night Hawk", 8000,  215f, 8f, 8f, 8f, "#23272E", false),
            new CarData("apex_r",     "Apex R",     15000, 230f, 9f, 9f, 9f, "#0E9F6E", false),
            new CarData("phantom_s",  "Phantom S",  30000, 250f, 10f, 10f, 10f, "#7C3AED", false)
        };

        // Upgrade cost per level (levels 1-5). Index 0 is unused (level 0 = stock).
        public static readonly int[] EngineUpgradeCosts = new int[] { 0, 500, 1000, 2000, 4000, 8000 };
        public static readonly int[] NitroUpgradeCosts = new int[] { 0, 400, 800, 1600, 3200, 6400 };
        public static readonly int[] HandlingUpgradeCosts = new int[] { 0, 400, 800, 1600, 3200, 6400 };
        public const int MaxUpgradeLevel = 5;

        // Upgrade effect per level: +4% top speed (engine), +8% nitro power/duration, +6% handling.
        public const float EngineSpeedBonusPerLevel = 0.04f;
        public const float NitroBonusPerLevel = 0.08f;
        public const float HandlingBonusPerLevel = 0.06f;

        public static readonly MissionData[] Missions = new MissionData[]
        {
            new MissionData("m01", "First Drive", "Drive 500 m in one race.", MissionType.Distance, 500f, 100, 0),
            new MissionData("m02", "Coin Collector", "Collect 10 coins in one race.", MissionType.CollectCoins, 10f, 150, 1),
            new MissionData("m03", "Kilometre Club", "Drive 1000 m in one race.", MissionType.Distance, 1000f, 200, 2),
            new MissionData("m04", "Close Call", "Perform 3 near misses in one race.", MissionType.NearMiss, 3f, 200, 3),
            new MissionData("m05", "Need for Speed", "Reach 150 km/h in a race.", MissionType.ReachSpeed, 150f, 250, 4),
            new MissionData("m06", "Nitro Rookie", "Use nitro 3 times in one race.", MissionType.UseNitro, 3f, 250, 5),
            new MissionData("m07", "Treasure Run", "Collect 25 coins in one race.", MissionType.CollectCoins, 25f, 300, 6),
            new MissionData("m08", "Long Haul", "Drive 2000 m in one race.", MissionType.Distance, 2000f, 350, 7),
            new MissionData("m09", "Daredevil", "Perform 5 near misses in one race.", MissionType.NearMiss, 5f, 350, 8),
            new MissionData("m10", "Speed Demon", "Reach 180 km/h in a race.", MissionType.ReachSpeed, 180f, 400, 9),
            new MissionData("m11", "Clean Driver", "Drive 1500 m without crashing.", MissionType.FinishWithoutCrash, 1500f, 400, 10),
            new MissionData("m12", "Score Hunter", "Score 1000 points in one race.", MissionType.ReachScore, 1000f, 450, 11),
            new MissionData("m13", "Nitro Master", "Use nitro 5 times in one race.", MissionType.UseNitro, 5f, 450, 12),
            new MissionData("m14", "Coin Rush", "Collect 50 coins in one race.", MissionType.CollectCoins, 50f, 500, 13),
            new MissionData("m15", "Marathon", "Drive 5000 m in one race.", MissionType.Distance, 5000f, 600, 14),
            new MissionData("m16", "Top Speed", "Reach 200 km/h in a race.", MissionType.ReachSpeed, 200f, 600, 15),
            new MissionData("m17", "Risk Taker", "Perform 10 near misses in one race.", MissionType.NearMiss, 10f, 700, 16),
            new MissionData("m18", "High Scorer", "Score 5000 points in one race.", MissionType.ReachScore, 5000f, 700, 17),
            new MissionData("m19", "Endless Legend", "Drive 5000 m in Endless mode.", MissionType.EndlessDistance, 5000f, 800, 18),
            new MissionData("m20", "Coin King", "Collect 100 coins in one race.", MissionType.CollectCoins, 100f, 1000, 19)
        };

        public static readonly AchievementData[] Achievements = new AchievementData[]
        {
            new AchievementData("first_race", "First Race", "Finish your first race.", "trophy", 50),
            new AchievementData("ten_races", "Regular Racer", "Finish 10 races.", "trophy", 200),
            new AchievementData("fifty_races", "Road Veteran", "Finish 50 races.", "trophy", 500),
            new AchievementData("coins_1000", "Coin Hoarder", "Collect 1000 coins in total.", "coin", 150),
            new AchievementData("coins_10000", "Coin Millionaire", "Collect 10000 coins in total.", "coin", 500),
            new AchievementData("distance_5000", "Long Distance", "Drive 5000 m in total.", "road", 150),
            new AchievementData("distance_50000", "Globe Trotter", "Drive 50000 m in total.", "road", 400),
            new AchievementData("first_car", "New Wheels", "Unlock your second car.", "car", 200),
            new AchievementData("all_cars", "Full Garage", "Unlock all 6 cars.", "car", 1000),
            new AchievementData("near_miss_100", "Close Shave", "Perform 100 near misses in total.", "bolt", 300),
            new AchievementData("nitro_master", "Nitro Master", "Use nitro 100 times in total.", "flame", 300),
            new AchievementData("speed_200", "Speed King", "Reach 200 km/h.", "speed", 300),
            new AchievementData("score_10000", "Score Legend", "Score 10000 points in one race.", "star", 500)
        };

        // 7-day daily reward cycle (coins). Day 7 also unlocks the Falcon GT.
        public static readonly int[] DailyRewardCoins = new int[] { 100, 150, 200, 250, 300, 400, 500 };
        public const string DailyRewardDay7CarId = "falcon_gt";

        public static CarData GetCar(string id)
        {
            for (int i = 0; i < Cars.Length; i++)
            {
                if (Cars[i].id == id)
                {
                    return Cars[i];
                }
            }
            return Cars[0];
        }

        public static MissionData GetMission(string id)
        {
            for (int i = 0; i < Missions.Length; i++)
            {
                if (Missions[i].id == id)
                {
                    return Missions[i];
                }
            }
            return null;
        }

        public static MissionData GetMissionByIndex(int index)
        {
            if (index < 0 || index >= Missions.Length)
            {
                return null;
            }
            return Missions[index];
        }
    }
}
