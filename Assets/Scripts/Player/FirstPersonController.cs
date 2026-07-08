using UnityEngine;

namespace VeganShooter.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float walkSpeed = 5f;
        [SerializeField] float sprintSpeed = 8f;
        [SerializeField] float crouchSpeed = 2.5f;
        [SerializeField] float jumpHeight = 1.2f;
        [SerializeField] float gravity = -20f;

        [Header("Crouch")]
        [SerializeField] float standingHeight = 2f;
        [SerializeField] float crouchHeight = 1f;
        [SerializeField] float crouchTransitionSpeed = 10f;

        CharacterController controller;
        Vector3 velocity;
        bool isCrouching;
        float currentHeight;

        public bool IsGrounded => controller.isGrounded;
        public bool IsSprinting { get; private set; }
        public bool IsCrouching => isCrouching;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            currentHeight = standingHeight;
            controller.height = standingHeight;
        }

        public void Move(Vector2 input, bool sprint, bool crouch, bool jump)
        {
            if (controller.isGrounded && velocity.y < 0f)
                velocity.y = -2f;

            isCrouching = crouch;
            float targetHeight = isCrouching ? crouchHeight : standingHeight;
            currentHeight = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);
            controller.height = currentHeight;

            IsSprinting = sprint && !isCrouching && input.y > 0f;
            float speed = isCrouching ? crouchSpeed : (IsSprinting ? sprintSpeed : walkSpeed);

            Vector3 move = transform.right * input.x + transform.forward * input.y;
            controller.Move(move * speed * Time.deltaTime);

            if (jump && controller.isGrounded && !isCrouching)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
