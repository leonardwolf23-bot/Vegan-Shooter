using UnityEngine;

namespace VeganShooter.Game
{
    public class HerdPen : MonoBehaviour
    {
        [SerializeField] Transform gate;
        [SerializeField] Vector3 penSize = new(8f, 0.1f, 8f);
        [SerializeField] float gateOpenAngle = 90f;

        float currentGateAngle;
        bool isOpen;

        public Vector3 Center => transform.position;
        public bool IsOpen => isOpen;

        public Vector3 GetSpawnPosition(int index, int total)
        {
            float angle = (360f / total) * index;
            float radius = Mathf.Min(penSize.x, penSize.z) * 0.25f;
            Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * radius;
            return transform.position + offset;
        }

        public void OpenGate()
        {
            isOpen = true;
        }

        public void CloseGate()
        {
            isOpen = false;
            currentGateAngle = 0f;
            if (gate) gate.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }

        void Update()
        {
            if (!gate) return;
            float target = isOpen ? gateOpenAngle : 0f;
            currentGateAngle = Mathf.MoveTowards(currentGateAngle, target, 120f * Time.deltaTime);
            gate.localRotation = Quaternion.Euler(0f, currentGateAngle, 0f);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawCube(transform.position, penSize);
        }
    }
}
