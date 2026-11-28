using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Garage: car selection, purchase with coins and upgrades (engine /
    /// nitro / handling, 5 levels each). Wired to the Garage and Car
    /// Selection screens in UIManager.
    /// </summary>
    public class GarageManager : MonoBehaviour
    {
        public static GarageManager Instance { get; private set; }

        public enum UpgradeCategory { Engine, Nitro, Handling }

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

        public CarData SelectedCar
        {
            get { return GameData.GetCar(SaveManager.Instance.Data.selectedCarId); }
        }

        /// <summary>Car selection button: select if owned, buy if affordable.</summary>
        public void SelectOrBuyCar(string carId)
        {
            CarData car = GameData.GetCar(carId);
            if (SaveManager.Instance.OwnsCar(carId))
            {
                SaveManager.Instance.SelectCar(carId);
                UIManager.Instance.ShowToast(car.displayName + " selected.");
                AudioManager.Instance.PlayClick();
            }
            else if (SaveManager.Instance.HasCoins(car.priceCoins))
            {
                if (SaveManager.Instance.SpendCoins(car.priceCoins))
                {
                    SaveManager.Instance.UnlockCar(carId);
                    SaveManager.Instance.SelectCar(carId);
                    UIManager.Instance.ShowToast(car.displayName + " unlocked!");
                    AudioManager.Instance.PlayWin();
                    EffectsManager.Instance.PlayConfetti(Vector3.zero);
                    AchievementManager.Instance.CheckCarAchievements();
                }
            }
            else
            {
                UIManager.Instance.ShowToast("Not enough coins! You need " + car.priceCoins + " coins.");
            }
            UIManager.Instance.RefreshMainMenuCoins();
        }

        public void UpgradeSelectedCar(UpgradeCategory category)
        {
            string carId = SaveManager.Instance.Data.selectedCarId;
            CarData car = GameData.GetCar(carId);

            int currentLevel;
            int[] costs;
            switch (category)
            {
                case UpgradeCategory.Engine:
                    currentLevel = SaveManager.Instance.GetEngineLevel(carId);
                    costs = GameData.EngineUpgradeCosts;
                    break;
                case UpgradeCategory.Nitro:
                    currentLevel = SaveManager.Instance.GetNitroLevel(carId);
                    costs = GameData.NitroUpgradeCosts;
                    break;
                default:
                    currentLevel = SaveManager.Instance.GetHandlingLevel(carId);
                    costs = GameData.HandlingUpgradeCosts;
                    break;
            }

            if (currentLevel >= GameData.MaxUpgradeLevel)
            {
                UIManager.Instance.ShowToast(category + " is already at max level.");
                return;
            }

            int cost = costs[currentLevel + 1];
            if (!SaveManager.Instance.HasCoins(cost))
            {
                UIManager.Instance.ShowToast("Not enough coins! " + category + " level " + (currentLevel + 1) + " costs " + cost + " coins.");
                return;
            }

            if (SaveManager.Instance.SpendCoins(cost))
            {
                switch (category)
                {
                    case UpgradeCategory.Engine:
                        SaveManager.Instance.SetUpgradeLevel(SaveManager.Instance.Data.engineLevels, carId, currentLevel + 1);
                        break;
                    case UpgradeCategory.Nitro:
                        SaveManager.Instance.SetUpgradeLevel(SaveManager.Instance.Data.nitroLevels, carId, currentLevel + 1);
                        break;
                    default:
                        SaveManager.Instance.SetUpgradeLevel(SaveManager.Instance.Data.handlingLevels, carId, currentLevel + 1);
                        break;
                }
                UIManager.Instance.ShowToast(car.displayName + " " + category + " upgraded to level " + (currentLevel + 1) + "!");
                AudioManager.Instance.PlayWin();
            }
            UIManager.Instance.RefreshMainMenuCoins();
        }
    }
}
