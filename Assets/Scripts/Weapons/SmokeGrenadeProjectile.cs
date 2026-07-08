using UnityEngine;
using VeganShooter.Effects;

namespace VeganShooter.Weapons
{
    public class SmokeGrenadeProjectile : MonoBehaviour
    {
        float radius;
        float duration;
        GameObject effectPrefab;
        GameObject owner;
        bool detonated;

        public void Configure(float effectRadius, float effectDuration, GameObject effect, GameObject thrower)
        {
            radius = effectRadius;
            duration = effectDuration;
            effectPrefab = effect;
            owner = thrower;
        }

        void OnCollisionEnter(Collision collision)
        {
            if (detonated) return;
            detonated = true;
            ContactPoint contact = collision.GetContact(0);
            SpawnSmoke(contact.point);
            Destroy(gameObject);
        }

        void SpawnSmoke(Vector3 position)
        {
            var smokeGo = effectPrefab ? Instantiate(effectPrefab, position, Quaternion.identity)
                                       : new GameObject("SmokeCloud");
            if (!effectPrefab) smokeGo.transform.position = position;

            var cloud = smokeGo.GetComponent<SmokeCloud>() ?? smokeGo.AddComponent<SmokeCloud>();
            cloud.Initialize(radius, duration);
        }
    }
}
