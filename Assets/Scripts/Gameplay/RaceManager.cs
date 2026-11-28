using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Owns one race session: start/pause/resume/restart, mission tracking,
    /// coin/score/distance accumulation, crash handling and reward payout.
    /// Lives in the Race scene; the player car, track and traffic report here.
    /// </summary>
    public class RaceManager : MonoBehaviour
    {
        public static RaceManager Instance { get; private set; }

        public bool IsPlaying { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsEndlessMode { get; private set; }
        public MissionData CurrentMission { get; private set; }

        public float DistanceM { get; private set; }
        public int CoinsCollected { get; private set; }
        public int Score { get; private set; }
        public float SpeedKmh { get; private set; }
        public int NearMisses { get; private set; }
        public int NitroUses { get; private set; }
        public float TopSpeedKmh { get; private set; }
        public bool Crashed { get; private set; }

        private CarController playerCar;
        private float scoreTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            playerCar = FindObjectOfType<CarController>();
            IsEndlessMode = GameManager.Instance != null && GameManager.Instance.PendingEndlessMode;
            if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.PendingMissionId))
            {
                CurrentMission = GameData.GetMission(GameManager.Instance.PendingMissionId);
            }
            UIManager.Instance.ShowScreen(ScreenType.RaceHUD);
            if (CurrentMission != null)
            {
                UIManager.Instance.SetHUDMission("Mission: " + CurrentMission.title + " — " + CurrentMission.description);
            }
            else
            {
                UIManager.Instance.SetHUDMission("Endless Mode — drive as far as you can!");
            }
            StartRace();
        }

        public void StartRace()
        {
            DistanceM = 0f;
            CoinsCollected = 0;
            Score = 0;
            SpeedKmh = 0f;
            NearMisses = 0;
            NitroUses = 0;
            TopSpeedKmh = 0f;
            Crashed = false;
            IsPlaying = true;
            IsPaused = false;
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Playing);
            if (playerCar != null) playerCar.ResetCar();
            UIManager.Instance.ShowScreen(ScreenType.RaceHUD);
            UpdateHUD();
        }

        private void Update()
        {
            if (!IsPlaying || IsPaused) return;

            SpeedKmh = playerCar != null ? playerCar.CurrentSpeedKmh : 0f;
            if (SpeedKmh > TopSpeedKmh) TopSpeedKmh = SpeedKmh;

            DistanceM += SpeedKmh / 3.6f * Time.deltaTime;

            // Score trickles with speed and distance.
            scoreTimer += Time.deltaTime;
            if (scoreTimer >= 0.5f)
            {
                scoreTimer = 0f;
                Score += Mathf.RoundToInt(SpeedKmh * 0.05f) + 1;
            }

            if (CurrentMission != null)
            {
                CheckMissionProgress();
            }
            UpdateHUD();
        }

        private void UpdateHUD()
        {
            UIManager.Instance.SetHUDSpeed(SpeedKmh);
            UIManager.Instance.SetHUDDistance(DistanceM);
            UIManager.Instance.SetHUDCoins(CoinsCollected);
            UIManager.Instance.SetHUDScore(Score);
            if (playerCar != null) UIManager.Instance.SetHUDNitro(playerCar.NitroFraction);
        }

        private void CheckMissionProgress()
        {
            bool complete = false;
            switch (CurrentMission.type)
            {
                case MissionType.Distance:
                case MissionType.FinishWithoutCrash:
                    complete = DistanceM >= CurrentMission.targetValue;
                    break;
                case MissionType.CollectCoins:
                    complete = CoinsCollected >= CurrentMission.targetValue;
                    break;
                case MissionType.NearMiss:
                    complete = NearMisses >= CurrentMission.targetValue;
                    break;
                case MissionType.UseNitro:
                    complete = NitroUses >= CurrentMission.targetValue;
                    break;
                case MissionType.ReachSpeed:
                    complete = TopSpeedKmh >= CurrentMission.targetValue;
                    break;
                case MissionType.ReachScore:
                    complete = Score >= CurrentMission.targetValue;
                    break;
                case MissionType.EndlessDistance:
                    complete = IsEndlessMode && DistanceM >= CurrentMission.targetValue;
                    break;
                default:
                    complete = false;
                    break;
            }
            if (complete)
            {
                LevelComplete();
            }
        }

        // ---- Events from gameplay ----

        public void OnCoinCollected(int value)
        {
            CoinsCollected += value;
            Score += value * 10;
            UpdateHUD();
        }

        public void OnNearMiss()
        {
            NearMisses++;
            Score += 50;
            UIManager.Instance.ShowToast("Near miss! +50", 1.5f);
            AudioManager.Instance.PlayNearMiss();
            UpdateHUD();
        }

        public void OnNitroUsed()
        {
            NitroUses++;
        }

        public void OnCrash()
        {
            if (!IsPlaying || Crashed) return;
            Crashed = true;
            IsPlaying = false;
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.GameOver);
            AudioManager.Instance.PlayCrash();
            AudioManager.Instance.StopEngine();
            EffectsManager.Instance.PlaySparks(playerCar != null ? playerCar.transform.position : transform.position);
            EffectsManager.Instance.ShakeCamera(0.6f, 0.5f);
            FinishRace(false);
        }

        // ---- Flow ----

        public void PauseRace()
        {
            if (!IsPlaying || IsPaused) return;
            IsPaused = true;
            Time.timeScale = 0f;
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Paused);
            UIManager.Instance.ShowScreen(ScreenType.Pause);
        }

        public void ResumeRace()
        {
            if (!IsPaused) return;
            IsPaused = false;
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Playing);
            UIManager.Instance.ShowScreen(ScreenType.RaceHUD);
        }

        public void RestartRace()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadRace(GameManager.Instance.PendingMissionId, GameManager.Instance.PendingEndlessMode);
            }
            else
            {
                StartRace();
            }
        }

        public void LevelComplete()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.LevelComplete);
            AudioManager.Instance.PlayWin();
            AudioManager.Instance.StopEngine();
            EffectsManager.Instance.PlayConfetti(playerCar != null ? playerCar.transform.position + Vector3.up * 2f : transform.position);
            FinishRace(true);
        }

        private void FinishRace(bool missionComplete)
        {
            // Persist stats and pay out coins.
            SaveManager.Instance.RecordRaceResult(Score, DistanceM, CoinsCollected, NearMisses, NitroUses);
            SaveManager.Instance.AddCoins(CoinsCollected);

            if (CurrentMission != null)
            {
                MissionManager.Instance.RecordRaceResult(CurrentMission, DistanceM, CoinsCollected, NearMisses, NitroUses, TopSpeedKmh, Score, IsEndlessMode, Crashed);
            }
            AchievementManager.Instance.EvaluateAfterRace(Score, DistanceM, TopSpeedKmh);

            string stats = "Distance: " + Mathf.RoundToInt(DistanceM) + " m\n"
                + "Coins: " + CoinsCollected + "\n"
                + "Score: " + Score + "\n"
                + "Top speed: " + Mathf.RoundToInt(TopSpeedKmh) + " km/h\n"
                + "Near misses: " + NearMisses;

            if (missionComplete && CurrentMission != null)
            {
                UIManager.Instance.SetLevelCompleteStats(stats + "\nReward: +" + CurrentMission.rewardCoins + " coins");
                UIManager.Instance.ShowScreen(ScreenType.LevelComplete);
            }
            else
            {
                UIManager.Instance.SetGameOverStats(stats);
                UIManager.Instance.ShowScreen(ScreenType.GameOver);
            }

            // Interstitial only at this natural break, with cooldown.
            AdManager.Instance.TryShowInterstitialAtBreak();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
