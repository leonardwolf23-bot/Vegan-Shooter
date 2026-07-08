using UnityEngine;
using VeganShooter.Game;

namespace VeganShooter.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        public Team Team { get; set; }
        public bool IsHoldingInteract { get; private set; }

        public void SetInteractHeld(bool held) => IsHoldingInteract = held;
    }
}
