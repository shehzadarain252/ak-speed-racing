using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// One coin: rotating, glowing, bobbing. Magnetises toward the player
    /// inside the magnet radius, then collects with a particle burst.
    /// </summary>
    [RequireComponent(typeof(SphereCollider))]
    public class Coin : MonoBehaviour
    {
        public int Value = 1;

        private Transform playerTransform;
        private float bobPhase;
        private bool collected;

        public void Build()
        {
            // Gold coin: flattened cylinder, emissive gold.
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = "CoinVisual";
            visual.transform.SetParent(transform);
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            visual.transform.localScale = new Vector3(0.9f, 0.2f, 0.9f);
            Material gold = new Material(Shader.Find("Standard"));
            gold.color = new Color(1f, 0.8f, 0.2f, 1f);
            gold.SetFloat("_Metallic", 0.9f);
            gold.SetFloat("_Glossiness", 0.9f);
            gold.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.1f, 1f) * 0.8f);
            visual.GetComponent<Renderer>().material = gold;

            // Point light glow (cheap: one small light per coin is too heavy
            // for low-end devices, so the glow is the emissive material only).

            SphereCollider collider = GetComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 1.2f;

            bobPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void OnEnable()
        {
            collected = false;
            CarController player = FindObjectOfType<CarController>();
            playerTransform = player != null ? player.transform : null;
        }

        private void Update()
        {
            // Spin + bob.
            transform.Rotate(0f, 180f * Time.deltaTime, 0f);
            Vector3 pos = transform.position;
            pos.y = 1f + Mathf.Sin(Time.time * 2f + bobPhase) * 0.15f;
            transform.position = pos;

            // Magnet: drift toward the player when close.
            if (playerTransform != null && !collected)
            {
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                if (distance < GameConfig.Data.coinMagnetRadius)
                {
                    transform.position = Vector3.MoveTowards(transform.position, playerTransform.position + Vector3.up * 0.8f, 18f * Time.deltaTime);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;
            if (other.GetComponent<CarController>() != null)
            {
                Collect();
            }
        }

        public void Collect()
        {
            if (collected) return;
            collected = true;
            EffectsManager.Instance.PlayCoinBurst(transform.position);
            AudioManager.Instance.PlayCoin();
            if (RaceManager.Instance != null)
            {
                RaceManager.Instance.OnCoinCollected(Value);
            }
            gameObject.SetActive(false);
        }
    }
}
