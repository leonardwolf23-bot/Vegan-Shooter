using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Game
{
    public enum HerdState
    {
        Captive,
        Escaping,
        Rescued,
        Recaptured
    }

    public class AnimalHerd : MonoBehaviour
    {
        [SerializeField] string herdName = "Herde A";
        [SerializeField] AnimalType animalType = AnimalType.Cow;
        [SerializeField] HerdPen pen;
        [SerializeField] RescueZone rescueZone;
        [SerializeField] Transform animalRoot;

        readonly List<AnimalController> animals = new();
        HerdState state = HerdState.Captive;
        float gateOpenProgress;

        public string HerdName => herdName;
        public AnimalType AnimalType => animalType;
        public HerdState State => state;
        public HerdPen Pen => pen;
        public RescueZone RescueZone => rescueZone;
        public int TotalAnimals => animals.Count;
        public int RescuedCount { get; private set; }
        public float GateOpenProgress => gateOpenProgress;

        public event System.Action<HerdState> OnStateChanged;
        public event System.Action<int, int> OnRescueProgress;

        public void Initialize(int animalCount)
        {
            if (!animalRoot) animalRoot = transform;
            animals.Clear();

            for (int i = 0; i < animalCount; i++)
            {
                var animal = AnimalFactory.CreateAnimal(animalType, animalRoot);
                animal.Initialize(this, pen.GetSpawnPosition(i, animalCount));
                animals.Add(animal);
            }

            SetState(HerdState.Captive);
        }

        public void AddGateProgress(float amount, Team team)
        {
            if (state != HerdState.Captive || team != Team.Activists) return;

            gateOpenProgress = Mathf.Clamp01(gateOpenProgress + amount);
            if (gateOpenProgress >= 1f)
                FreeHerd();
        }

        public void FreeHerd()
        {
            if (state != HerdState.Captive) return;
            SetState(HerdState.Escaping);
            pen.OpenGate();
            foreach (var animal in animals)
                animal.StartEscape(rescueZone.transform.position);
        }

        public void NotifyAnimalRescued(AnimalController animal)
        {
            if (state == HerdState.Rescued) return;
            RescuedCount++;
            OnRescueProgress?.Invoke(RescuedCount, animals.Count);

            if (RescuedCount >= animals.Count)
                SetState(HerdState.Rescued);
        }

        public void Recapture()
        {
            if (state == HerdState.Rescued) return;
            SetState(HerdState.Recaptured);
            RescuedCount = 0;
            gateOpenProgress = 0f;
            pen.CloseGate();
            for (int i = 0; i < animals.Count; i++)
                animals[i].ResetToPen(pen.GetSpawnPosition(i, animals.Count));
        }

        void SetState(HerdState newState)
        {
            state = newState;
            OnStateChanged?.Invoke(state);
        }
    }
}
