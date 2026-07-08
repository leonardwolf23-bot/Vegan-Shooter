using UnityEngine;
using VeganShooter.Core;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Gurken-Messer: Nahkampfwaffe — hoher Schaden, sehr kurze Reichweite.
    /// CS-Äquivalent: Messer
    /// </summary>
    public class CucumberKnife : WeaponBase
    {
        [SerializeField] float meleeRange = 2f;
        [SerializeField] float meleeArc = 60f;

        protected override void Fire()
        {
            Vector3 origin = firePoint.position;
            Vector3 forward = firePoint.forward;

            Collider[] hits = Physics.OverlapSphere(origin + forward * (meleeRange * 0.5f), meleeRange * 0.5f);
            foreach (var hit in hits)
            {
                Vector3 toTarget = (hit.transform.position - origin).normalized;
                if (Vector3.Angle(forward, toTarget) > meleeArc * 0.5f) continue;

                var damageable = hit.GetComponentInParent<IDamageable>();
                damageable?.TakeDamage(data.damage, hit.ClosestPoint(origin), -forward);
            }

            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
