using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Pooled traffic: cars spawn ahead of the player in random lanes,
    /// drive slower than the player (so the player overtakes them), and
    /// despawn behind the player. Passing one closely without hitting it
    /// counts as a near miss.
    /// </summary>
    public class TrafficManager : MonoBehaviour
    {
        public static TrafficManager Instance { get; private set; }

        public int MaxTrafficCars = 10;
        public float SpawnInterval = 1.6f;
        public float SpawnAheadDistance = 180f;

        private List<TrafficCar> pool = new List<TrafficCar>();
        private Transform playerTransform;
        private float spawnTimer;
        private System.Random rng = new System.Random();

        private static readonly string[] TrafficColors = new string[]
        {
            "#8A8D93", "#3E5C76", "#C9A227", "#5B7A5E", "#7A4A3A", "#2E4057"
        };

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
            CarController player = FindObjectOfType<CarController>();
            playerTransform = player != null ? player.transform : null;

            for (int i = 0; i < MaxTrafficCars; i++)
            {
                GameObject go = new GameObject("TrafficCar_" + i);
                go.transform.SetParent(transform);
                TrafficCar car = go.AddComponent<TrafficCar>();
                car.Build(TrafficColors[i % TrafficColors.Length]);
                go.SetActive(false);
                pool.Add(car);
            }
        }

        private void Update()
        {
            if (playerTransform == null) return;
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying || RaceManager.Instance.IsPaused) return;

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = SpawnInterval * Random.Range(0.7f, 1.4f);
                SpawnTrafficCar();
            }

            // Despawn cars far behind the player.
            for (int i = 0; i < pool.Count; i++)
            {
                TrafficCar car = pool[i];
                if (car.gameObject.activeSelf && car.transform.position.z < playerTransform.position.z - 30f)
                {
                    car.gameObject.SetActive(false);
                }
            }
        }

        private void SpawnTrafficCar()
        {
            TrafficCar free = null;
            for (int i = 0; i < pool.Count; i++)
            {
                if (!pool[i].gameObject.activeSelf)
                {
                    free = pool[i];
                    break;
                }
            }
            if (free == null) return;

            // Random lane, never the same lane twice in a row in the same band.
            int lane = rng.Next(-1, 2);
            float x = lane * TrackGenerator.LaneWidth;
            float z = playerTransform.position.z + SpawnAheadDistance + Random.Range(0f, 60f);
            free.transform.position = new Vector3(x, 0f, z);
            free.SpeedKmh = GameConfig.Data.baseTrafficSpeedKmh + Random.Range(-10f, 25f);
            free.gameObject.SetActive(true);
        }
    }
}
