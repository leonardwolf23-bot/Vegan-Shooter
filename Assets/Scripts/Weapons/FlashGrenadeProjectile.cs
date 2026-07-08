using UnityEngine;
using VeganShooter.UI;

namespace VeganShooter.Weapons
{
    public class FlashGrenadeProjectile : MonoBehaviour
    {
        float radius;
        float duration;
        GameObject owner;
        bool detonated;

        public void Configure(float effectRadius, float effectDuration, GameObject thrower)
        {
            radius = effectRadius;
            duration = effectDuration;
            owner = thrower;
        }

        void OnCollisionEnter(Collision collision)
        {
            if (detonated) return;
            detonated = true;
            FlashNearbyPlayers(transform.position);
            Destroy(gameObject);
        }

        void FlashNearbyPlayers(Vector3 center)
        {
            var colliders = Physics.OverlapSphere(center, radius);
            foreach (var col in colliders)
            {
                var flashTarget = col.GetComponentInParent<FlashEffectReceiver>();
                if (flashTarget)
                    flashTarget.ApplyFlash(duration);
            }
        }
    }
}
