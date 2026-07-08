using UnityEngine;
using VeganShooter.Core;

namespace VeganShooter.Projectiles
{
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float lifetime = 5f;
        [SerializeField] GameObject impactEffect;

        Rigidbody rb;
        float damage;
        float splashRadius;
        float splashDamage;
        GameObject owner;
        bool hasHit;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            Destroy(gameObject, lifetime);
        }

        public void Initialize(Vector3 direction, float speed, float damage, float splashRadius = 0f, float splashDamage = 0f, GameObject attacker = null)
        {
            this.damage = damage;
            this.splashRadius = splashRadius;
            this.splashDamage = splashDamage;
            owner = attacker;
            rb.velocity = direction.normalized * speed;
        }

        void OnCollisionEnter(Collision collision)
        {
            if (hasHit) return;
            hasHit = true;

            ContactPoint contact = collision.GetContact(0);
            ApplyDamage(contact.point, contact.normal, collision.collider);

            if (splashRadius > 0f)
                ApplySplashDamage(contact.point);

            if (impactEffect)
                Destroy(Instantiate(impactEffect, contact.point, Quaternion.LookRotation(contact.normal)), 2f);

            Destroy(gameObject);
        }

        void ApplyDamage(Vector3 point, Vector3 normal, Collider directHit)
        {
            if (!TeamUtility.CanDamage(owner, directHit.gameObject)) return;
            var damageable = directHit.GetComponentInParent<IDamageable>();
            if (damageable is Player.PlayerHealth health)
                health.TakeDamage(damage, point, normal, owner);
            else
                damageable?.TakeDamage(damage, point, normal);
        }

        void ApplySplashDamage(Vector3 center)
        {
            Collider[] hits = Physics.OverlapSphere(center, splashRadius);
            foreach (var hit in hits)
            {
                if (!TeamUtility.CanDamage(owner, hit.gameObject)) continue;

                var damageable = hit.GetComponentInParent<IDamageable>();
                if (damageable == null || !damageable.IsAlive) continue;

                float distance = Vector3.Distance(center, hit.ClosestPoint(center));
                float falloff = 1f - (distance / splashRadius);
                float finalDamage = splashDamage > 0f ? splashDamage * falloff : damage * falloff;

                if (damageable is Player.PlayerHealth health)
                    health.TakeDamage(finalDamage, hit.ClosestPoint(center), (hit.transform.position - center).normalized, owner);
                else
                    damageable.TakeDamage(finalDamage, hit.ClosestPoint(center), (hit.transform.position - center).normalized);
            }
        }
    }
}
