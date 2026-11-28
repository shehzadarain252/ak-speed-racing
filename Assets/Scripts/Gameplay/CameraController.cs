using System.Collections;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Smooth chase camera: follows behind and above the player car with
    /// look-ahead, lerps the field of view wider during nitro (speed
    /// effect without any post-processing package), and adds trauma-based
    /// shake on collisions.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        public Vector3 Offset = new Vector3(0f, 5.2f, -9.5f);
        public float FollowSmoothness = 6f;
        public float BaseFov = 62f;
        public float NitroFov = 78f;

        private Transform playerTransform;
        private float shakeTrauma;
        private float shakeDuration;
        private float shakeElapsed;
        private bool nitroActive;
        private Camera cam;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            cam = GetComponent<Camera>();
            cam.fieldOfView = BaseFov;
        }

        private void Start()
        {
            CarController player = FindObjectOfType<CarController>();
            playerTransform = player != null ? player.transform : null;
            if (playerTransform != null)
            {
                transform.position = playerTransform.position + Offset;
                transform.LookAt(playerTransform.position + Vector3.forward * 8f);
            }
        }

        public void SetNitro(bool active)
        {
            nitroActive = active;
        }

        public void Shake(float intensity, float duration)
        {
            shakeTrauma = Mathf.Max(shakeTrauma, intensity);
            shakeDuration = duration;
            shakeElapsed = 0f;
        }

        private void LateUpdate()
        {
            if (playerTransform == null) return;

            // Follow: keep the camera behind the player, x centred on the road.
            Vector3 targetPosition = new Vector3(0f, Offset.y, playerTransform.position.z + Offset.z);
            transform.position = Vector3.Lerp(transform.position, targetPosition, 1f - Mathf.Exp(-FollowSmoothness * Time.deltaTime));

            Vector3 lookTarget = playerTransform.position + Vector3.forward * 10f + Vector3.up * 1f;
            transform.LookAt(lookTarget);

            // Nitro FOV kick (smooth).
            float targetFov = nitroActive ? NitroFov : BaseFov;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 4f);

            // Shake: decaying random offset.
            if (shakeTrauma > 0f)
            {
                shakeElapsed += Time.deltaTime;
                float remaining = 1f - Mathf.Clamp01(shakeElapsed / shakeDuration);
                float amount = shakeTrauma * remaining * remaining;
                transform.position += new Vector3(
                    Random.Range(-1f, 1f) * amount * 0.6f,
                    Random.Range(-1f, 1f) * amount * 0.6f,
                    0f);
                if (remaining <= 0f)
                {
                    shakeTrauma = 0f;
                }
            }
        }
    }
}
