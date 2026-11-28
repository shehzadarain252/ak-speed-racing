using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Road obstacles: traffic cones and striped barriers. Spawn ahead of
    /// the player in random lanes; hitting one crashes the race.
    /// </summary>
    public class ObstacleManager : MonoBehaviour
    {
        public static ObstacleManager Instance { get; private set; }

        public int PoolSize = 12;
        public float SpawnAheadDistance = 170f;
        public float SpawnInterval = 3.5f;

        private List<GameObject> pool = new List<GameObject>();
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
                GameObject obstacle = BuildObstacle(i);
                obstacle.transform.SetParent(transform);
                obstacle.SetActive(false);
                pool.Add(obstacle);
            }
        }

        private GameObject BuildObstacle(int index)
        {
            GameObject obstacle = new GameObject("Obstacle_" + index);
            bool isBarrier = index % 2 == 0;

            if (isBarrier)
            {
                // Striped barrier: white board + orange legs.
                GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                board.name = "BarrierBoard";
                board.transform.SetParent(obstacle.transform);
                board.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                board.transform.localScale = new Vector3(3f, 0.5f, 0.2f);
                board.GetComponent<Renderer>().material.color = new Color(1f, 0.55f, 0.1f, 1f);
                GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stripe.name = "BarrierStripe";
                stripe.transform.SetParent(obstacle.transform);
                stripe.transform.localPosition = new Vector3(0f, 0.9f, 0.11f);
                stripe.transform.localScale = new Vector3(3f, 0.15f, 0.02f);
                stripe.GetComponent<Renderer>().material.color = Color.white;
            }
            else
            {
                // Traffic cone: orange cylinder + white band.
                GameObject cone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cone.name = "Cone";
                cone.transform.SetParent(obstacle.transform);
                cone.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                cone.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
                cone.GetComponent<Renderer>().material.color = new Color(1f, 0.45f, 0f, 1f);
                GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                band.name = "ConeBand";
                band.transform.SetParent(obstacle.transform);
                band.transform.localPosition = new Vector3(0f, 0.6f, 0f);
                band.transform.localScale = new Vector3(0.62f, 0.25f, 0.62f);
                band.GetComponent<Renderer>().material.color = Color.white;
            }

            BoxCollider collider = obstacle.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 0.8f, 0f);
            collider.size = new Vector3(3f, 1.6f, 1f);
            obstacle.tag = "Obstacle";
            return obstacle;
        }

        private void Update()
        {
            if (playerTransform == null) return;
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying || RaceManager.Instance.IsPaused) return;

            // Difficulty ramps with distance: obstacles get more frequent.
            float distance = RaceManager.Instance.DistanceM;
            float interval = Mathf.Max(1.8f, SpawnInterval - distance / 5000f);
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = interval * Random.Range(0.8f, 1.3f);
                SpawnObstacle();
            }

            for (int i = 0; i < pool.Count; i++)
            {
                GameObject obstacle = pool[i];
                if (obstacle.activeSelf && obstacle.transform.position.z < playerTransform.position.z - 20f)
                {
                    obstacle.SetActive(false);
                }
            }
        }

        private void SpawnObstacle()
        {
            GameObject free = null;
            for (int i = 0; i < pool.Count; i++)
            {
                if (!pool[i].activeSelf)
                {
                    free = pool[i];
                    break;
                }
            }
            if (free == null) return;

            int lane = Random.Range(-1, 2);
            float z = playerTransform.position.z + SpawnAheadDistance + Random.Range(0f, 50f);
            free.transform.position = new Vector3(lane * TrackGenerator.LaneWidth, 0f, z);
            free.SetActive(true);
        }
    }
}
