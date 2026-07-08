using UnityEngine;

namespace VeganShooter.Effects
{
    public class SmokeCloud : MonoBehaviour
    {
        [SerializeField] ParticleSystem smokeParticles;
        [SerializeField] float expandSpeed = 2f;

        float radius;
        float duration;
        float currentRadius;
        SphereCollider trigger;

        public float Radius => currentRadius;

        public void Initialize(float targetRadius, float lifetime)
        {
            radius = targetRadius;
            duration = lifetime;
            currentRadius = 0.5f;

            trigger = gameObject.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = currentRadius;

            if (!smokeParticles)
            {
                smokeParticles = gameObject.AddComponent<ParticleSystem>();
                var main = smokeParticles.main;
                main.startColor = new Color(0.7f, 0.7f, 0.7f, 0.6f);
                main.startSize = 2f;
                main.startLifetime = 3f;
                main.maxParticles = 200;
            }

            Destroy(gameObject, duration);
        }

        void Update()
        {
            currentRadius = Mathf.MoveTowards(currentRadius, radius, expandSpeed * Time.deltaTime);
            if (trigger) trigger.radius = currentRadius;
        }

        public bool ContainsPoint(Vector3 worldPoint)
        {
            return Vector3.Distance(transform.position, worldPoint) <= currentRadius;
        }
    }
}
