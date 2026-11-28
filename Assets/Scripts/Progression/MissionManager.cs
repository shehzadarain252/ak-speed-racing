using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// 20-mission chain. Missions unlock in order; completing one grants
    /// its coin reward and unlocks the next. Race results are recorded
    /// here by RaceManager and checked against the current mission.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        public string CurrentMissionId { get; private set; }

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

        public MissionData GetCurrentMission()
        {
            if (string.IsNullOrEmpty(CurrentMissionId)) return null;
            return GameData.GetMission(CurrentMissionId);
        }

        public bool IsMissionUnlocked(string missionId)
        {
            MissionData mission = GameData.GetMission(missionId);
            if (mission == null) return false;
            if (mission.requiredLevel == 0) return true;
            // requiredLevel = index of the mission that must be completed first.
            MissionData required = GameData.GetMissionByIndex(mission.requiredLevel - 1);
            return required != null && SaveManager.Instance.IsMissionCompleted(required.id);
        }

        public void StartMission(string missionId)
        {
            if (!IsMissionUnlocked(missionId))
            {
                UIManager.Instance.ShowToast("Complete the previous mission to unlock this one.");
                return;
            }
            CurrentMissionId = missionId;
            GameManager.Instance.LoadRace(missionId, false);
        }

        public void StartNextMission()
        {
            MissionData current = GetCurrentMission();
            if (current == null)
            {
                GameManager.Instance.LoadMainMenu();
                return;
            }
            int index = -1;
            for (int i = 0; i < GameData.Missions.Length; i++)
            {
                if (GameData.Missions[i].id == current.id)
                {
                    index = i;
                    break;
                }
            }
            if (index >= 0 && index + 1 < GameData.Missions.Length)
            {
                StartMission(GameData.Missions[index + 1].id);
            }
            else
            {
                UIManager.Instance.ShowToast("You completed all 20 missions! Try Endless mode.");
                GameManager.Instance.LoadMainMenu();
            }
        }

        /// <summary>
        /// Called by RaceManager when a race ends. Records the best result
        /// and, if the mission objective was met, completes the mission and
        /// pays the reward.
        /// </summary>
        public void RecordRaceResult(MissionData mission, float distance, int coins, int nearMisses,
            int nitroUses, float topSpeed, int score, bool endlessMode, bool crashed)
        {
            if (mission == null) return;

            float achieved = 0f;
            switch (mission.type)
            {
                case MissionType.Distance:
                case MissionType.EndlessDistance:
                    achieved = distance;
                    break;
                case MissionType.CollectCoins:
                    achieved = coins;
                    break;
                case MissionType.NearMiss:
                    achieved = nearMisses;
                    break;
                case MissionType.UseNitro:
                    achieved = nitroUses;
                    break;
                case MissionType.ReachSpeed:
                    achieved = topSpeed;
                    break;
                case MissionType.FinishWithoutCrash:
                    achieved = crashed ? 0f : distance;
                    break;
                case MissionType.ReachScore:
                    achieved = score;
                    break;
                default:
                    achieved = 0f;
                    break;
            }

            SaveManager.Instance.SetMissionBest(mission.id, achieved);

            bool completed = false;
            switch (mission.type)
            {
                case MissionType.EndlessDistance:
                    completed = endlessMode && distance >= mission.targetValue;
                    break;
                case MissionType.FinishWithoutCrash:
                    completed = !crashed && distance >= mission.targetValue;
                    break;
                default:
                    completed = achieved >= mission.targetValue;
                    break;
            }

            if (completed && !SaveManager.Instance.IsMissionCompleted(mission.id))
            {
                SaveManager.Instance.CompleteMission(mission.id);
                SaveManager.Instance.AddCoins(mission.rewardCoins);
                FirebaseManager.LogMissionComplete(mission.id, mission.rewardCoins);
                UIManager.Instance.ShowToast("Mission complete! +" + mission.rewardCoins + " coins.");
            }
        }
    }
}
