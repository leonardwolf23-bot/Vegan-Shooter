using UnityEngine;
using VeganShooter.Core;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Karotten-Sniper: Präzisions-Hitscan mit hohem Schaden.
    /// CS-Äquivalent: Sniper Rifle
    /// </summary>
    public class CarrotSniper : WeaponBase
    {
        [SerializeField] Camera playerCamera;

        protected override void Fire()
        {
            if (!playerCamera) return;

            Vector3 origin = playerCamera.transform.position;
            Vector3 direction = ApplySpread(playerCamera.transform.forward);

            if (Physics.Raycast(origin, direction, out RaycastHit hit, data.range))
            {
                if (!TeamUtility.CanDamage(owner, hit.collider.gameObject)) return;
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable is Player.PlayerHealth health)
                    health.TakeDamage(data.damage, hit.point, hit.normal, owner);
                else
                    damageable?.TakeDamage(data.damage, hit.point, hit.normal);
            }

            if (data.muzzleFlashPrefab && firePoint)
                Destroy(Instantiate(data.muzzleFlashPrefab, firePoint.position, firePoint.rotation), 0.1f);

            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
