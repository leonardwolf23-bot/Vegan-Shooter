using Mirror;
using UnityEngine;
using VeganShooter.Player;

namespace VeganShooter.Networking
{
    [RequireComponent(typeof(CharacterController))]
    public class NetworkPlayerController : NetworkBehaviour
    {
        [SerializeField] FirstPersonController controller;
        [SerializeField] MouseLook mouseLook;
        [SerializeField] Transform bodyTransform;
        [SerializeField] Camera playerCamera;
        [SerializeField] AudioListener audioListener;

        [SyncVar]
        Vector3 syncPosition;

        [SyncVar]
        Quaternion syncRotation;

        [SyncVar]
        float syncPitch;

        CharacterController characterController;
        Vector2 moveInput;
        Vector2 lookInput;
        bool sprintInput;
        bool crouchInput;
        bool jumpInput;

        void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public override void OnStartLocalPlayer()
        {
            if (playerCamera) playerCamera.enabled = true;
            if (audioListener) audioListener.enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
        }

        public override void OnStartClient()
        {
            if (!isLocalPlayer)
            {
                if (playerCamera) playerCamera.enabled = false;
                if (audioListener) audioListener.enabled = false;
            }
        }

        void Update()
        {
            if (!isLocalPlayer) return;
            ReadInput();
            controller.Move(moveInput, sprintInput, crouchInput, jumpInput);
            mouseLook.Look(lookInput);
            CmdSendState(transform.position, bodyTransform.rotation, mouseLook.Pitch);
        }

        void ReadInput()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (kb != null)
            {
                float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
                float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
                moveInput = new Vector2(x, y).normalized;
                sprintInput = kb.leftShiftKey.isPressed;
                crouchInput = kb.leftCtrlKey.isPressed;
                jumpInput = kb.spaceKey.wasPressedThisFrame;
            }
            lookInput = mouse != null ? mouse.delta.ReadValue() * 0.1f : Vector2.zero;
#else
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            sprintInput = Input.GetKey(KeyCode.LeftShift);
            crouchInput = Input.GetKey(KeyCode.LeftControl);
            jumpInput = Input.GetKeyDown(KeyCode.Space);
#endif
        }

        [Command]
        void CmdSendState(Vector3 position, Quaternion bodyRotation, float pitch)
        {
            syncPosition = position;
            syncRotation = bodyRotation;
            syncPitch = pitch;
        }

        void FixedUpdate()
        {
            if (isLocalPlayer) return;
            transform.position = Vector3.Lerp(transform.position, syncPosition, Time.fixedDeltaTime * 15f);
            bodyTransform.rotation = Quaternion.Slerp(bodyTransform.rotation, syncRotation, Time.fixedDeltaTime * 15f);
            mouseLook.transform.localRotation = Quaternion.Euler(syncPitch, 0f, 0f);
        }
    }
}
