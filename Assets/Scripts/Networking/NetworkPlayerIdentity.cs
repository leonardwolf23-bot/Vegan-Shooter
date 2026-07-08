using Mirror;
using UnityEngine;
using VeganShooter.Game;
using VeganShooter.Player;

namespace VeganShooter.Networking
{
    public class NetworkPlayerIdentity : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnTeamChanged))]
        Team team;

        [SyncVar]
        string playerName;

        PlayerInteractor interactor;

        public Team Team => team;
        public string PlayerName => playerName;

        public override void OnStartLocalPlayer()
        {
            interactor = GetComponent<PlayerInteractor>();
            if (interactor) interactor.Team = team;

            CmdSetPlayerName($"Spieler_{netId}");
        }

        [Command]
        void CmdSetPlayerName(string name)
        {
            playerName = name;
        }

        [Server]
        public void ServerSetTeam(Team newTeam)
        {
            team = newTeam;
        }

        void OnTeamChanged(Team oldTeam, Team newTeam)
        {
            if (interactor) interactor.Team = newTeam;
        }
    }
}
