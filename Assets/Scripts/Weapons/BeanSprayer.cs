using UnityEngine;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Bohnen-Sprüher: Schnelle Feuerrate, wenig Schaden pro Schuss.
    /// CS-Äquivalent: SMG / P90
    /// </summary>
    public class BeanSprayer : WeaponBase
    {
        protected override void Fire()
        {
            Vector3 direction = ApplySpread(firePoint.forward);
            SpawnProjectile(direction);
            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
