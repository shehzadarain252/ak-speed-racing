using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Procedural endless 3-lane road. Road segments, lane markings,
    /// roadside buildings/trees/mountains, clouds, sun/moon and a day-night
    /// cycle are all built from Unity primitives at runtime and pooled so
    /// the road never ends and never allocates during play.
    /// </summary>
    public class TrackGenerator : MonoBehaviour
    {
        public static TrackGenerator Instance { get; private set; }

        public const float LaneWidth = 3.5f;
        public const float SegmentLength = 40f;
        public const int SegmentCount = 8;

        public float DayLengthSeconds = 240f; // Full day/night cycle.
        public bool RainEnabled { get; private set; }

        private Transform playerTransform;
        private List<GameObject> segments = new List<GameObject>();
        private List<GameObject> clouds = new List<GameObject>();
        private Light sunLight;
        private float dayTime; // 0-1, 0.25 = noon.
        private ParticleSystem rainParticles;
        private Material roadMaterial;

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

            sunLight = FindObjectOfType<Light>();
            if (sunLight == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                sunLight = lightGo.AddComponent<Light>();
                sunLight.type = LightType.Directional;
            }
            sunLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            BuildRoadMaterial();
            for (int i = 0; i < SegmentCount; i++)
            {
                segments.Add(BuildSegment(i * SegmentLength));
            }
            BuildClouds();
            BuildRain();
            dayTime = 0.25f;
        }

        private void BuildRoadMaterial()
        {
            roadMaterial = new Material(Shader.Find("Standard"));
            roadMaterial.color = new Color(0.13f, 0.13f, 0.15f, 1f);
            roadMaterial.SetFloat("_Glossiness", 0.15f);
        }

        private GameObject BuildSegment(float zStart)
        {
            GameObject segment = new GameObject("RoadSegment");
            segment.transform.SetParent(transform);
            segment.transform.position = new Vector3(0f, 0f, zStart);

            // Road surface.
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.SetParent(segment.transform);
            road.transform.localPosition = new Vector3(0f, -0.05f, SegmentLength / 2f);
            road.transform.localScale = new Vector3(12f, 0.1f, SegmentLength);
            road.GetComponent<Renderer>().material = roadMaterial;

            // Ground either side.
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(segment.transform);
            ground.transform.localPosition = new Vector3(0f, -0.12f, SegmentLength / 2f);
            ground.transform.localScale = new Vector3(120f, 0.1f, SegmentLength);
            ground.GetComponent<Renderer>().material.color = new Color(0.16f, 0.45f, 0.16f, 1f);

            // Lane markings (dashed white lines between the 3 lanes).
            for (int lane = 0; lane < 2; lane++)
            {
                float x = (lane == 0 ? -LaneWidth / 2f : LaneWidth / 2f);
                for (int d = 0; d < 4; d++)
                {
                    GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    dash.name = "LaneDash";
                    dash.transform.SetParent(segment.transform);
                    dash.transform.localPosition = new Vector3(x, 0.01f, d * 10f + 5f);
                    dash.transform.localScale = new Vector3(0.15f, 0.02f, 3f);
                    dash.GetComponent<Renderer>().material.color = Color.white;
                }
            }

            // Roadside scenery: buildings on the left, trees on the right,
            // mountains far away — deterministic per segment index.
            int seed = Mathf.RoundToInt(zStart);
            System.Random rng = new System.Random(seed);
            for (int i = 0; i < 3; i++)
            {
                float side = (i % 2 == 0) ? -1f : 1f;
                float x = side * (10f + (float)rng.NextDouble() * 8f);
                if (rng.NextDouble() < 0.5)
                {
                    // Building.
                    GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    building.name = "Building";
                    building.transform.SetParent(segment.transform);
                    float h = 4f + (float)rng.NextDouble() * 10f;
                    building.transform.localPosition = new Vector3(x, h / 2f, (float)rng.NextDouble() * SegmentLength);
                    building.transform.localScale = new Vector3(4f, h, 4f);
                    building.GetComponent<Renderer>().material.color = new Color(
                        0.3f + (float)rng.NextDouble() * 0.5f,
                        0.3f + (float)rng.NextDouble() * 0.5f,
                        0.4f + (float)rng.NextDouble() * 0.4f, 1f);
                }
                else
                {
                    // Tree: trunk + leaves.
                    GameObject tree = new GameObject("Tree");
                    tree.transform.SetParent(segment.transform);
                    tree.transform.localPosition = new Vector3(x, 0f, (float)rng.NextDouble() * SegmentLength);
                    GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.transform.SetParent(tree.transform);
                    trunk.transform.localPosition = new Vector3(0f, 1f, 0f);
                    trunk.transform.localScale = new Vector3(0.4f, 1f, 0.4f);
                    trunk.GetComponent<Renderer>().material.color = new Color(0.4f, 0.25f, 0.1f, 1f);
                    GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    leaves.transform.SetParent(tree.transform);
                    leaves.transform.localPosition = new Vector3(0f, 2.8f, 0f);
                    leaves.transform.localScale = new Vector3(2f, 2f, 2f);
                    leaves.GetComponent<Renderer>().material.color = new Color(0.1f, 0.5f, 0.15f, 1f);
                }
            }

            // Mountain silhouette far to the side.
            GameObject mountain = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mountain.name = "Mountain";
            mountain.transform.SetParent(segment.transform);
            mountain.transform.localPosition = new Vector3(45f, 8f, SegmentLength / 2f);
            mountain.transform.localScale = new Vector3(10f, 16f, 10f);
            mountain.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            mountain.GetComponent<Renderer>().material.color = new Color(0.35f, 0.4f, 0.5f, 1f);

            return segment;
        }

        private void BuildClouds()
        {
            for (int i = 0; i < 6; i++)
            {
                GameObject cloud = new GameObject("Cloud");
                cloud.transform.SetParent(transform);
                cloud.transform.position = new Vector3(Random.Range(-40f, 40f), Random.Range(25f, 40f), i * 60f);
                for (int j = 0; j < 3; j++)
                {
                    GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    puff.transform.SetParent(cloud.transform);
                    puff.transform.localPosition = new Vector3(j * 3f - 3f, 0f, 0f);
                    puff.transform.localScale = new Vector3(6f, 2.5f, 4f);
                    puff.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, 0.9f);
                }
                clouds.Add(cloud);
            }
        }

        private void BuildRain()
        {
            GameObject rainGo = new GameObject("Rain");
            rainGo.transform.SetParent(transform);
            rainParticles = rainGo.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = rainParticles.main;
            main.loop = true;
            main.startLifetime = 0.6f;
            main.startSpeed = 30f;
            main.startSize = 0.08f;
            main.maxParticles = 2000;
            ParticleSystem.EmissionModule emission = rainParticles.emission;
            emission.rateOverTime = 800f;
            ParticleSystem.ShapeModule shape = rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(40f, 1f, 40f);
            rainParticles.Stop();
        }

        public void SetRain(bool enabled)
        {
            RainEnabled = enabled;
            if (enabled)
            {
                rainParticles.Play();
            }
            else
            {
                rainParticles.Stop();
            }
            // Wet-road gloss: rain makes the road more reflective.
            if (roadMaterial != null)
            {
                roadMaterial.SetFloat("_Glossiness", enabled ? 0.85f : 0.15f);
            }
        }

        private void Update()
        {
            if (playerTransform == null) return;

            // Recycle segments behind the player to the front (endless road).
            float playerZ = playerTransform.position.z;
            for (int i = 0; i < segments.Count; i++)
            {
                GameObject segment = segments[i];
                if (segment.transform.position.z + SegmentLength < playerZ - SegmentLength)
                {
                    float maxZ = float.MinValue;
                    for (int j = 0; j < segments.Count; j++)
                    {
                        if (segments[j].transform.position.z > maxZ) maxZ = segments[j].transform.position.z;
                    }
                    segment.transform.position = new Vector3(0f, 0f, maxZ + SegmentLength);
                }
            }

            // Clouds drift and wrap.
            for (int i = 0; i < clouds.Count; i++)
            {
                clouds[i].transform.position += new Vector3(-1.5f * Time.deltaTime, 0f, 0f);
                if (clouds[i].transform.position.x < -60f)
                {
                    clouds[i].transform.position = new Vector3(60f, clouds[i].transform.position.y, clouds[i].transform.position.z);
                }
                if (clouds[i].transform.position.z < playerZ - 80f)
                {
                    clouds[i].transform.position += new Vector3(0f, 0f, SegmentCount * SegmentLength);
                }
            }

            // Rain follows the player.
            if (RainEnabled && rainParticles != null)
            {
                rainParticles.transform.position = new Vector3(0f, 20f, playerZ + 20f);
            }

            UpdateDayNight();
        }

        private void UpdateDayNight()
        {
            dayTime += Time.deltaTime / DayLengthSeconds;
            if (dayTime > 1f) dayTime -= 1f;

            // Sun elevation: day between 0.0-0.5, night 0.5-1.0.
            float sunAngle = dayTime * 360f;
            float elevation = Mathf.Sin(dayTime * Mathf.PI * 2f);
            bool isDay = elevation > 0f;
            float brightness = Mathf.Clamp01(Mathf.Abs(elevation) * 1.4f);

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(50f - elevation * 60f, -30f, 0f);
                if (isDay)
                {
                    // Day: warm white sun. Sunset near the horizon.
                    sunLight.color = Color.Lerp(new Color(1f, 0.55f, 0.3f, 1f), Color.white, Mathf.Clamp01(elevation * 2f));
                    sunLight.intensity = 0.6f + brightness * 0.8f;
                }
                else
                {
                    // Night: cool moonlight.
                    sunLight.color = new Color(0.5f, 0.6f, 0.9f, 1f);
                    sunLight.intensity = 0.25f;
                }
            }

            RenderSettings.ambientLight = isDay
                ? Color.Lerp(new Color(0.2f, 0.2f, 0.25f, 1f), new Color(0.7f, 0.7f, 0.75f, 1f), brightness)
                : new Color(0.12f, 0.13f, 0.2f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = isDay
                ? Color.Lerp(new Color(0.9f, 0.6f, 0.45f, 1f), new Color(0.75f, 0.85f, 0.95f, 1f), brightness)
                : new Color(0.05f, 0.06f, 0.12f, 1f);
            RenderSettings.fogDensity = 0.008f;
        }
    }
}
