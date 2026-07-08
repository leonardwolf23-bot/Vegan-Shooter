using UnityEngine;

namespace VeganShooter.Game
{
    public class RescueZone : MonoBehaviour
    {
        [SerializeField] string zoneName = "Freilauf-Wiese";
        [SerializeField] Vector3 zoneSize = new(10f, 2f, 10f);

        public string ZoneName => zoneName;

        public bool ContainsPoint(Vector3 point)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            return Mathf.Abs(local.x) <= zoneSize.x * 0.5f && Mathf.Abs(local.z) <= zoneSize.z * 0.5f;
        }

        public Vector3 GetTargetPoint(Vector3 fromPosition)
        {
            return transform.position;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 0.3f, 0.35f);
            Gizmos.DrawCube(transform.position, zoneSize);
        }
    }
}
