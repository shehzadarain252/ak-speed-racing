using System;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>Static data for one selectable car. Real data lives in GameData.cs.</summary>
    [Serializable]
    public class CarData
    {
        public string id;
        public string displayName;
        public int priceCoins;
        public float topSpeedKmh;
        public float acceleration; // 0-10
        public float handling; // 0-10
        public float nitroPower; // 0-10
        public string bodyColorHex; // e.g. "#D7263D"
        public bool isStarterCar;

        public CarData(string id, string displayName, int priceCoins, float topSpeedKmh,
            float acceleration, float handling, float nitroPower, string bodyColorHex, bool isStarterCar)
        {
            this.id = id;
            this.displayName = displayName;
            this.priceCoins = priceCoins;
            this.topSpeedKmh = topSpeedKmh;
            this.acceleration = acceleration;
            this.handling = handling;
            this.nitroPower = nitroPower;
            this.bodyColorHex = bodyColorHex;
            this.isStarterCar = isStarterCar;
        }

        public Color BodyColor
        {
            get
            {
                Color c;
                if (ColorUtility.TryParseHtmlString(bodyColorHex, out c))
                {
                    return c;
                }
                return Color.red;
            }
        }
    }
}
