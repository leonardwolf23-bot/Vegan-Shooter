using UnityEngine;
using VeganShooter.Effects;

namespace VeganShooter.Weapons
{
    public enum VeganWeaponType
    {
        TomatoLauncher,
        WatermelonCannon,
        CarrotSniper,
        AvocadoShotgun,
        BeanSprayer,
        CucumberKnife,
        SmokeGrenade,
        FlashGrenade
    }

    [CreateAssetMenu(fileName = "NewVeganWeapon", menuName = "Vegan Shooter/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        public string displayName;
        [TextArea] public string description;
        public VeganWeaponType weaponType;
        public Sprite icon;
        public int buyPrice = 0;

        [Header("Stats")]
        public float damage = 25f;
        public float fireRate = 0.15f;
        public int magazineSize = 30;
        public float reloadTime = 2f;
        public float range = 100f;
        public float projectileSpeed = 40f;
        public float spread = 0f;
        public int pellets = 1;
        public float splashRadius = 0f;
        public float splashDamage = 0f;
        public float effectDuration = 0f;
        public float effectRadius = 0f;

        [Header("Feel")]
        public float recoil = 1f;
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public GameObject projectilePrefab;
        public GameObject muzzleFlashPrefab;
        public GameObject effectPrefab;
    }
}
