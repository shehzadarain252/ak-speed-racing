using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AKSpeedRacing
{
    public enum GameState
    {
        Splash,
        Menu,
        Playing,
        Paused,
        GameOver,
        LevelComplete
    }

    /// <summary>
    /// Root game controller. Persists across scenes and owns the global
    /// game state, scene flow and references to the persistent managers.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string MainMenuSceneName = "MainMenu";
        public const string RaceSceneName = "Race";

        public GameState CurrentState { get; private set; }

        // Set by Play Menu / Mission Selection before loading the Race scene.
        public string PendingMissionId { get; set; }
        public bool PendingEndlessMode { get; set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CurrentState = GameState.Splash;
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            SaveManager.Instance.Load();
            GameConfig.Load();
            AdManager.Instance.InitializeAds();
            if (FirebaseManager.Instance != null)
            {
                FirebaseManager.Instance.InitializeFirebase();
            }
            UIManager.Instance.BuildAllScreens();
            UIManager.Instance.ShowScreen(ScreenType.Splash);
            CurrentState = GameState.Splash;
            Invoke("GoToMainMenu", 2.0f);
        }

        private void GoToMainMenu()
        {
            CurrentState = GameState.Menu;
            UIManager.Instance.ShowScreen(ScreenType.MainMenu);
        }

        public void LoadMainMenu()
        {
            CurrentState = GameState.Menu;
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuSceneName);
            UIManager.Instance.ShowScreen(ScreenType.MainMenu);
        }

        public void LoadRace(string missionId, bool endlessMode)
        {
            PendingMissionId = missionId;
            PendingEndlessMode = endlessMode;
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
            SceneManager.LoadScene(RaceSceneName);
        }

        public void LoadRaceEndless()
        {
            LoadRace(null, true);
        }

        public void SetState(GameState state)
        {
            CurrentState = state;
        }

        public void QuitGame()
        {
            SaveManager.Instance.Save();
            Application.Quit();
        }
    }
}
