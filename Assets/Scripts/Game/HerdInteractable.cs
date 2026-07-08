using UnityEngine;
using VeganShooter.Player;

namespace VeganShooter.Game
{
    public class HerdInteractable : MonoBehaviour
    {
        [SerializeField] float interactRadius = 3f;
        [SerializeField] float progressPerSecond = 1f / MatchSettings.RescueInteractTime;

        AnimalHerd boundHerd;
        PlayerInteractor currentInteractor;

        public void BindHerd(AnimalHerd herd) => boundHerd = herd;

        void Update()
        {
            if (!boundHerd || boundHerd.State != HerdState.Captive) return;

            currentInteractor = FindInteractorInRange();
            if (currentInteractor && currentInteractor.Team == Team.Activists)
                boundHerd.AddGateProgress(progressPerSecond * Time.deltaTime, Team.Activists);
        }

        PlayerInteractor FindInteractorInRange()
        {
            var colliders = Physics.OverlapSphere(transform.position, interactRadius);
            foreach (var col in colliders)
            {
                var interactor = col.GetComponentInParent<PlayerInteractor>();
                if (interactor) return interactor;
            }
            return null;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactRadius);
        }
    }
}
