using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using Firebase.Extensions;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Firebase Analytics + Crashlytics (Firebase Unity SDK 14.2.0, UPM).
    ///
    /// Behaviour:
    ///  - Initialised once at startup from GameManager.Start, alongside ads.
    ///  - If Firebase is not configured yet (no google-services.json in
    ///    Assets/), CheckAndFixDependenciesAsync reports Unavailable: we
    ///    log a warning and keep playing. Nothing here ever throws, blocks
    ///    gameplay, or blocks ads.
    ///  - All Log* / Set* helpers are static no-ops until initialisation
    ///    succeeds, so callers never need to check readiness themselves.
    ///  - Crashlytics collection is enabled only after a successful init,
    ///    so no crash data leaves the device before the project is set up.
    /// </summary>
    public class FirebaseManager : MonoBehaviour
    {
        public static FirebaseManager Instance { get; private set; }

        /// <summary>True once Firebase initialised and Analytics + Crashlytics are live.</summary>
        public bool IsReady { get; private set; }

        private FirebaseApp app;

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

        /// <summary>Starts Firebase initialisation. Safe to call repeatedly.</summary>
        public void InitializeFirebase()
        {
            if (IsReady)
            {
                return;
            }
            try
            {
                FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
                {
                    DependencyStatus status = DependencyStatus.UnavailableOther;
                    try
                    {
                        if (task.Status == TaskStatus.RanToCompletion)
                        {
                            status = task.Result;
                        }
                        else
                        {
                            Debug.LogWarning("[FirebaseManager] Dependency check did not complete: " + task.Status);
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning("[FirebaseManager] Dependency check failed (Firebase disabled): " + e.Message);
                    }

                    if (status != DependencyStatus.Available)
                    {
                        // Expected before google-services.json is added to
                        // Assets/: Firebase stays off and the game plays on.
                        Debug.LogWarning("[FirebaseManager] Firebase unavailable (" + status + "). Analytics + Crashlytics are off; add google-services.json to Assets/ to enable them.");
                        return;
                    }

                    try
                    {
                        app = FirebaseApp.DefaultInstance;
                        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                        Crashlytics.IsCrashlyticsCollectionEnabled = true;
                        IsReady = true;
                        SetSelectedCarProperty();
                        FirebaseAnalytics.LogEvent("game_start");
                        Crashlytics.Log("Firebase initialised; game started.");
                        Debug.Log("[FirebaseManager] Firebase ready (Analytics + Crashlytics).");
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning("[FirebaseManager] Firebase setup failed (disabled): " + e.Message);
                    }
                });
            }
            catch (Exception e)
            {
                Debug.LogWarning("[FirebaseManager] Firebase not available (disabled): " + e.Message);
            }
        }

        /// <summary>Records the selected car as an Analytics user property
        /// (and a Crashlytics custom key). No-op until Firebase is ready.</summary>
        public static void SetSelectedCarProperty()
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            string carId = "velocity";
            if (SaveManager.Instance != null && SaveManager.Instance.Data != null
                && !string.IsNullOrEmpty(SaveManager.Instance.Data.selectedCarId))
            {
                carId = SaveManager.Instance.Data.selectedCarId;
            }
            FirebaseAnalytics.SetUserProperty("selected_car", carId);
            Crashlytics.SetCustomKey("selected_car", carId);
        }

        public static void LogMissionComplete(string missionId, int rewardCoins)
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            FirebaseAnalytics.LogEvent("mission_complete",
                new Parameter("mission_id", missionId),
                new Parameter("reward_coins", rewardCoins));
            Crashlytics.Log("Mission complete: " + missionId);
        }

        public static void LogInterstitialShown()
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            FirebaseAnalytics.LogEvent("interstitial_shown");
        }

        public static void LogRewardedEarned(int coins)
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            FirebaseAnalytics.LogEvent("rewarded_earned", new Parameter("coins", coins));
        }
    }
}
