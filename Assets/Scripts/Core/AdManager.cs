using System;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;

namespace AKSpeedRacing
{
    /// <summary>
    /// AdMob integration via the official Google Mobile Ads Unity plugin
    /// (com.google.ads.mobile 10.5.0, installed from OpenUPM) and the UMP
    /// consent SDK (GoogleMobileAds.Ump).
    ///
    /// Policy rules enforced here:
    ///  - NO banner ads (user decision 2026-11-28). Banner code is kept
    ///    behind the enableBannerAds config flag and is OFF by default, so
    ///    no banner is ever created, loaded or shown.
    ///  - Interstitials only at natural breaks, never during gameplay or
    ///    at launch, with a cooldown between shows.
    ///  - Rewarded ads are opt-in; coins are granted ONLY inside the
    ///    official OnUserEarnedReward callback.
    ///  - Nothing is ever shown unless it has successfully loaded.
    ///  - All load/show failures are handled and logged, never crash.
    ///
    /// Live ad unit ids ship EMPTY in game_config.json. Until the user
    /// enters their own live ids, only Google's official TEST ids are used.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        private BannerView bannerView;
        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;

        private bool isInitialized;
        private bool isInitializing;
        private float lastInterstitialTime = -1000f;
        private Action<int> pendingRewardCallback;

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

        // ---- Consent + initialisation ----

