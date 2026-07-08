using UnityEngine;
using VeganShooter.Effects;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Paprika-Blendgranate: Kurzzeitiger Bildschirm-Flash für Gegner.
    /// </summary>
    public class FlashGrenade : WeaponBase
    {
        protected override void Fire()
        {
            Vector3 direction = ApplySpread(firePoint.forward);
            ThrowEffect(direction);
            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }

        void ThrowEffect(Vector3 direction)
        {
            if (!data.projectilePrefab || !firePoint) return;

            var thrown = Instantiate(data.projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
            var rb = thrown.GetComponent<Rigidbody>();
            if (rb) rb.velocity = direction.normalized * data.projectileSpeed;

            var spawner = thrown.AddComponent<FlashGrenadeProjectile>();
            spawner.Configure(data.effectRadius, data.effectDuration, owner);
        }
    }
}
