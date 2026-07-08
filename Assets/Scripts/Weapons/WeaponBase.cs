using UnityEngine;
using VeganShooter.Projectiles;

namespace VeganShooter.Weapons
{
    public abstract class WeaponBase : MonoBehaviour
    {
        [SerializeField] protected WeaponData data;
        [SerializeField] protected Transform firePoint;
        [SerializeField] protected AudioSource audioSource;

        protected int currentAmmo;
        protected float nextFireTime;
        protected bool isReloading;
        protected GameObject owner;

        public WeaponData Data => data;
        public int CurrentAmmo => currentAmmo;
        public bool IsReloading => isReloading;

        public void SetOwner(GameObject newOwner) => owner = newOwner;

        protected virtual void Awake()
        {
            if (data) currentAmmo = data.magazineSize;
        }

        public virtual bool TryFire()
        {
            if (isReloading || Time.time < nextFireTime) return false;
            if (currentAmmo <= 0)
            {
                Reload();
                return false;
            }

            Fire();
            currentAmmo--;
            nextFireTime = Time.time + data.fireRate;
            return true;
        }

        protected abstract void Fire();

        public virtual void Reload()
        {
            if (isReloading || currentAmmo == data.magazineSize) return;
            isReloading = true;
            if (data.reloadSound && audioSource)
                audioSource.PlayOneShot(data.reloadSound);
            Invoke(nameof(FinishReload), data.reloadTime);
        }

        protected void FinishReload()
        {
            currentAmmo = data.magazineSize;
            isReloading = false;
        }

        protected void SpawnProjectile(Vector3 direction, float damageOverride = -1f)
        {
            if (!data.projectilePrefab || !firePoint) return;

            var projectile = Instantiate(data.projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
            var proj = projectile.GetComponent<Projectile>();
            if (proj)
            {
                float dmg = damageOverride >= 0f ? damageOverride : data.damage;
                proj.Initialize(direction, data.projectileSpeed, dmg, data.splashRadius, data.splashDamage, owner);
            }

            if (data.muzzleFlashPrefab)
                Destroy(Instantiate(data.muzzleFlashPrefab, firePoint.position, firePoint.rotation), 0.1f);
        }

        protected Vector3 ApplySpread(Vector3 direction)
        {
            if (data.spread <= 0f) return direction;
            return Quaternion.Euler(
                Random.Range(-data.spread, data.spread),
                Random.Range(-data.spread, data.spread),
                0f
            ) * direction;
        }
    }
}
