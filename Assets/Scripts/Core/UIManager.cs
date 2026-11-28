using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AKSpeedRacing
{
    public enum ScreenType
    {
        Splash,
        MainMenu,
        PlayMenu,
        Garage,
        CarSelection,
        MissionSelection,
        RaceHUD,
        Pause,
        GameOver,
        LevelComplete,
        Rewards,
        Settings,
        PrivacyPolicy,
        About,
        ContactUs
    }

    /// <summary>
    /// Builds the ENTIRE UI in code on a runtime Canvas (the scenes are
    /// intentionally thin bootstraps). All 15 screens exist, are navigable
    /// and are wired to GameManager, GarageManager, MissionManager,
    /// DailyRewardManager, AdManager and RaceManager.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        public ScreenType CurrentScreen { get; private set; }

        private Canvas canvas;
        private Dictionary<ScreenType, GameObject> screens = new Dictionary<ScreenType, GameObject>();
        private GameObject toastObject;
        private Text toastText;
        private Coroutine toastCoroutine;

        // HUD references (RaceHUD screen).
        private Text hudSpeedText;
        private Text hudDistanceText;
        private Text hudCoinText;
        private Text hudScoreText;
        private Image hudNitroFill;
        private Text hudMissionText;

        // Game-over / level-complete references.
        private Text gameOverStatsText;
        private Text levelCompleteStatsText;

        private Color navy = new Color(0.059f, 0.118f, 0.227f, 1f);
        private Color gold = new Color(0.831f, 0.686f, 0.216f, 1f);
        private Color panelDark = new Color(0.09f, 0.16f, 0.30f, 0.95f);
        private Color buttonBlue = new Color(0.12f, 0.42f, 0.82f, 1f);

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

        // ================= Canvas & helpers =================

        private void EnsureCanvas()
        {
            if (canvas != null) return;

            GameObject canvasGo = new GameObject("RuntimeCanvas");
            canvasGo.transform.SetParent(transform);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            if (EventSystem.current == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.transform.SetParent(transform);
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }

        private GameObject CreatePanel(Transform parent, string name, Color color, bool fullScreen)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            if (fullScreen)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            else
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(900f, 700f);
            }
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, Color color,
            TextAnchor anchor, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos,
            Vector2 size, Action onClick, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = color;
            Button button = go.AddComponent<Button>();
            button.targetGraphic = img;
            ColorBlock colors = button.colors;
            colors.pressedColor = new Color(color.r * 0.7f, color.g * 0.7f, color.b * 0.7f, 1f);
            button.colors = colors;
            if (onClick != null)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlayClick();
                    onClick.Invoke();
                });
            }
            CreateText(go.transform, "Label", label, 36, Color.white, TextAnchor.MiddleCenter, Vector2.zero, size);
            return button;
        }

        private Button CreateHoldButton(Transform parent, string name, string label, Vector2 anchoredPos,
            Vector2 size, Action<bool> onHold, Color color)
        {
            Button button = CreateButton(parent, name, label, anchoredPos, size, null, color);
            EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();
            EventTrigger.Entry down = new EventTrigger.Entry();
            down.eventID = EventTrigger.EventTriggerType.PointerDown;
            down.callback.AddListener((data) => onHold(true));
            EventTrigger.Entry up = new EventTrigger.Entry();
            up.eventID = EventTrigger.EventTriggerType.PointerUp;
            up.callback.AddListener((data) => onHold(false));
            EventTrigger.Entry exit = new EventTrigger.Entry();
            exit.eventID = EventTrigger.EventTriggerType.PointerExit;
            exit.callback.AddListener((data) => onHold(false));
            trigger.triggers.Add(down);
            trigger.triggers.Add(up);
            trigger.triggers.Add(exit);
            return button;
        }

        private GameObject RegisterScreen(ScreenType type, GameObject panel)
        {
            panel.SetActive(false);
            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
            screens[type] = panel;
            return panel;
        }

        // ================= Build all screens =================

        public void BuildAllScreens()
        {
            EnsureCanvas();
            if (screens.Count > 0) return; // Built once (persists across scenes).

            BuildSplashScreen();
            BuildMainMenu();
            BuildPlayMenu();
            BuildGarageScreen();
            BuildCarSelectionScreen();
            BuildMissionSelectionScreen();
            BuildRaceHUD();
            BuildPauseMenu();
            BuildGameOverScreen();
            BuildLevelCompleteScreen();
            BuildRewardsScreen();
            BuildSettingsScreen();
            BuildPrivacyPolicyScreen();
            BuildAboutScreen();
            BuildContactUsScreen();
            BuildToast();
        }

        public void BuildSplashScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "SplashScreen", navy, true);
            CreateText(panel.transform, "Title", "AK SPEED RACING", 96, gold, TextAnchor.MiddleCenter, new Vector2(0, 80), new Vector2(1400, 160));
            CreateText(panel.transform, "Subtitle", "3D Arcade Racing", 44, Color.white, TextAnchor.MiddleCenter, new Vector2(0, -60), new Vector2(900, 80));
            CreateText(panel.transform, "Loading", "Loading...", 32, new Color(1, 1, 1, 0.7f), TextAnchor.MiddleCenter, new Vector2(0, -220), new Vector2(600, 60));
            RegisterScreen(ScreenType.Splash, panel);
        }

        public void BuildMainMenu()
        {
            GameObject panel = CreatePanel(canvas.transform, "MainMenu", navy, true);
            CreateText(panel.transform, "Title", "AK SPEED RACING", 80, gold, TextAnchor.MiddleCenter, new Vector2(0, 380), new Vector2(1500, 130));
            CreateText(panel.transform, "Coins", "Coins: 0", 36, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 280), new Vector2(600, 60)).gameObject.name = "CoinsLabel";
            CreateButton(panel.transform, "PlayButton", "PLAY", new Vector2(0, 140), new Vector2(420, 110), () => ShowScreen(ScreenType.PlayMenu), buttonBlue);
            CreateButton(panel.transform, "GarageButton", "GARAGE", new Vector2(0, 0), new Vector2(420, 90), () => ShowScreen(ScreenType.Garage), panelDark);
            CreateButton(panel.transform, "MissionsButton", "MISSIONS", new Vector2(0, -120), new Vector2(420, 90), () => ShowScreen(ScreenType.MissionSelection), panelDark);
            CreateButton(panel.transform, "RewardsButton", "DAILY REWARDS", new Vector2(0, -240), new Vector2(420, 90), () => ShowScreen(ScreenType.Rewards), panelDark);
            CreateButton(panel.transform, "SettingsButton", "SETTINGS", new Vector2(-560, -380), new Vector2(300, 80), () => ShowScreen(ScreenType.Settings), panelDark);
            CreateButton(panel.transform, "AboutButton", "ABOUT", new Vector2(560, -380), new Vector2(300, 80), () => ShowScreen(ScreenType.About), panelDark);
            RegisterScreen(ScreenType.MainMenu, panel);
            RefreshMainMenuCoins();
        }

        public void BuildPlayMenu()
        {
            GameObject panel = CreatePanel(canvas.transform, "PlayMenu", navy, true);
            CreateText(panel.transform, "Title", "CHOOSE MODE", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 340), new Vector2(1000, 100));
            CreateButton(panel.transform, "EndlessButton", "ENDLESS MODE", new Vector2(0, 140), new Vector2(520, 110),
                () => GameManager.Instance.LoadRaceEndless(), buttonBlue);
            CreateButton(panel.transform, "MissionButton", "MISSION MODE", new Vector2(0, 0), new Vector2(520, 110),
                () => ShowScreen(ScreenType.MissionSelection), panelDark);
            CreateButton(panel.transform, "CarsButton", "CHOOSE CAR", new Vector2(0, -140), new Vector2(520, 90),
                () => ShowScreen(ScreenType.CarSelection), panelDark);
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -320), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.PlayMenu, panel);
        }

        public void BuildGarageScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "GarageScreen", navy, true);
            CreateText(panel.transform, "Title", "GARAGE", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 380), new Vector2(900, 100));
            CreateText(panel.transform, "Info", "Select a car, buy new cars and upgrade engine, nitro and handling.\nUpgrades cost coins — earn them by racing.", 32, Color.white,
                TextAnchor.MiddleCenter, new Vector2(0, 240), new Vector2(1300, 110));
            CreateButton(panel.transform, "SelectCarButton", "SELECT CAR", new Vector2(0, 80), new Vector2(480, 100),
                () => ShowScreen(ScreenType.CarSelection), buttonBlue);
            CreateButton(panel.transform, "UpgradeEngineButton", "UPGRADE ENGINE", new Vector2(0, -60), new Vector2(480, 90),
                () => GarageManager.Instance.UpgradeSelectedCar(GarageManager.UpgradeCategory.Engine), panelDark);
            CreateButton(panel.transform, "UpgradeNitroButton", "UPGRADE NITRO", new Vector2(0, -170), new Vector2(480, 90),
                () => GarageManager.Instance.UpgradeSelectedCar(GarageManager.UpgradeCategory.Nitro), panelDark);
            CreateButton(panel.transform, "UpgradeHandlingButton", "UPGRADE HANDLING", new Vector2(0, -280), new Vector2(480, 90),
                () => GarageManager.Instance.UpgradeSelectedCar(GarageManager.UpgradeCategory.Handling), panelDark);
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -420), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.Garage, panel);
        }

        public void BuildCarSelectionScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "CarSelectionScreen", navy, true);
            CreateText(panel.transform, "Title", "CHOOSE YOUR CAR", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 380), new Vector2(1100, 100));
            // Six car buttons, generated from real data.
            for (int i = 0; i < GameData.Cars.Length; i++)
            {
                CarData car = GameData.Cars[i];
                int index = i;
                float y = 240f - i * 100f;
                string label = car.displayName + "  —  " + car.topSpeedKmh + " km/h  —  " +
                    (car.priceCoins == 0 ? "FREE" : car.priceCoins + " coins");
                CreateButton(panel.transform, "CarButton_" + car.id, label, new Vector2(0, y), new Vector2(900, 80),
                    () => GarageManager.Instance.SelectOrBuyCar(GameData.Cars[index].id), panelDark);
            }
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -420), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.CarSelection, panel);
        }

        public void BuildMissionSelectionScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "MissionSelectionScreen", navy, true);
            CreateText(panel.transform, "Title", "MISSIONS", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 380), new Vector2(900, 100));
            CreateText(panel.transform, "Info", "Complete missions in order to unlock the next one.\nTap a mission to race it.", 30, Color.white,
                TextAnchor.MiddleCenter, new Vector2(0, 300), new Vector2(1300, 80));
            // All 20 missions as buttons, two columns of ten.
            for (int i = 0; i < GameData.Missions.Length; i++)
            {
                MissionData mission = GameData.Missions[i];
                int index = i;
                int column = i / 10;
                int row = i % 10;
                float x = column == 0 ? -480f : 480f;
                float y = 210f - row * 62f;
                CreateButton(panel.transform, "MissionButton_" + mission.id,
                    (i + 1) + ". " + mission.title + "  —  " + mission.rewardCoins + " coins",
                    new Vector2(x, y), new Vector2(900, 52),
                    () => MissionManager.Instance.StartMission(GameData.Missions[index].id), panelDark);
            }
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -420), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.MissionSelection, panel);
        }

        public void BuildRaceHUD()
        {
            GameObject panel = CreatePanel(canvas.transform, "RaceHUD", new Color(0, 0, 0, 0), true);
            hudSpeedText = CreateText(panel.transform, "SpeedText", "0 km/h", 56, Color.white, TextAnchor.MiddleRight, new Vector2(760, 430), new Vector2(360, 80));
            hudDistanceText = CreateText(panel.transform, "DistanceText", "0 m", 40, Color.white, TextAnchor.MiddleLeft, new Vector2(-760, 430), new Vector2(360, 70));
            hudCoinText = CreateText(panel.transform, "CoinText", "Coins: 0", 40, gold, TextAnchor.MiddleLeft, new Vector2(-760, 350), new Vector2(360, 70));
            hudScoreText = CreateText(panel.transform, "ScoreText", "Score: 0", 40, Color.white, TextAnchor.MiddleLeft, new Vector2(-760, 270), new Vector2(360, 70));
            hudMissionText = CreateText(panel.transform, "MissionText", "", 32, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 430), new Vector2(900, 60));

            // Nitro bar (bottom centre, above the banner ad zone).
            GameObject nitroBg = new GameObject("NitroBarBg");
            nitroBg.transform.SetParent(panel.transform, false);
            RectTransform nitroRt = nitroBg.AddComponent<RectTransform>();
            nitroRt.anchorMin = new Vector2(0.5f, 0.5f);
            nitroRt.anchorMax = new Vector2(0.5f, 0.5f);
            nitroRt.anchoredPosition = new Vector2(0, -380);
            nitroRt.sizeDelta = new Vector2(420, 30);
            nitroBg.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
            GameObject nitroFillGo = new GameObject("NitroBarFill");
            nitroFillGo.transform.SetParent(nitroBg.transform, false);
            RectTransform fillRt = nitroFillGo.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            hudNitroFill = nitroFillGo.AddComponent<Image>();
            hudNitroFill.color = new Color(1f, 0.55f, 0f, 1f);
            hudNitroFill.type = Image.Type.Filled;
            hudNitroFill.fillMethod = Image.FillMethod.Horizontal;

            CreateButton(panel.transform, "PauseButton", "II", new Vector2(880, 430), new Vector2(90, 90),
                () => RaceManager.Instance.PauseRace(), panelDark);
            CreateHoldButton(panel.transform, "SteerLeftButton", "<", new Vector2(-780, -300), new Vector2(150, 150),
                (held) => InputManager.Instance.SetSteerButton(-1f, held), panelDark);
            CreateHoldButton(panel.transform, "SteerRightButton", ">", new Vector2(-560, -300), new Vector2(150, 150),
                (held) => InputManager.Instance.SetSteerButton(1f, held), panelDark);
            CreateHoldButton(panel.transform, "NitroButton", "NITRO", new Vector2(780, -300), new Vector2(200, 150),
                (held) => InputManager.Instance.SetNitroButton(held), new Color(1f, 0.45f, 0f, 1f));
            RegisterScreen(ScreenType.RaceHUD, panel);
        }

        public void BuildPauseMenu()
        {
            GameObject panel = CreatePanel(canvas.transform, "PauseMenu", new Color(0.05f, 0.09f, 0.18f, 0.92f), true);
            CreateText(panel.transform, "Title", "PAUSED", 72, gold, TextAnchor.MiddleCenter, new Vector2(0, 260), new Vector2(800, 110));
            CreateButton(panel.transform, "ResumeButton", "RESUME", new Vector2(0, 100), new Vector2(420, 100),
                () => RaceManager.Instance.ResumeRace(), buttonBlue);
            CreateButton(panel.transform, "RestartButton", "RESTART", new Vector2(0, -20), new Vector2(420, 90),
                () => RaceManager.Instance.RestartRace(), panelDark);
            CreateButton(panel.transform, "QuitButton", "QUIT TO MENU", new Vector2(0, -140), new Vector2(420, 90),
                () => GameManager.Instance.LoadMainMenu(), panelDark);
            RegisterScreen(ScreenType.Pause, panel);
        }

        public void BuildGameOverScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "GameOverScreen", new Color(0.15f, 0.05f, 0.08f, 0.95f), true);
            CreateText(panel.transform, "Title", "GAME OVER", 80, new Color(1f, 0.3f, 0.3f, 1f), TextAnchor.MiddleCenter, new Vector2(0, 300), new Vector2(1000, 120));
            gameOverStatsText = CreateText(panel.transform, "Stats", "", 36, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 80), new Vector2(1100, 220));
            CreateButton(panel.transform, "RetryButton", "TRY AGAIN", new Vector2(0, -120), new Vector2(420, 100),
                () => RaceManager.Instance.RestartRace(), buttonBlue);
            CreateButton(panel.transform, "MenuButton", "MAIN MENU", new Vector2(0, -240), new Vector2(420, 90),
                () => GameManager.Instance.LoadMainMenu(), panelDark);
            RegisterScreen(ScreenType.GameOver, panel);
        }

        public void BuildLevelCompleteScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "LevelCompleteScreen", new Color(0.05f, 0.15f, 0.08f, 0.95f), true);
            CreateText(panel.transform, "Title", "MISSION COMPLETE!", 72, gold, TextAnchor.MiddleCenter, new Vector2(0, 300), new Vector2(1200, 110));
            levelCompleteStatsText = CreateText(panel.transform, "Stats", "", 36, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 80), new Vector2(1100, 220));
            CreateButton(panel.transform, "NextButton", "NEXT MISSION", new Vector2(0, -120), new Vector2(420, 100),
                () => MissionManager.Instance.StartNextMission(), buttonBlue);
            CreateButton(panel.transform, "MenuButton", "MAIN MENU", new Vector2(0, -240), new Vector2(420, 90),
                () => GameManager.Instance.LoadMainMenu(), panelDark);
            RegisterScreen(ScreenType.LevelComplete, panel);
        }

        public void BuildRewardsScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "RewardsScreen", navy, true);
            CreateText(panel.transform, "Title", "DAILY REWARDS", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 340), new Vector2(1000, 100));
            CreateText(panel.transform, "Info", "Come back every day to grow your streak.\nDay 7 also unlocks the Falcon GT car!", 32, Color.white,
                TextAnchor.MiddleCenter, new Vector2(0, 220), new Vector2(1300, 100));
            CreateButton(panel.transform, "ClaimButton", "CLAIM TODAY'S REWARD", new Vector2(0, 40), new Vector2(560, 110),
                () => DailyRewardManager.Instance.ClaimToday(), buttonBlue);
            CreateButton(panel.transform, "WatchAdButton", "WATCH AD FOR +100 COINS (OPTIONAL)", new Vector2(0, -100), new Vector2(640, 90),
                () => AdManager.Instance.TryShowRewarded((amount) => SaveManager.Instance.AddCoins(amount)), panelDark);
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -320), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.Rewards, panel);
        }

        public void BuildSettingsScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "SettingsScreen", navy, true);
            CreateText(panel.transform, "Title", "SETTINGS", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 360), new Vector2(900, 100));
            CreateButton(panel.transform, "QualityLowButton", "GRAPHICS: LOW", new Vector2(0, 200), new Vector2(520, 80),
                () => SetQuality(0), panelDark);
            CreateButton(panel.transform, "QualityMedButton", "GRAPHICS: MEDIUM", new Vector2(0, 100), new Vector2(520, 80),
                () => SetQuality(1), panelDark);
            CreateButton(panel.transform, "QualityHighButton", "GRAPHICS: HIGH", new Vector2(0, 0), new Vector2(520, 80),
                () => SetQuality(2), panelDark);
            CreateButton(panel.transform, "TiltButton", "TOGGLE TILT STEERING", new Vector2(0, -110), new Vector2(520, 80),
                () => ToggleTilt(), panelDark);
            CreateButton(panel.transform, "PrivacyOptionsButton", "AD PRIVACY OPTIONS", new Vector2(0, -220), new Vector2(520, 80),
                () => AdManager.Instance.ShowPrivacyOptions(), panelDark);
            CreateButton(panel.transform, "PrivacyButton", "PRIVACY POLICY", new Vector2(-280, -340), new Vector2(420, 80),
                () => ShowScreen(ScreenType.PrivacyPolicy), panelDark);
            CreateButton(panel.transform, "ContactButton", "CONTACT US", new Vector2(280, -340), new Vector2(420, 80),
                () => ShowScreen(ScreenType.ContactUs), panelDark);
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -440), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.Settings, panel);
        }

        public void BuildPrivacyPolicyScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "PrivacyPolicyScreen", navy, true);
            CreateText(panel.transform, "Title", "PRIVACY POLICY", 60, gold, TextAnchor.MiddleCenter, new Vector2(0, 400), new Vector2(1100, 90));
            string policyText =
                "AK Speed Racing respects your privacy.\n\n" +
                "Data we collect: the game stores your progress (coins, cars, missions, settings) only on your own device. " +
                "No account is required and we do not collect your name, contacts, location, photos or files.\n\n" +
                "Advertising: this game uses Google AdMob and the Google User Messaging Platform (UMP). " +
                "Google and its partners may collect device identifiers and advertising data to show ads and measure them. " +
                "You can manage ad privacy choices from Settings > Ad Privacy Options.\n\n" +
                "Data sharing: data collected by advertising SDKs is handled under Google's privacy policy. " +
                "We do not sell personal data.\n\n" +
                "Retention and deletion: your save data stays on your device until you uninstall the game or clear its data.\n\n" +
                "Your rights: you can reset your advertising ID in Android settings and withdraw consent via the in-game privacy options.\n\n" +
                "Contact: see the Contact Us screen for the developer support details.\n\n" +
                "NOTE: this text is the in-game summary. The full policy URL is an editable field in game_config.json — " +
                "enter your published privacy policy URL there before release.";
            CreateText(panel.transform, "Body", policyText, 28, Color.white, TextAnchor.UpperLeft, new Vector2(0, -40), new Vector2(1500, 720));
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -440), new Vector2(300, 80),
                () => ShowScreen(ScreenType.Settings), panelDark);
            RegisterScreen(ScreenType.PrivacyPolicy, panel);
        }

        public void BuildAboutScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "AboutScreen", navy, true);
            CreateText(panel.transform, "Title", "ABOUT AK SPEED RACING", 56, gold, TextAnchor.MiddleCenter, new Vector2(0, 360), new Vector2(1400, 90));
            CreateText(panel.transform, "Body",
                "Version 1.0.0\n\nA 3D arcade racing game: endless mode, 20 missions, 6 cars, garage upgrades, " +
                "daily rewards, achievements, nitro boosts, traffic, coins and AdMob ads.\n\n" +
                "Built with Unity 2022.3 LTS. No audio in the first build — audio architecture is ready for later clips.\n\n" +
                "Developer details, website and support email are editable placeholders in game_config.json.",
                32, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 60), new Vector2(1400, 400));
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -320), new Vector2(300, 80),
                () => ShowScreen(ScreenType.MainMenu), panelDark);
            RegisterScreen(ScreenType.About, panel);
        }

        public void BuildContactUsScreen()
        {
            GameObject panel = CreatePanel(canvas.transform, "ContactUsScreen", navy, true);
            CreateText(panel.transform, "Title", "CONTACT US", 64, gold, TextAnchor.MiddleCenter, new Vector2(0, 360), new Vector2(1000, 100));
            CreateText(panel.transform, "Body",
                "Support email, website and developer name are editable placeholders.\n" +
                "Enter your real support details in game_config.json before release.\n\n" +
                "No email address, website or developer identity has been invented for this game.",
                32, Color.white, TextAnchor.MiddleCenter, new Vector2(0, 80), new Vector2(1300, 300));
            CreateButton(panel.transform, "BackButton", "BACK", new Vector2(0, -320), new Vector2(300, 80),
                () => ShowScreen(ScreenType.Settings), panelDark);
            RegisterScreen(ScreenType.ContactUs, panel);
        }

        private void BuildToast()
        {
            toastObject = new GameObject("Toast");
            toastObject.transform.SetParent(canvas.transform, false);
            RectTransform rt = toastObject.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, -200);
            rt.sizeDelta = new Vector2(1200, 80);
            toastObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.75f);
            toastText = CreateText(toastObject.transform, "ToastText", "", 34, Color.white, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(1150, 70));
            toastObject.SetActive(false);
        }

        // ================= Navigation =================

        public void ShowScreen(ScreenType type)
        {
            if (screens.Count == 0) BuildAllScreens();
            foreach (KeyValuePair<ScreenType, GameObject> pair in screens)
            {
                pair.Value.SetActive(pair.Key == type);
            }
            CurrentScreen = type;
            if (type == ScreenType.MainMenu) RefreshMainMenuCoins();
            if (type == ScreenType.RaceHUD) AdManager.Instance.HideBanner();
            else AdManager.Instance.ShowBanner();
            StartCoroutine(FadeIn(screens[type]));
        }

        private IEnumerator FadeIn(GameObject panel)
        {
            CanvasGroup cg = panel.GetComponent<CanvasGroup>();
            if (cg == null) yield break;
            cg.alpha = 0f;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Clamp01(t / 0.25f);
                yield return null;
            }
            cg.alpha = 1f;
        }

        public void RefreshMainMenuCoins()
        {
            if (!screens.ContainsKey(ScreenType.MainMenu)) return;
            Transform label = screens[ScreenType.MainMenu].transform.Find("CoinsLabel");
            if (label != null)
            {
                Text text = label.GetComponent<Text>();
                if (text != null && SaveManager.Instance != null)
                {
                    text.text = "Coins: " + SaveManager.Instance.Data.coins;
                }
            }
        }

        // ================= HUD updates =================

        public void SetHUDSpeed(float speedKmh)
        {
            if (hudSpeedText != null) hudSpeedText.text = Mathf.RoundToInt(speedKmh) + " km/h";
        }

        public void SetHUDDistance(float distanceM)
        {
            if (hudDistanceText != null) hudDistanceText.text = Mathf.RoundToInt(distanceM) + " m";
        }

        public void SetHUDCoins(int coins)
        {
            if (hudCoinText != null) hudCoinText.text = "Coins: " + coins;
        }

        public void SetHUDScore(int score)
        {
            if (hudScoreText != null) hudScoreText.text = "Score: " + score;
        }

        public void SetHUDNitro(float fraction)
        {
            if (hudNitroFill != null) hudNitroFill.fillAmount = Mathf.Clamp01(fraction);
        }

        public void SetHUDMission(string text)
        {
            if (hudMissionText != null) hudMissionText.text = text;
        }

        public void SetGameOverStats(string stats)
        {
            if (gameOverStatsText != null) gameOverStatsText.text = stats;
        }

        public void SetLevelCompleteStats(string stats)
        {
            if (levelCompleteStatsText != null) levelCompleteStatsText.text = stats;
        }

        public void AnimateCounter(Text label, int from, int to, float duration)
        {
            if (label != null) StartCoroutine(AnimateCounterRoutine(label, from, to, duration));
        }

        private IEnumerator AnimateCounterRoutine(Text label, int from, int to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                int value = Mathf.RoundToInt(Mathf.Lerp(from, to, t / duration));
                label.text = value.ToString();
                yield return null;
            }
            label.text = to.ToString();
        }

        // ================= Toasts =================

        public void ShowToast(string message, float duration)
        {
            if (toastObject == null) return;
            if (toastCoroutine != null) StopCoroutine(toastCoroutine);
            toastCoroutine = StartCoroutine(ToastRoutine(message, duration));
        }

        public void ShowToast(string message)
        {
            ShowToast(message, 3f);
        }

        private IEnumerator ToastRoutine(string message, float duration)
        {
            toastObject.SetActive(true);
            toastText.text = message;
            yield return new WaitForSecondsRealtime(duration);
            toastObject.SetActive(false);
        }

        // ================= Settings actions =================

        private void SetQuality(int level)
        {
            SaveManager.Instance.SetQualityLevel(level);
            string[] names = new string[] { "LOW", "MEDIUM", "HIGH" };
            ShowToast("Graphics set to " + names[level] + ".");
        }

        private void ToggleTilt()
        {
            bool enabled = !SaveManager.Instance.Data.tiltSteeringEnabled;
            SaveManager.Instance.SetTiltSteering(enabled);
            ShowToast("Tilt steering " + (enabled ? "ON" : "OFF") + ".");
        }
    }
}
