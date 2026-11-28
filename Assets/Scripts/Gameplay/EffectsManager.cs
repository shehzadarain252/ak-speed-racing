using System.Collections;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Particle effects built entirely in code (no pre-made prefabs):
    /// smoke, sparks, confetti, coin bursts, rain control and camera shake.
    /// Particle counts are kept modest for low-end Android devices.
    /// </summary>
    public class EffectsManager : MonoBehaviour
    {
        public static EffectsManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private ParticleSystem CreateBurstSystem(string name, Color color, float size, float speed, float lifetime, int maxParticles)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.maxParticles = maxParticles;
            main.startColor = color;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = color;
            return ps;
        }

        public void PlaySparks(Vector3 position)
        {
            ParticleSystem ps = CreateBurstSystem("Sparks", new Color(1f, 0.7f, 0.1f, 1f), 0.15f, 12f, 0.6f, 80);
            ps.transform.position = position + Vector3.up;
            ps.Emit(60);
            Destroy(ps.gameObject, 2f);
        }

        public void PlaySmoke(Vector3 position)
        {
            ParticleSystem ps = CreateBurstSystem("Smoke", new Color(0.7f, 0.7f, 0.7f, 0.6f), 0.6f, 3f, 1.2f, 40);
            ps.transform.position = position;
            ps.Emit(8);
            Destroy(ps.gameObject, 2f);
        }

        public void PlayCoinBurst(Vector3 position)
        {
            ParticleSystem ps = CreateBurstSystem("CoinBurst", new Color(1f, 0.85f, 0.2f, 1f), 0.2f, 6f, 0.8f, 60);
            ps.transform.position = position;
            ps.Emit(30);
            Destroy(ps.gameObject, 2f);
        }

        public void PlayConfetti(Vector3 position)
        {
            ParticleSystem ps = CreateBurstSystem("Confetti", new Color(0.9f, 0.3f, 0.8f, 1f), 0.25f, 9f, 1.8f, 200);
            ps.transform.position = position;
            ParticleSystem.MainModule main = ps.main;
            main.gravityModifier = 0.6f;
            ps.Emit(150);
            Destroy(ps.gameObject, 3f);
        }

        // ---- Camera shake (drives CameraController) ----

        public void ShakeCamera(float intensity, float duration)
        {
            if (CameraController.Instance != null)
            {
                CameraController.Instance.Shake(intensity, duration);
            }
        }
    }
}
