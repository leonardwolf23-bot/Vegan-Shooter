using Mirror;
using UnityEngine;
using VeganShooter.Game;

namespace VeganShooter.Networking
{
    public class NetworkGameManager : NetworkBehaviour
    {
        [SerializeField] GameManager gameManager;
        [SerializeField] RescueGameMode rescueGameMode;

        [SyncVar(hook = nameof(OnPhaseChanged))]
        GamePhase syncedPhase;

        [SyncVar]
        int activistsScore;

        [SyncVar]
        int tradersScore;

        [SyncVar]
        float phaseTimeRemaining;

        public GamePhase SyncedPhase => syncedPhase;

        void Awake()
        {
            if (!gameManager) gameManager = FindObjectOfType<GameManager>();
            if (!rescueGameMode) rescueGameMode = FindObjectOfType<RescueGameMode>();
        }

        public override void OnStartServer()
        {
            if (rescueGameMode)
            {
                rescueGameMode.OnRoundWon += HandleRoundWon;
                rescueGameMode.SetupHerds();
            }
            if (gameManager)
                gameManager.OnPhaseChanged += HandleLocalPhaseChanged;
        }

        void OnDestroy()
        {
            if (rescueGameMode) rescueGameMode.OnRoundWon -= HandleRoundWon;
            if (gameManager) gameManager.OnPhaseChanged -= HandleLocalPhaseChanged;
        }

        [Server]
        public void ServerBeginMatch()
        {
            gameManager.BeginMatch();
            SyncFromLocal();
        }

        void HandleLocalPhaseChanged(GamePhase phase)
        {
            if (!isServer) return;
            SyncFromLocal();
        }

        void HandleRoundWon(Team winner)
        {
            if (!isServer) return;
            gameManager.EndRound(winner);
            rescueGameMode.ResetRound();
            SyncFromLocal();
        }

        [Server]
        void SyncFromLocal()
        {
            syncedPhase = gameManager.CurrentPhase;
            activistsScore = gameManager.ActivistsScore;
            tradersScore = gameManager.TradersScore;
            phaseTimeRemaining = gameManager.PhaseTimeRemaining;
        }

        void Update()
        {
            if (!isServer || gameManager == null) return;
            phaseTimeRemaining = gameManager.PhaseTimeRemaining;
        }

        void OnPhaseChanged(GamePhase oldPhase, GamePhase newPhase)
        {
            // Clients können hier UI aktualisieren
        }
    }
}
