using System;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// 7-day daily reward cycle. One claim per calendar day; the streak
    /// grows while the player returns daily and resets if a day is missed.
    /// Day 7 pays 500 coins and unlocks the Falcon GT car.
    /// </summary>
    public class DailyRewardManager : MonoBehaviour
    {
        public static DailyRewardManager Instance { get; private set; }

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

        public bool CanClaimToday()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            return SaveManager.Instance.Data.lastDailyRewardDate != today;
        }

        /// <summary>Current streak day (1-7) for today's claim.</summary>
        public int TodayRewardDay()
        {
            SaveData data = SaveManager.Instance.Data;
            if (string.IsNullOrEmpty(data.lastDailyRewardDate))
            {
                return 1;
            }
            DateTime last;
            if (!DateTime.TryParse(data.lastDailyRewardDate, out last))
            {
                return 1;
            }
            int daysSince = (DateTime.Today - last.Date).Days;
            if (daysSince <= 0) return data.dailyRewardStreak; // Already claimed today.
            if (daysSince == 1) return Mathf.Clamp(data.dailyRewardStreak + 1, 1, 7);
            return 1; // Missed a day: streak resets.
        }

        public int TodayRewardCoins()
        {
            return GameData.DailyRewardCoins[TodayRewardDay() - 1];
        }

        public void ClaimToday()
        {
            if (!CanClaimToday())
            {
                UIManager.Instance.ShowToast("You already claimed today's reward. Come back tomorrow!");
                return;
            }

            int day = TodayRewardDay();
            int coins = GameData.DailyRewardCoins[day - 1];
            SaveData data = SaveManager.Instance.Data;
            data.dailyRewardStreak = day;
            data.lastDailyRewardDate = DateTime.Today.ToString("yyyy-MM-dd");
            SaveManager.Instance.AddCoins(coins);

            string message = "Day " + day + " reward: +" + coins + " coins!";
            if (day == 7)
            {
                SaveManager.Instance.UnlockCar(GameData.DailyRewardDay7CarId);
                message += " Falcon GT unlocked!";
            }
            UIManager.Instance.ShowToast(message);
            AudioManager.Instance.PlayWin();
            SaveManager.Instance.Save();
        }
    }
}
