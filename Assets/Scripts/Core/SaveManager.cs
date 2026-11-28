using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AKSpeedRacing
{
    [Serializable]
    public class IntEntry
    {
        public string key;
        public int value;

        public IntEntry() { }

        public IntEntry(string key, int value)
        {
            this.key = key;
            this.value = value;
        }
    }

    /// <summary>
    /// Everything persisted between sessions. JsonUtility cannot serialise
    /// dictionaries, so key/value pairs are stored as serialisable lists.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int coins = 0;
        public List<string> ownedCarIds = new List<string>();
        public string selectedCarId = "velocity";
        public List<IntEntry> engineLevels = new List<IntEntry>();
        public List<IntEntry> nitroLevels = new List<IntEntry>();
        public List<IntEntry> handlingLevels = new List<IntEntry>();
        public List<IntEntry> missionProgress = new List<IntEntry>(); // mission id -> best value x100
        public List<string> completedMissionIds = new List<string>();
        public List<string> unlockedAchievementIds = new List<string>();
        public string lastDailyRewardDate = ""; // yyyy-MM-dd
        public int dailyRewardStreak = 0;
        public int qualityLevel = 1; // 0 Low, 1 Medium, 2 High
        public float steeringSensitivity = 1f;
        public bool vibrationEnabled = true;
        public bool tiltSteeringEnabled = false;
        public int bestScore = 0;
        public float bestDistance = 0f;
        public int totalRaces = 0;
        public int totalCoinsCollected = 0;
        public int totalNearMisses = 0;
        public int totalNitroUses = 0;
        public float totalDistance = 0f;
        public bool consentCompleted = false;
        public bool privacyPolicyAccepted = false;
    }

    /// <summary>
    /// Singleton save system. JSON file in Application.persistentDataPath.
    /// Every mutating method auto-saves, so progress is never lost on crash.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        public const string SaveFileName = "save.json";

        public SaveData Data { get; private set; }

        private string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, SaveFileName); }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Data = new SaveData();
        }

        public void Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    SaveData loaded = JsonUtility.FromJson<SaveData>(json);
                    if (loaded != null)
                    {
                        Data = loaded;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[SaveManager] Load failed, using defaults: " + e.Message);
                Data = new SaveData();
            }
            EnsureDefaults();
            ApplyQuality();
        }

        private void EnsureDefaults()
        {
            if (Data.ownedCarIds == null) Data.ownedCarIds = new List<string>();
            if (!Data.ownedCarIds.Contains("velocity"))
            {
                Data.ownedCarIds.Insert(0, "velocity");
            }
            if (string.IsNullOrEmpty(Data.selectedCarId))
            {
                Data.selectedCarId = "velocity";
            }
            if (Data.engineLevels == null) Data.engineLevels = new List<IntEntry>();
            if (Data.nitroLevels == null) Data.nitroLevels = new List<IntEntry>();
            if (Data.handlingLevels == null) Data.handlingLevels = new List<IntEntry>();
            if (Data.missionProgress == null) Data.missionProgress = new List<IntEntry>();
            if (Data.completedMissionIds == null) Data.completedMissionIds = new List<string>();
            if (Data.unlockedAchievementIds == null) Data.unlockedAchievementIds = new List<string>();
            Data.steeringSensitivity = Mathf.Clamp(Data.steeringSensitivity, 0.5f, 2f);
            Data.qualityLevel = Mathf.Clamp(Data.qualityLevel, 0, 2);
        }

        public void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(Data, true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[SaveManager] Save failed: " + e.Message);
            }
        }

        // ---- Coins ----

        public bool HasCoins(int amount)
        {
            return Data.coins >= amount;
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Data.coins += amount;
            Data.totalCoinsCollected += amount;
            Save();
        }

        public bool SpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (Data.coins < amount) return false;
            Data.coins -= amount;
            Save();
            return true;
        }

        // ---- Cars ----

        public bool OwnsCar(string carId)
        {
            return Data.ownedCarIds.Contains(carId);
        }

        public void UnlockCar(string carId)
        {
            if (!Data.ownedCarIds.Contains(carId))
            {
                Data.ownedCarIds.Add(carId);
                Save();
            }
        }

        public void SelectCar(string carId)
        {
            if (OwnsCar(carId))
            {
                Data.selectedCarId = carId;
                Save();
                FirebaseManager.SetSelectedCarProperty();
            }
        }

        // ---- Upgrades (0-5 per car per category) ----

        public int GetUpgradeLevel(List<IntEntry> list, string carId)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].key == carId) return list[i].value;
            }
            return 0;
        }

        public void SetUpgradeLevel(List<IntEntry> list, string carId, int level)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].key == carId)
                {
                    list[i].value = level;
                    Save();
                    return;
                }
            }
            list.Add(new IntEntry(carId, level));
            Save();
        }

        public int GetEngineLevel(string carId) { return GetUpgradeLevel(Data.engineLevels, carId); }
        public int GetNitroLevel(string carId) { return GetUpgradeLevel(Data.nitroLevels, carId); }
        public int GetHandlingLevel(string carId) { return GetUpgradeLevel(Data.handlingLevels, carId); }

        // ---- Missions ----

        public bool IsMissionCompleted(string missionId)
        {
            return Data.completedMissionIds.Contains(missionId);
        }

        public void CompleteMission(string missionId)
        {
            if (!Data.completedMissionIds.Contains(missionId))
            {
                Data.completedMissionIds.Add(missionId);
                Save();
            }
        }

        public float GetMissionBest(string missionId)
        {
            for (int i = 0; i < Data.missionProgress.Count; i++)
            {
                if (Data.missionProgress[i].key == missionId)
                {
                    return Data.missionProgress[i].value / 100f;
                }
            }
            return 0f;
        }

        public void SetMissionBest(string missionId, float value)
        {
            int stored = Mathf.RoundToInt(value * 100f);
            for (int i = 0; i < Data.missionProgress.Count; i++)
            {
                if (Data.missionProgress[i].key == missionId)
                {
                    if (stored > Data.missionProgress[i].value)
                    {
                        Data.missionProgress[i].value = stored;
                        Save();
                    }
                    return;
                }
            }
            Data.missionProgress.Add(new IntEntry(missionId, stored));
            Save();
        }

        // ---- Achievements ----

        public bool IsAchievementUnlocked(string achievementId)
        {
            return Data.unlockedAchievementIds.Contains(achievementId);
        }

        public void UnlockAchievement(string achievementId)
        {
            if (!Data.unlockedAchievementIds.Contains(achievementId))
            {
                Data.unlockedAchievementIds.Add(achievementId);
                Save();
            }
        }

        // ---- Settings ----

        public void SetQualityLevel(int level)
        {
            Data.qualityLevel = Mathf.Clamp(level, 0, 2);
            ApplyQuality();
            Save();
        }

        public void ApplyQuality()
        {
            QualitySettings.SetQualityLevel(Data.qualityLevel, true);
        }

        public void SetSteeringSensitivity(float value)
        {
            Data.steeringSensitivity = Mathf.Clamp(value, 0.5f, 2f);
            Save();
        }

        public void SetVibration(bool enabled)
        {
            Data.vibrationEnabled = enabled;
            Save();
        }

        public void SetTiltSteering(bool enabled)
        {
            Data.tiltSteeringEnabled = enabled;
            Save();
        }

        // ---- Race stats ----

        public void RecordRaceResult(int score, float distance, int coinsCollected, int nearMisses, int nitroUses)
        {
            Data.totalRaces++;
            Data.totalDistance += distance;
            Data.totalNearMisses += nearMisses;
            Data.totalNitroUses += nitroUses;
            if (score > Data.bestScore) Data.bestScore = score;
            if (distance > Data.bestDistance) Data.bestDistance = distance;
            Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }
    }
}
