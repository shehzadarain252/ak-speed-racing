using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Crashlytics;
using Firebase.Extensions;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Firebase Crashlytics only (Firebase Unity SDK 12.0.0, UPM).
    ///
    /// NOTE (2026-11-28): Firebase Analytics is TEMPORARILY REMOVED.
    /// Its Android library (play-services-measurement-api 22.0.0) cannot be
    /// dexed by the R8/D8 bundled with AGP 7.5.1 (Unity 2022.3): the build
    /// fails at :launcher:mergeExtDexRelease with
    /// 'ERROR:D8: com.android.tools.r8.kotlin.H' + StackOverflowError, and
    /// no stack/heap setting fixes it (Unity hardcodes the Gradle JVM args
    /// and the env var does not reach the build container's daemon).
    /// Crashlytics does NOT depend on the measurement library, so it dexes
    /// fine. Analytics will be re-added once the D8 issue is resolved
    /// (e.g. a newer AGP/R8) — the event helper names below are kept so
    /// callers do not change; they just log to Crashlytics for now.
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

        /// <summary>True once Firebase initialised and Crashlytics is live.</summary>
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
                        Debug.LogWarning("[FirebaseManager] Firebase unavailable (" + status + "). Crashlytics is off; add google-services.json to Assets/ to enable it.");
                        return;
                    }

                    try
                    {
                        app = FirebaseApp.DefaultInstance;
                        Crashlytics.IsCrashlyticsCollectionEnabled = true;
                        IsReady = true;
                        SetSelectedCarProperty();
                        Crashlytics.Log("Firebase initialised; game started.");
                        Debug.Log("[FirebaseManager] Firebase ready (Crashlytics).");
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

        /// <summary>Records the selected car as a Crashlytics custom key.
        /// No-op until Firebase is ready.</summary>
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
            Crashlytics.SetCustomKey("selected_car", carId);
        }

        public static void LogMissionComplete(string missionId, int rewardCoins)
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            Crashlytics.Log("Mission complete: " + missionId + " (+" + rewardCoins + " coins)");
        }

        public static void LogInterstitialShown()
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            Crashlytics.Log("Interstitial shown.");
        }

        public static void LogRewardedEarned(int coins)
        {
            if (Instance == null || !Instance.IsReady)
            {
                return;
            }
            Crashlytics.Log("Rewarded earned: " + coins + " coins.");
        }
    }
}
