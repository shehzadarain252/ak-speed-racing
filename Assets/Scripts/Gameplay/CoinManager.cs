using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Pooled glowing coins. Spawns in lines/arcs ahead of the player in a
    /// random lane; coins magnet toward the player when close, then burst.
    /// </summary>
    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance { get; private set; }

        public int PoolSize = 40;
        public float SpawnAheadDistance = 150f;
        public float SpawnInterval = 2.2f;

        private List<Coin> pool = new List<Coin>();
        private Transform playerTransform;
        private float spawnTimer;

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

            for (int i = 0; i < PoolSize; i++)
            {
                GameObject go = new GameObject("Coin_" + i);
                go.transform.SetParent(transform);
                Coin coin = go.AddComponent<Coin>();
                coin.Build();
                go.SetActive(false);
                pool.Add(coin);
            }
        }

        private void Update()
        {
            if (playerTransform == null) return;
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying || RaceManager.Instance.IsPaused) return;

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = SpawnInterval * Random.Range(0.8f, 1.3f);
                SpawnCoinLine();
            }

            for (int i = 0; i < pool.Count; i++)
            {
                Coin coin = pool[i];
                if (coin.gameObject.activeSelf && coin.transform.position.z < playerTransform.position.z - 20f)
                {
                    coin.gameObject.SetActive(false);
                }
            }
        }

        private void SpawnCoinLine()
        {
            int lane = Random.Range(-1, 2);
            float x = lane * TrackGenerator.LaneWidth;
            float startZ = playerTransform.position.z + SpawnAheadDistance + Random.Range(0f, 40f);
            int count = Random.Range(4, 8);
            int spawned = 0;
            for (int i = 0; i < pool.Count && spawned < count; i++)
            {
                Coin coin = pool[i];
                if (coin.gameObject.activeSelf) continue;
                coin.transform.position = new Vector3(x, 1f, startZ + spawned * 4f);
                coin.gameObject.SetActive(true);
                spawned++;
            }
        }
    }
}
