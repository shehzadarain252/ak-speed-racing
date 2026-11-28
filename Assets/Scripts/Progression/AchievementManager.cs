using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// 13 achievements. Unlocking one grants its coin reward, shows a
    /// toast and persists the unlock. Evaluated after every race and when
    /// cars are unlocked.
    /// </summary>
    public class AchievementManager : MonoBehaviour
    {
        public static AchievementManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool Unlock(string achievementId)
        {
            AchievementData data = null;
            for (int i = 0; i < GameData.Achievements.Length; i++)
            {
                if (GameData.Achievements[i].id == achievementId)
                {
                    data = GameData.Achievements[i];
                    break;
                }
            }
            if (data == null) return false;
            if (SaveManager.Instance.IsAchievementUnlocked(achievementId)) return false;

            SaveManager.Instance.UnlockAchievement(achievementId);
            SaveManager.Instance.AddCoins(data.rewardCoins);
            UIManager.Instance.ShowToast("Achievement: " + data.title + "! +" + data.rewardCoins + " coins");
            AudioManager.Instance.PlayWin();
            return true;
        }

        public void EvaluateAfterRace(int score, float distance, float topSpeed)
        {
            SaveData data = SaveManager.Instance.Data;

            if (data.totalRaces >= 1) Unlock("first_race");
            if (data.totalRaces >= 10) Unlock("ten_races");
            if (data.totalRaces >= 50) Unlock("fifty_races");
            if (data.totalCoinsCollected >= 1000) Unlock("coins_1000");
            if (data.totalCoinsCollected >= 10000) Unlock("coins_10000");
            if (data.totalDistance >= 5000f) Unlock("distance_5000");
            if (data.totalDistance >= 50000f) Unlock("distance_50000");
            if (data.totalNearMisses >= 100) Unlock("near_miss_100");
            if (data.totalNitroUses >= 100) Unlock("nitro_master");
            if (topSpeed >= 200f) Unlock("speed_200");
            if (score >= 10000) Unlock("score_10000");
        }

        public void CheckCarAchievements()
        {
            if (SaveManager.Instance.Data.ownedCarIds.Count >= 2) Unlock("first_car");
            if (SaveManager.Instance.Data.ownedCarIds.Count >= GameData.Cars.Length) Unlock("all_cars");
        }
    }
}
