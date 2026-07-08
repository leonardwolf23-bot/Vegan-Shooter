using System;
using System.Collections.Generic;
using UnityEngine;
#if STEAMWORKS
using Steamworks;
#endif
using VeganShooter.Game;
using VeganShooter.Networking;

namespace VeganShooter.Steam
{
    public class SteamLobbyManager : MonoBehaviour
    {
        public static SteamLobbyManager Instance { get; private set; }

        const string LobbyKeyHost = "host_steam_id";
        const string LobbyKeyMap = "map_id";
        const string LobbyKeyVersion = "version";
        const string GameVersion = "1.0.0";

        [SerializeField] int maxLobbyMembers = MatchSettings.MaxPlayers;

#if STEAMWORKS
        CSteamID currentLobby;
        Callback<LobbyCreated_t> lobbyCreated;
        Callback<LobbyEnter_t> lobbyEntered;
        Callback<LobbyMatchList_t> lobbyMatchList;
        Callback<GameLobbyJoinRequested_t> joinRequested;
#endif

        readonly List<ulong> foundLobbies = new();

        public bool IsInLobby
        {
            get
            {
#if STEAMWORKS
                return currentLobby.IsValid();
#else
                return false;
#endif
            }
        }

        public event Action OnLobbyCreatedEvent;
        public event Action OnLobbyJoined;
        public event Action<List<ulong>> OnLobbyListUpdated;
        public event Action<string> OnStatusMessage;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
#if STEAMWORKS
            if (!SteamBootstrap.IsInitialized) return;

            lobbyCreated = Callback<LobbyCreated_t>.Create(OnSteamLobbyCreated);
            lobbyEntered = Callback<LobbyEnter_t>.Create(OnSteamLobbyEntered);
            lobbyMatchList = Callback<LobbyMatchList_t>.Create(OnSteamLobbyMatchList);
            joinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnSteamJoinRequested);
#endif
        }

        public void CreateLobby()
        {
#if STEAMWORKS
            if (!SteamBootstrap.IsInitialized)
            {
                FallbackHost();
                return;
            }

            OnStatusMessage?.Invoke("Erstelle Steam-Lobby...");
            SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, maxLobbyMembers);
#else
            FallbackHost();
#endif
        }

        public void RefreshLobbyList()
        {
#if STEAMWORKS
            if (!SteamBootstrap.IsInitialized) return;
            foundLobbies.Clear();
            SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterDefault);
            SteamMatchmaking.AddRequestLobbyListResultCountFilter(20);
            SteamMatchmaking.RequestLobbyList();
#endif
        }

        public void JoinLobby(ulong lobbyId)
        {
#if STEAMWORKS
            if (!SteamBootstrap.IsInitialized) return;
            OnStatusMessage?.Invoke("Trete Lobby bei...");
            SteamMatchmaking.JoinLobby(new CSteamID(lobbyId));
#else
            OnStatusMessage?.Invoke("Steam nicht verfügbar.");
#endif
        }

        public void InviteFriends()
        {
#if STEAMWORKS
            if (!IsInLobby) return;
            SteamFriends.ActivateGameOverlayInviteDialog(currentLobby);
#endif
        }

        public void LeaveLobby()
        {
#if STEAMWORKS
            if (IsInLobby)
            {
                SteamMatchmaking.LeaveLobby(currentLobby);
                currentLobby = CSteamID.Nil;
            }
#endif
        }

        void FallbackHost()
        {
            OnStatusMessage?.Invoke("Steam nicht verfügbar — starte lokalen Host.");
            PlantStrikeNetworkManager.Instance?.StartHostGame();
        }

#if STEAMWORKS
        void OnSteamLobbyCreated(LobbyCreated_t callback)
        {
            if (callback.m_eResult != EResult.k_EResultOK)
            {
                OnStatusMessage?.Invoke("Lobby-Erstellung fehlgeschlagen.");
                return;
            }

            currentLobby = new CSteamID(callback.m_ulSteamIDLobby);
            SteamMatchmaking.SetLobbyData(currentLobby, LobbyKeyHost, SteamUser.GetSteamID().ToString());
            SteamMatchmaking.SetLobbyData(currentLobby, LobbyKeyVersion, GameVersion);
            SteamMatchmaking.SetLobbyData(currentLobby, LobbyKeyMap, "farmyard");
            SteamMatchmaking.SetLobbyJoinable(currentLobby, true);

            OnStatusMessage?.Invoke("Lobby erstellt — starte Host...");
            OnLobbyCreatedEvent?.Invoke();
            PlantStrikeNetworkManager.Instance?.StartHostGame();
        }

        void OnSteamLobbyEntered(LobbyEnter_t callback)
        {
            currentLobby = new CSteamID(callback.m_ulSteamIDLobby);
            OnLobbyJoined?.Invoke();

            if (SteamMatchmaking.GetLobbyOwner(currentLobby) == SteamUser.GetSteamID())
                return;

            string hostId = SteamMatchmaking.GetLobbyData(currentLobby, LobbyKeyHost);
            OnStatusMessage?.Invoke("Verbinde mit Host...");
            PlantStrikeNetworkManager.Instance?.JoinGame(hostId);
        }

        void OnSteamLobbyMatchList(LobbyMatchList_t callback)
        {
            foundLobbies.Clear();
            for (int i = 0; i < callback.m_nLobbiesMatching; i++)
            {
                CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);
                string version = SteamMatchmaking.GetLobbyData(lobbyId, LobbyKeyVersion);
                if (version == GameVersion)
                    foundLobbies.Add(lobbyId.m_SteamID);
            }
            OnLobbyListUpdated?.Invoke(new List<ulong>(foundLobbies));
        }

        void OnSteamJoinRequested(GameLobbyJoinRequested_t callback)
        {
            JoinLobby(callback.m_steamIDLobby.m_SteamID);
        }
#endif
    }
}
