using UnityEngine;

namespace VeganShooter.Weapons
{
    /// <summary>
    /// Wassermelonen-Kanone: Langsam, schwer, brutal — ein Schuss, viel Schaden.
    /// CS-Äquivalent: AWP / schwere Waffe
    /// </summary>
    public class WatermelonCannon : WeaponBase
    {
        [SerializeField] float knockbackForce = 5f;

        protected override void Fire()
        {
            Vector3 direction = ApplySpread(firePoint.forward);
            SpawnProjectile(direction, data.damage);

            // Leichter Rückstoß-Effekt auf die Kamera
            var cam = Camera.main;
            if (cam)
                cam.transform.localPosition += Vector3.back * data.recoil * 0.05f;

            if (data.fireSound && audioSource)
                audioSource.PlayOneShot(data.fireSound);
        }
    }
}
