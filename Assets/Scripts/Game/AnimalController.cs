using UnityEngine;

namespace VeganShooter.Game
{
    public class AnimalController : MonoBehaviour
    {
        AnimalHerd herd;
        RescueZone targetZone;
        Vector3 penPosition;
        bool isEscaping;
        bool isRescued;

        [SerializeField] float moveSpeed = MatchSettings.AnimalMoveSpeed;
        [SerializeField] float arriveDistance = 1.5f;

        public bool IsRescued => isRescued;

        public void Initialize(AnimalHerd owner, Vector3 startPosition)
        {
            herd = owner;
            penPosition = startPosition;
            transform.position = startPosition;
            isEscaping = false;
            isRescued = false;
        }

        public void StartEscape(Vector3 rescuePoint)
        {
            isEscaping = true;
            isRescued = false;
            targetZone = herd.RescueZone;
        }

        public void ResetToPen(Vector3 position)
        {
            penPosition = position;
            transform.position = position;
            isEscaping = false;
            isRescued = false;
            targetZone = null;
        }

        void Update()
        {
            if (!isEscaping || isRescued) return;

            Vector3 target = targetZone ? targetZone.GetTargetPoint(transform.position) : herd.RescueZone.transform.position;
            Vector3 dir = (target - transform.position);
            dir.y = 0f;

            if (dir.magnitude <= arriveDistance)
            {
                if (targetZone && targetZone.ContainsPoint(transform.position))
                    CompleteRescue();
                return;
            }

            transform.position += dir.normalized * (moveSpeed * Time.deltaTime);
            transform.forward = dir.normalized;
        }

        void CompleteRescue()
        {
            isRescued = true;
            isEscaping = false;
            herd.NotifyAnimalRescued(this);
        }
    }
}
