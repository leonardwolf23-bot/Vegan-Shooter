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
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                damageable?.TakeDamage(data.damage, hit.point, hit.normal);
            }

            if (data.muzzleFlashPrefab && firePoint)
                Destroy(Instantiate(data.muzzleFlashPrefab, firePoint.position, firePoint.rotation), 0.1f);

            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
