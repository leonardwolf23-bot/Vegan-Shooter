using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Game
{
    public class RescueGameMode : MonoBehaviour
    {
        [SerializeField] List<AnimalHerd> herds = new();
        [SerializeField] HerdInteractable[] interactables;

        int rescuedHerds;

        public IReadOnlyList<AnimalHerd> Herds => herds;
        public int RescuedHerds => rescuedHerds;
        public int TotalHerds => herds.Count;

        public event System.Action<int, int> OnHerdCountChanged;
        public event System.Action<Team> OnRoundWon;

        public void SetupHerds()
        {
            rescuedHerds = 0;
            for (int i = 0; i < herds.Count; i++)
                herds[i].Initialize(MatchSettings.AnimalsPerHerd);

            if (interactables != null)
            {
                for (int i = 0; i < interactables.Length && i < herds.Count; i++)
                    interactables[i].BindHerd(herds[i]);
            }
        }

        public void RegisterHerd(AnimalHerd herd)
        {
            if (!herds.Contains(herd))
            {
                herds.Add(herd);
                herd.OnStateChanged += HandleHerdStateChanged;
            }
        }

        void OnDestroy()
        {
            foreach (var herd in herds)
                herd.OnStateChanged -= HandleHerdStateChanged;
        }

        void HandleHerdStateChanged(HerdState state)
        {
            if (state != HerdState.Rescued) return;

            rescuedHerds = 0;
            foreach (var herd in herds)
                if (herd.State == HerdState.Rescued) rescuedHerds++;

            OnHerdCountChanged?.Invoke(rescuedHerds, herds.Count);

            if (rescuedHerds >= MatchSettings.HerdsPerMap)
                OnRoundWon?.Invoke(Team.Activists);
        }

        public void ResetRound()
        {
            rescuedHerds = 0;
            foreach (var herd in herds)
                if (herd.State != HerdState.Captive) herd.Recapture();
            OnHerdCountChanged?.Invoke(0, herds.Count);
        }
    }
}
