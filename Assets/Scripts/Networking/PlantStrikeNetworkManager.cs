using Mirror;
using UnityEngine;
using VeganShooter.Game;

namespace VeganShooter.Networking
{
    public class PlantStrikeNetworkManager : NetworkManager
    {
        [Header("Plant Strike")]
        [SerializeField] MapDefinition defaultMap;
        [SerializeField] FarmyardMapGenerator mapGenerator;

        public static PlantStrikeNetworkManager Instance { get; private set; }

        public override void Awake()
        {
            base.Awake();
            Instance = this;
        }

        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            base.OnServerAddPlayer(conn);

            var identity = conn.identity.GetComponent<NetworkPlayerIdentity>();
            var teamManager = FindObjectOfType<TeamManager>();
            if (identity && teamManager)
            {
                Team team = teamManager.AssignBalancedTeam(identity.netId);
                identity.ServerSetTeam(team);
                teamManager.TeleportToSpawn(conn.identity.gameObject, team);
            }
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            var identity = conn.identity ? conn.identity.GetComponent<NetworkPlayerIdentity>() : null;
            if (identity)
            {
                var teamManager = FindObjectOfType<TeamManager>();
                teamManager?.UnregisterPlayer(identity.netId);
            }
            base.OnServerDisconnect(conn);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            SpawnWorldSystems();
        }

        [Server]
        void SpawnWorldSystems()
        {
            if (!NetworkServer.active) return;

            if (mapGenerator && defaultMap)
                mapGenerator.Generate(defaultMap);

            var gameManager = FindObjectOfType<NetworkGameManager>();
            if (gameManager)
                gameManager.ServerBeginMatch();
        }

        public void StartHostGame()
        {
            if (!Steam.SteamBootstrap.IsInitialized)
            {
                Debug.LogWarning("Steam nicht initialisiert — starte lokalen Host.");
            }
            StartHost();
        }

        public void JoinGame(string address)
        {
            networkAddress = address;
            StartClient();
        }
    }
}