        public void InitializeAds()
        {
            if (isInitialized || isInitializing)
            {
                return;
            }
            isInitializing = true;

            // UMP: ask the SDK whether consent is required in this region,
            // then show the consent form only if required. (Unity plugin API:
            // ConsentInformation.Update — RequestConsentInfoUpdate is the
            // Android native name and does not exist in the Unity plugin.)
            ConsentInformation.Update(
                new ConsentRequestParameters(),
                (FormError consentError) =>
                {
                    if (consentError != null)
                    {
                        Debug.LogWarning("[AdManager] Consent info update failed: " + consentError.Message);
                        FinishInitialization();
                        return;
                    }

                    // LoadAndShowConsentFormIfRequired no-ops when no form is
                    // required, so call it unconditionally.
                    ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
                    {
                        if (formError != null)
                        {
                            Debug.LogWarning("[AdManager] Consent form error: " + formError.Message);
                        }
                        else
                        {
                            SaveManager.Instance.Data.consentCompleted = true;
                            SaveManager.Instance.Save();
                        }
                        FinishInitialization();
                    });
                });
        }

        private void FinishInitialization()
        {
            MobileAds.Initialize((InitializationStatus status) =>
            {
                isInitialized = true;
                isInitializing = false;
                Debug.Log("[AdManager] MobileAds initialised. Live ids: " + GameConfig.UsingLiveAds);
                if (GameConfig.Data.enableBannerAds)
                {
                    LoadBanner();
                }
                LoadInterstitial();
                LoadRewarded();
            });
        }

        /// <summary>Privacy options entry point (Settings screen). Shows the
        /// UMP privacy options form when one is available.</summary>
        public void ShowPrivacyOptions()
        {
            ConsentForm.ShowPrivacyOptionsForm((FormError error) =>
            {
                if (error != null)
                {
                    Debug.LogWarning("[AdManager] Privacy options form error: " + error.Message);
                    UIManager.Instance.ShowToast("Privacy options are not available right now.");
                }
            });
        }

        private AdRequest BuildRequest()
        {
            return new AdRequest();
        }

        // ---- Banner ----

        public void LoadBanner()
        {
            if (!GameConfig.Data.enableBannerAds)
            {
                return; // Banner ads are disabled by user decision (2026-11-28).
            }
            if (!isInitialized) return;
            DestroyBanner();

            bannerView = new BannerView(GameConfig.EffectiveBannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
            bannerView.OnBannerAdLoaded += () => Debug.Log("[AdManager] Banner loaded.");
            bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
            {
                Debug.LogWarning("[AdManager] Banner failed to load: " + error.GetMessage());
            };
            bannerView.LoadAd(BuildRequest());
        }

        public void ShowBanner()
        {
            if (!GameConfig.Data.enableBannerAds)
            {
                return; // Banner ads are disabled by user decision (2026-11-28).
            }
            if (bannerView != null)
            {
                bannerView.Show();
            }
        }

        public void HideBanner()
        {
            if (bannerView != null)
            {
                bannerView.Hide();
            }
        }

        private void DestroyBanner()
        {
            if (bannerView != null)
            {
                bannerView.Destroy();
                bannerView = null;
            }
        }

        // ---- Interstitial ----

        public bool IsInterstitialLoaded
        {
            get { return interstitialAd != null && interstitialAd.CanShowAd(); }
        }

        public void LoadInterstitial()
        {
            if (!isInitialized) return;

            InterstitialAd.Load(GameConfig.EffectiveInterstitialAdUnitId, BuildRequest(),
                (InterstitialAd ad, LoadAdError error) =>
                {
                    if (error != null || ad == null)
                    {
                        Debug.LogWarning("[AdManager] Interstitial failed to load: " + (error != null ? error.GetMessage() : "null ad"));
                        return;
                    }
                    interstitialAd = ad;
                    interstitialAd.OnAdFullScreenContentClosed += () =>
                    {
                        interstitialAd = null;
                        LoadInterstitial(); // Preload the next one.
                    };
                    interstitialAd.OnAdFullScreenContentFailed += (AdError adError) =>
                    {
                        Debug.LogWarning("[AdManager] Interstitial failed to show: " + adError.GetMessage());
                        interstitialAd = null;
                        LoadInterstitial();
                    };
                    Debug.Log("[AdManager] Interstitial loaded.");
                });
        }

        /// <summary>
        /// Shows an interstitial ONLY at a natural break (mission complete /
        /// game over), never during gameplay, and only if the cooldown has
        /// elapsed. Returns true if an ad was shown.
        /// </summary>
        public bool TryShowInterstitialAtBreak()
        {
            if (!IsInterstitialLoaded)
            {
                return false;
            }
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
            {
                return false; // Never during active gameplay.
            }
            if (Time.realtimeSinceStartup - lastInterstitialTime < GameConfig.Data.interstitialCooldownSeconds)
            {
                return false;
            }
            lastInterstitialTime = Time.realtimeSinceStartup;
            interstitialAd.Show();
            FirebaseManager.LogInterstitialShown();
            return true;
        }

        // ---- Rewarded ----

        public bool IsRewardedLoaded
        {
            get { return rewardedAd != null && rewardedAd.CanShowAd(); }
        }

        public void LoadRewarded()
        {
            if (!isInitialized) return;

            RewardedAd.Load(GameConfig.EffectiveRewardedAdUnitId, BuildRequest(),
                (RewardedAd ad, LoadAdError error) =>
                {
                    if (error != null || ad == null)
                    {
                        Debug.LogWarning("[AdManager] Rewarded failed to load: " + (error != null ? error.GetMessage() : "null ad"));
                        return;
                    }
                    rewardedAd = ad;
                    rewardedAd.OnAdFullScreenContentClosed += () =>
                    {
                        rewardedAd = null;
                        pendingRewardCallback = null;
                        LoadRewarded(); // Preload the next one.
                    };
                    rewardedAd.OnAdFullScreenContentFailed += (AdError adError) =>
                    {
                        Debug.LogWarning("[AdManager] Rewarded failed to show: " + adError.GetMessage());
                        rewardedAd = null;
                        pendingRewardCallback = null;
                        LoadRewarded();
                    };
                    Debug.Log("[AdManager] Rewarded loaded.");
                });
        }

        /// <summary>
        /// Shows an opt-in rewarded ad. The coin reward is granted ONLY
        /// inside the official OnUserEarnedReward callback — never for a
        /// click, and never if the ad is closed early.
        /// </summary>
        public bool TryShowRewarded(Action<int> onRewardEarned)
        {
            if (!IsRewardedLoaded)
            {
                UIManager.Instance.ShowToast("Reward video is not ready yet. Please try again in a moment.");
                return false;
            }
            pendingRewardCallback = onRewardEarned;
            rewardedAd.Show((Reward reward) =>
            {
                int amount = (int)reward.Amount;
                if (amount <= 0)
                {
                    amount = GameConfig.Data.rewardedAdCoinReward;
                }
                Debug.Log("[AdManager] Reward earned: " + amount + " coins.");
                FirebaseManager.LogRewardedEarned(amount);
                if (pendingRewardCallback != null)
                {
                    pendingRewardCallback.Invoke(amount);
                }
                pendingRewardCallback = null;
            });
            return true;
        }

        private void OnDestroy()
        {
            DestroyBanner();
        }
    }
}
