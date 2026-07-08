using UnityEngine;

namespace VeganShooter.Effects
{
    public class SmokeVisionBlocker : MonoBehaviour
    {
        [SerializeField] Camera playerCamera;
        [SerializeField] float checkInterval = 0.1f;

        float nextCheck;
        bool isBlinded;

        public bool IsBlinded => isBlinded;

        void Update()
        {
            if (!playerCamera || Time.time < nextCheck) return;
            nextCheck = Time.time + checkInterval;
            isBlinded = IsCameraInSmoke();
        }

        bool IsCameraInSmoke()
        {
            var smokes = FindObjectsOfType<SmokeCloud>();
            Vector3 camPos = playerCamera.transform.position;
            foreach (var smoke in smokes)
            {
                if (smoke.ContainsPoint(camPos))
                    return true;
            }
            return false;
        }
    }
}
