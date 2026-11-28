using System;
using System.IO;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Serializable copy of the editable configuration file.
    /// Loaded from Assets/StreamingAssets/game_config.json at runtime so the
    /// user can edit values without touching code. All live advertising /
    /// publisher identifiers ship EMPTY — only Google's public TEST ids are
    /// used until the user enters their own live ids.
    /// </summary>
    [Serializable]
    public class GameConfigData
    {
        // Google test ids (official, public). Used by default.
        public string testAdmobAppId = "ca-app-pub-3940256099942544~3347511713";
        public string testBannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
        public string testInterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
        public string testRewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

        // LIVE ids — MUST be entered manually by the user. Leave empty to
        // keep using test ads. Never ship a build with live ids for testing.
        public bool useLiveAdIds = false;
        public string liveAdmobAppId = "";
        public string liveBannerAdUnitId = "";
        public string liveInterstitialAdUnitId = "";
        public string liveRewardedAdUnitId = "";

        // Ad formats — user decision 2026-11-28: NO banner ads.
        // Only interstitial + rewarded ads are used. Set to true only if
        // the user later asks for banner ads back.
        public bool enableBannerAds = false;

        // Publisher / store identity — PLACEHOLDERS. MUST be replaced
        // manually by the user. Do not ship with these values.
        // (packageName is final — chosen 2026-11-28; the user delegated it.)
        public string packageName = "com.akspeedracing.app";
        public string developerName = ""; // PLACEHOLDER — enter your developer name
        public string developerEmail = ""; // PLACEHOLDER — enter your support email
        public string websiteUrl = ""; // PLACEHOLDER — enter your website
        public string supportEmail = ""; // PLACEHOLDER — enter your support email
        public string privacyPolicyUrl = ""; // PLACEHOLDER — enter your privacy policy URL

        // Gameplay / economy tuning.
        public int defaultQualityLevel = 1; // 0 Low, 1 Medium, 2 High
        public float coinMagnetRadius = 6f;
        public int rewardedAdCoinReward = 100;
        public int interstitialCooldownSeconds = 120;
        public float baseTrafficSpeedKmh = 60f;
        public float maxPlayerSpeedKmh = 250f;
    }

    /// <summary>
    /// Static access to the editable configuration. Loads
    /// StreamingAssets/game_config.json on first use; falls back to the
    /// built-in test-id defaults if the file is missing or malformed.
    /// </summary>
    public static class GameConfig
    {
        private static GameConfigData data;
        private static bool loaded;

        public static GameConfigData Data
        {
            get
            {
                if (!loaded)
                {
                    Load();
                }
                return data;
            }
        }

        public static void Load()
        {
            data = new GameConfigData();
            loaded = true;
            try
            {
                string path = Path.Combine(Application.streamingAssetsPath, "game_config.json");
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    GameConfigData parsed = JsonUtility.FromJson<GameConfigData>(json);
                    if (parsed != null)
                    {
                        data = parsed;
                    }
                }
                else
                {
                    Debug.LogWarning("[GameConfig] game_config.json not found, using built-in defaults.");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GameConfig] Failed to load game_config.json, using defaults: " + e.Message);
            }
        }

        public static void Reload()
        {
            loaded = false;
            Load();
        }

        public static string EffectiveBannerAdUnitId
        {
            get { return Data.useLiveAdIds && !string.IsNullOrEmpty(Data.liveBannerAdUnitId) ? Data.liveBannerAdUnitId : Data.testBannerAdUnitId; }
        }

        public static string EffectiveInterstitialAdUnitId
        {
            get { return Data.useLiveAdIds && !string.IsNullOrEmpty(Data.liveInterstitialAdUnitId) ? Data.liveInterstitialAdUnitId : Data.testInterstitialAdUnitId; }
        }

        public static string EffectiveRewardedAdUnitId
        {
            get { return Data.useLiveAdIds && !string.IsNullOrEmpty(Data.liveRewardedAdUnitId) ? Data.liveRewardedAdUnitId : Data.testRewardedAdUnitId; }
        }

        public static bool UsingLiveAds
        {
            get { return Data.useLiveAdIds && (!string.IsNullOrEmpty(Data.liveInterstitialAdUnitId) || !string.IsNullOrEmpty(Data.liveRewardedAdUnitId)); }
        }
    }
}
