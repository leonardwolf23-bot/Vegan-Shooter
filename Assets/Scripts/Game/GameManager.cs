using System;
using System.Collections.Generic;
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
        Greens,    // Vegan-Team
        Processed  // Gegner-Team (Fabrik-Food)
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Round Settings (CS-Style)")]
        [SerializeField] int roundsToWin = 13;
        [SerializeField] float roundTime = 115f;
        [SerializeField] float buyPhaseTime = 20f;
        [SerializeField] float warmupTime = 30f;

        [Header("Teams")]
        [SerializeField] int maxPlayersPerTeam = 5;

        int greensScore;
        int processedScore;
        int currentRound = 1;
        float phaseTimer;
        GamePhase currentPhase = GamePhase.Warmup;

        public GamePhase CurrentPhase => currentPhase;
        public int CurrentRound => currentRound;
        public int GreensScore => greensScore;
        public int ProcessedScore => processedScore;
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

        void Start()
        {
            StartPhase(GamePhase.Warmup, warmupTime);
        }

        void Update()
        {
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
                    EndRound(Team.None); // Zeit abgelaufen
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
            if (winner == Team.Greens) greensScore++;
            else if (winner == Team.Processed) processedScore++;

            OnScoreChanged?.Invoke(greensScore, processedScore);

            if (greensScore >= roundsToWin || processedScore >= roundsToWin)
                StartPhase(GamePhase.MatchEnd, float.MaxValue);
            else
                StartPhase(GamePhase.RoundEnd, 5f);
        }

        public string GetPhaseDisplayName()
        {
            return currentPhase switch
            {
                GamePhase.Warmup => "Aufwärmen",
                GamePhase.BuyPhase => "Einkaufsphase — hol dir dein Gemüse!",
                GamePhase.Combat => "Kampf!",
                GamePhase.RoundEnd => "Rundenende",
                GamePhase.MatchEnd => "Match beendet",
                _ => ""
            };
        }
    }
}
