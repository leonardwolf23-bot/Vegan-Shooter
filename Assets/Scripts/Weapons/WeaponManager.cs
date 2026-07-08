using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Weapons
{
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] List<WeaponBase> weapons = new();
        [SerializeField] Transform weaponHolder;

        int currentIndex;

        public WeaponBase CurrentWeapon => weapons.Count > 0 ? weapons[currentIndex] : null;

        void Start()
        {
            for (int i = 0; i < weapons.Count; i++)
                weapons[i].gameObject.SetActive(i == 0);
        }

        public bool TryFire() => CurrentWeapon?.TryFire() ?? false;

        public void Reload() => CurrentWeapon?.Reload();

        public void NextWeapon() => SwitchWeapon((currentIndex + 1) % weapons.Count);

        public void PreviousWeapon()
        {
            int index = currentIndex - 1;
            if (index < 0) index = weapons.Count - 1;
            SwitchWeapon(index);
        }

        public void SwitchWeapon(int index)
        {
            if (weapons.Count == 0 || index == currentIndex) return;

            weapons[currentIndex].gameObject.SetActive(false);
            currentIndex = index;
            weapons[currentIndex].gameObject.SetActive(true);
        }
    }
}
