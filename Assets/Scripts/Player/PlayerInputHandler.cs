using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace VeganShooter.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] FirstPersonController controller;
        [SerializeField] MouseLook mouseLook;
        [SerializeField] Weapons.WeaponManager weaponManager;

        void Update()
        {
            if (GetComponent<Networking.NetworkPlayerController>()) return;

            Vector2 move = ReadMove();
            Vector2 look = ReadLook();
            bool sprint = ReadSprint();
            bool crouch = ReadCrouch();
            bool jump = ReadJump();

            controller.Move(move, sprint, crouch, jump);
            mouseLook.Look(look);

            if (ReadFireDown()) weaponManager.TryFire();
            if (ReadReloadDown()) weaponManager.Reload();
            if (ReadNextWeapon()) weaponManager.NextWeapon();
            if (ReadPrevWeapon()) weaponManager.PreviousWeapon();
        }

        Vector2 ReadMove()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;
            float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            return new Vector2(x, y).normalized;
#else
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
#endif
        }

        Vector2 ReadLook()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = Mouse.current;
            return mouse != null ? mouse.delta.ReadValue() * 0.1f : Vector2.zero;
#else
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
        }

        bool ReadSprint()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.leftShiftKey.isPressed ?? false;
#else
            return Input.GetKey(KeyCode.LeftShift);
#endif
        }

        bool ReadCrouch()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.leftCtrlKey.isPressed ?? false;
#else
            return Input.GetKey(KeyCode.LeftControl);
#endif
        }

        bool ReadJump()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.spaceKey.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }

        bool ReadFireDown()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current?.leftButton.wasPressedThisFrame ?? false;
#else
            return Input.GetButtonDown("Fire1");
#endif
        }

        bool ReadReloadDown()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.rKey.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(KeyCode.R);
#endif
        }

        bool ReadNextWeapon()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.eKey.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(KeyCode.E);
#endif
        }

        bool ReadPrevWeapon()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.qKey.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(KeyCode.Q);
#endif
        }
    }
}
