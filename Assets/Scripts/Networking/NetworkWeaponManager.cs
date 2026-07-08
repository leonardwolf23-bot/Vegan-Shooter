using Mirror;
using UnityEngine;
using VeganShooter.Weapons;

namespace VeganShooter.Networking
{
    public class NetworkWeaponManager : NetworkBehaviour
    {
        [SerializeField] WeaponManager weaponManager;

        void Update()
        {
            if (!isLocalPlayer) return;

#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (mouse?.leftButton.wasPressedThisFrame == true) CmdFire();
            if (kb?.rKey.wasPressedThisFrame == true) CmdReload();
            if (kb?.eKey.wasPressedThisFrame == true) CmdNextWeapon();
            if (kb?.qKey.wasPressedThisFrame == true) CmdPrevWeapon();
#else
            if (Input.GetButtonDown("Fire1")) CmdFire();
            if (Input.GetKeyDown(KeyCode.R)) CmdReload();
            if (Input.GetKeyDown(KeyCode.E)) CmdNextWeapon();
            if (Input.GetKeyDown(KeyCode.Q)) CmdPrevWeapon();
#endif
        }

        [Command]
        void CmdFire()
        {
            var weapon = weaponManager.CurrentWeapon;
            if (weapon) weapon.TryFire();
        }

        [Command]
        void CmdReload() => weaponManager.Reload();

        [Command]
        void CmdNextWeapon() => weaponManager.NextWeapon();

        [Command]
        void CmdPrevWeapon() => weaponManager.PreviousWeapon();
    }
}
