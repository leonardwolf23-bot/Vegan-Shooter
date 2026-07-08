using UnityEngine;
using VeganShooter.Core;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Avocado-Shotgun: Mehrere Projektile mit Spread — perfekt für Nahkampf.
    /// CS-Äquivalent: Shotgun
    /// </summary>
    public class AvocadoShotgun : WeaponBase
    {
        [SerializeField] Camera playerCamera;

        protected override void Fire()
        {
            if (!playerCamera) return;

            Vector3 origin = playerCamera.transform.position;

            for (int i = 0; i < data.pellets; i++)
            {
                Vector3 direction = ApplySpread(playerCamera.transform.forward);
                if (Physics.Raycast(origin, direction, out RaycastHit hit, data.range))
                {
                    if (!TeamUtility.CanDamage(owner, hit.collider.gameObject)) continue;
                    var damageable = hit.collider.GetComponentInParent<IDamageable>();
                    if (damageable is Player.PlayerHealth health)
                        health.TakeDamage(data.damage, hit.point, hit.normal, owner);
                    else
                        damageable?.TakeDamage(data.damage, hit.point, hit.normal);
                }
            }

            if (data.muzzleFlashPrefab && firePoint)
                Destroy(Instantiate(data.muzzleFlashPrefab, firePoint.position, firePoint.rotation), 0.1f);

            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
