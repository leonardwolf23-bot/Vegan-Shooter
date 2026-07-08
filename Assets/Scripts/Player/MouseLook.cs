using UnityEngine;

namespace VeganShooter.Player
{
    public class MouseLook : MonoBehaviour
    {
        [SerializeField] Transform playerBody;
        [SerializeField] float sensitivity = 2f;
        [SerializeField] float minPitch = -89f;
        [SerializeField] float maxPitch = 89f;

        float pitch;

        public float Pitch => pitch;

        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Look(Vector2 lookInput)
        {
            float mouseX = lookInput.x * sensitivity;
            float mouseY = lookInput.y * sensitivity;

            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}
