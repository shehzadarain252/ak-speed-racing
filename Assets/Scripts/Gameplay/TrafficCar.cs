using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// One traffic car. Drives forward at a fixed speed in its lane.
    /// Near-miss detection: when the player passes it (player z overtakes
    /// traffic z) within a close lateral gap, without a collision, it
    /// reports a near miss once.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class TrafficCar : MonoBehaviour
    {
        public float SpeedKmh = 60f;

        private CarModelRefs modelRefs;
        private bool nearMissReported;
        private Transform playerTransform;
        private bool playerWasBehind;

        public void Build(string bodyColorHex)
        {
            CarData data = new CarData("traffic", "Traffic", 0, 120f, 5f, 5f, 0f, bodyColorHex, false);
            modelRefs = CarModelBuilder.BuildCar(data, transform);

            BoxCollider collider = GetComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 0.7f, 0f);
            collider.size = new Vector3(2f, 1.6f, 4.4f);

            // Traffic cars keep their exhaust flames off.
            modelRefs.SetNitroFlames(false);
        }

        private void OnEnable()
        {
            nearMissReported = false;
            playerWasBehind = true;
            CarController player = FindObjectOfType<CarController>();
            playerTransform = player != null ? player.transform : null;
        }

        private void Update()
        {
            if (RaceManager.Instance == null || !RaceManager.Instance.IsPlaying || RaceManager.Instance.IsPaused) return;

            transform.position += new Vector3(0f, 0f, SpeedKmh / 3.6f * Time.deltaTime);
            if (modelRefs != null)
            {
                modelRefs.SpinWheels(SpeedKmh / 3.6f, 0f);
            }

            // Near-miss check.
            if (playerTransform != null && !nearMissReported)
            {
                bool playerNowAhead = playerTransform.position.z > transform.position.z;
                if (playerWasBehind && playerNowAhead)
                {
                    float lateralGap = Mathf.Abs(playerTransform.position.x - transform.position.x);
                    if (lateralGap > 1.2f && lateralGap < TrackGenerator.LaneWidth)
                    {
                        nearMissReported = true;
                        CarController player = playerTransform.GetComponent<CarController>();
                        if (player != null)
                        {
                            player.RegisterNearMiss(transform.position);
                        }
                    }
                }
                playerWasBehind = !playerNowAhead;
            }
        }
    }
}
