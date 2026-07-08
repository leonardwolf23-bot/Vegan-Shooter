using UnityEngine;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Tomaten-Werfer: Explodiert beim Aufprall und macht Flächenschaden.
    /// CS-Äquivalent: Granate / leichter Explosiv-Launcher
    /// </summary>
    public class TomatoLauncher : WeaponBase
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
