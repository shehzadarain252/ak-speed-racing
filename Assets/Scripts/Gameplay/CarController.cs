using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Arcade car physics: accelerate/brake, 3-lane steering, nitro boost
    /// with flames + FOV kick, drift smoke + skid marks, and trigger-based
    /// collision (coins, traffic near-miss, traffic/obstacle crash).
    /// Movement is transform-based (no Rigidbody) for stable arcade feel.
    /// </summary>
    public class CarController : MonoBehaviour
    {
        public float CurrentSpeedKmh { get; private set; }
        public float NitroFraction { get; private set; }
        public bool IsNitroActive { get; private set; }

        private CarData carData;
        private int engineLevel;
        private int nitroLevel;
        private int handlingLevel;

        private float maxSpeedKmh;
        private float nitroMaxKmh;
        private float nitroTime = 3f;
        private float nitroRefill = 0f;
        private float nitroRemaining = 1f; // 0-1 meter.
        private float lateralPosition; // metres from road centre.
        private float targetLateralVelocity;
        private float driftAmount;

        private CarModelRefs modelRefs;
        private TrailRenderer leftSkid;
        private TrailRenderer rightSkid;
        private float smokeTimer;
        private bool wasNitroHeld;

        private void Start()
        {
            carData = GameData.GetCar(SaveManager.Instance.Data.selectedCarId);
            engineLevel = SaveManager.Instance.GetEngineLevel(carData.id);
            nitroLevel = SaveManager.Instance.GetNitroLevel(carData.id);
            handlingLevel = SaveManager.Instance.GetHandlingLevel(carData.id);

            float engineBonus = 1f + engineLevel * GameData.EngineSpeedBonusPerLevel;
            maxSpeedKmh = carData.topSpeedKmh * engineBonus;
            float nitroBonus = 1f + nitroLevel * GameData.NitroBonusPerLevel;
            nitroMaxKmh = maxSpeedKmh * (1.25f + 0.05f * carData.nitroPower / 10f) * nitroBonus;
            nitroTime = 3f * nitroBonus;
            NitroFraction = 1f;
            nitroRemaining = 1f;

            modelRefs = CarModelBuilder.BuildCar(carData, transform);
            BuildSkidMarks();
            ResetCar();
        }

        private void BuildSkidMarks()
        {
            leftSkid = CreateSkidTrail("LeftSkid", new Vector3(-0.8f, 0.05f, -1.2f));
            rightSkid = CreateSkidTrail("RightSkid", new Vector3(0.8f, 0.05f, -1.2f));
        }

        private TrailRenderer CreateSkidTrail(string name, Vector3 localPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform);
            go.transform.localPosition = localPos;
            TrailRenderer trail = go.AddComponent<TrailRenderer>();
            trail.time = 0.6f;
            trail.startWidth = 0.25f;
            trail.endWidth = 0.05f;
            trail.material = new Material(Shader.Find("Standard"));
            trail.material.color = new Color(0.05f, 0.05f, 0.05f, 0.8f);
            trail.emitting = false;
            return trail;
        }

        public void ResetCar()
        {
            CurrentSpeedKmh = 0f;
            lateralPosition = 0f;
            nitroRemaining = 1f;
            NitroFraction = 1f;
            IsNitroActive = false;
            transform.position = new Vector3(0f, 0f, 0f);
            transform.rotation = Quaternion.identity;
            if (modelRefs != null) modelRefs.SetNitroFlames(false);
        }

        private void Update()
        {
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying || RaceManager.Instance.IsPaused)
            {
                return;
            }

            InputManager input = InputManager.Instance;

            // Acceleration: auto-accelerate, brake button slows down.
            float accel = carData.acceleration * 14f; // km/h per second.
            if (input.BrakeHeld)
            {
                CurrentSpeedKmh -= 90f * Time.deltaTime;
            }
            else
            {
                CurrentSpeedKmh += accel * Time.deltaTime;
            }

            // Nitro.
            bool nitroHeld = input.NitroButtonHeld;
            if (nitroHeld && !wasNitroHeld && nitroRemaining > 0.1f)
            {
                RaceManager.Instance.OnNitroUsed();
            }
            wasNitroHeld = nitroHeld;
            IsNitroActive = nitroHeld && nitroRemaining > 0f && CurrentSpeedKmh > 40f;
            if (IsNitroActive)
            {
                nitroRemaining -= Time.deltaTime / nitroTime;
                CurrentSpeedKmh += 120f * Time.deltaTime;
                AudioManager.Instance.PlayNitro();
            }
            else
            {
                nitroRemaining += Time.deltaTime * 0.06f; // Slow refill.
            }
            nitroRemaining = Mathf.Clamp01(nitroRemaining);
            NitroFraction = nitroRemaining;
            if (modelRefs != null) modelRefs.SetNitroFlames(IsNitroActive);

            float cap = IsNitroActive ? nitroMaxKmh : maxSpeedKmh;
            CurrentSpeedKmh = Mathf.Clamp(CurrentSpeedKmh, 0f, cap);

            // Steering: lateral movement across the 3 lanes.
            float handling = carData.handling * (1f + handlingLevel * GameData.HandlingBonusPerLevel);
            float steerSpeed = 6f + handling * 0.9f;
            lateralPosition += input.SteerInput * steerSpeed * Time.deltaTime;
            lateralPosition = Mathf.Clamp(lateralPosition, -TrackGenerator.LaneWidth, TrackGenerator.LaneWidth);

            // Forward movement (world +z) and visual lean.
            float forwardSpeed = CurrentSpeedKmh / 3.6f;
            transform.position = new Vector3(lateralPosition, 0f, transform.position.z + forwardSpeed * Time.deltaTime);
            float targetYaw = input.SteerInput * 12f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, targetYaw, -input.SteerInput * 4f), Time.deltaTime * 8f);

            // Wheels: spin with speed, front wheels steer visually.
            if (modelRefs != null)
            {
                modelRefs.SpinWheels(forwardSpeed, input.SteerInput);
            }

            // Drift: hard steering at speed -> smoke + skid marks.
            driftAmount = Mathf.Abs(input.SteerInput) * (CurrentSpeedKmh / maxSpeedKmh);
            bool drifting = driftAmount > 0.55f;
            leftSkid.emitting = drifting;
            rightSkid.emitting = drifting;
            if (drifting)
            {
                smokeTimer -= Time.deltaTime;
                if (smokeTimer <= 0f)
                {
                    smokeTimer = 0.08f;
                    EffectsManager.Instance.PlaySmoke(transform.position + new Vector3(0f, 0.2f, -1.2f));
                }
            }

            // Nitro camera effect.
            if (CameraController.Instance != null)
            {
                CameraController.Instance.SetNitro(IsNitroActive);
            }
            AudioManager.Instance.SetEngineSpeed(CurrentSpeedKmh, IsNitroActive);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying) return;

            Coin coin = other.GetComponent<Coin>();
            if (coin != null)
            {
                coin.Collect();
                return;
            }

            TrafficCar traffic = other.GetComponent<TrafficCar>();
            if (traffic != null)
            {
                RaceManager.Instance.OnCrash();
                return;
            }

            if (other.CompareTag("Obstacle"))
            {
                RaceManager.Instance.OnCrash();
            }
        }

        /// <summary>Called by TrafficManager when a traffic car is passed
        /// closely without a collision.</summary>
        public void RegisterNearMiss(Vector3 trafficPosition)
        {
            float lateralGap = Mathf.Abs(trafficPosition.x - transform.position.x);
            if (lateralGap < TrackGenerator.LaneWidth * 0.9f)
            {
                RaceManager.Instance.OnNearMiss();
            }
        }
    }
}
