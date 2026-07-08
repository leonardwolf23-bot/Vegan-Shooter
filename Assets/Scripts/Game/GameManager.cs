using System;
using UnityEngine;

namespace VeganShooter.Game
{
    public enum GamePhase
    {
        Warmup,
        BuyPhase,
        Combat,
        RoundEnd,
        MatchEnd
    }

    public enum Team
    {
        None,
        Activists,
        Traders
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] int roundsToWin = MatchSettings.RoundsToWin;
        [SerializeField] float roundTime = MatchSettings.RoundTime;
        [SerializeField] float buyPhaseTime = MatchSettings.BuyPhaseTime;
        [SerializeField] float warmupTime = MatchSettings.WarmupTime;
        [SerializeField] int maxPlayersPerTeam = MatchSettings.PlayersPerTeam;

        int activistsScore;
        int tradersScore;
        int currentRound = 1;
        float phaseTimer;
        GamePhase currentPhase = GamePhase.Warmup;

        public int MaxPlayersPerTeam => maxPlayersPerTeam;
        public GamePhase CurrentPhase => currentPhase;
        public int CurrentRound => currentRound;
        public int ActivistsScore => activistsScore;
        public int TradersScore => tradersScore;
        public float PhaseTimeRemaining => phaseTimer;

        public event Action<GamePhase> OnPhaseChanged;
        public event Action<int, int> OnScoreChanged;
        public event Action<int> OnRoundChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void BeginMatch()
        {
            activistsScore = 0;
            tradersScore = 0;
            currentRound = 1;
            StartPhase(GamePhase.Warmup, warmupTime);
        }

        void Update()
        {
            if (currentPhase == GamePhase.MatchEnd) return;

            phaseTimer -= Time.deltaTime;
            if (phaseTimer <= 0f)
                AdvancePhase();
        }

        void AdvancePhase()
        {
            switch (currentPhase)
            {
                case GamePhase.Warmup:
                    StartPhase(GamePhase.BuyPhase, buyPhaseTime);
                    break;
                case GamePhase.BuyPhase:
                    StartPhase(GamePhase.Combat, roundTime);
                    break;
                case GamePhase.Combat:
                    EndRound(Team.Traders);
                    break;
                case GamePhase.RoundEnd:
                    currentRound++;
                    OnRoundChanged?.Invoke(currentRound);
                    StartPhase(GamePhase.BuyPhase, buyPhaseTime);
                    break;
            }
        }

        public void StartPhase(GamePhase phase, float duration)
        {
            currentPhase = phase;
            phaseTimer = duration;
            OnPhaseChanged?.Invoke(phase);
        }

        public void EndRound(Team winner)
        {
            if (winner == Team.Activists) activistsScore++;
            else if (winner == Team.Traders) tradersScore++;

            OnScoreChanged?.Invoke(activistsScore, tradersScore);

            if (activistsScore >= roundsToWin || tradersScore >= roundsToWin)
                StartPhase(GamePhase.MatchEnd, float.MaxValue);
            else
                StartPhase(GamePhase.RoundEnd, 5f);
        }

        public string GetPhaseDisplayName()
        {
            return currentPhase switch
            {
                GamePhase.Warmup => "Aufwärmen",
                GamePhase.BuyPhase => "Ausrüstung wählen",
                GamePhase.Combat => "Befreie die Tiere!",
                GamePhase.RoundEnd => "Rundenende",
                GamePhase.MatchEnd => "Match beendet",
                _ => ""
            };
        }
    }
}
