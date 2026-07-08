using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VeganShooter.Steam;

namespace VeganShooter.UI
{
    public class LobbyUI : MonoBehaviour
    {
        [SerializeField] Transform lobbyListRoot;
        [SerializeField] GameObject lobbyEntryPrefab;
        [SerializeField] Button refreshButton;
        [SerializeField] Button inviteButton;
        [SerializeField] Button backButton;
        [SerializeField] Text statusText;
        [SerializeField] Text playerCountText;

        void Start()
        {
            if (refreshButton) refreshButton.onClick.AddListener(() => SteamLobbyManager.Instance?.RefreshLobbyList());
            if (inviteButton) inviteButton.onClick.AddListener(() => SteamLobbyManager.Instance?.InviteFriends());
            if (backButton) backButton.onClick.AddListener(OnBack);

            if (SteamLobbyManager.Instance)
            {
                SteamLobbyManager.Instance.OnLobbyListUpdated += PopulateLobbyList;
                SteamLobbyManager.Instance.OnStatusMessage += SetStatus;
                SteamLobbyManager.Instance.OnLobbyJoined += UpdatePlayerCount;
            }
        }

        void OnDestroy()
        {
            if (SteamLobbyManager.Instance)
            {
                SteamLobbyManager.Instance.OnLobbyListUpdated -= PopulateLobbyList;
                SteamLobbyManager.Instance.OnStatusMessage -= SetStatus;
                SteamLobbyManager.Instance.OnLobbyJoined -= UpdatePlayerCount;
            }
        }

        void PopulateLobbyList(List<ulong> lobbies)
        {
            if (!lobbyListRoot) return;

            foreach (Transform child in lobbyListRoot)
                Destroy(child.gameObject);

            for (int i = 0; i < lobbies.Count; i++)
            {
                ulong lobbyId = lobbies[i];
                if (!lobbyEntryPrefab) continue;

                var entry = Instantiate(lobbyEntryPrefab, lobbyListRoot);
                var texts = entry.GetComponentsInChildren<Text>();
                if (texts.Length > 0) texts[0].text = $"Lobby {lobbyId}";
                if (texts.Length > 1) texts[1].text = "3v3";

                var button = entry.GetComponent<Button>();
                if (button)
                {
                    ulong captured = lobbyId;
                    button.onClick.AddListener(() => SteamLobbyManager.Instance?.JoinLobby(captured));
                }
            }

            SetStatus($"{lobbies.Count} Lobbies gefunden.");
        }

        void UpdatePlayerCount()
        {
            if (playerCountText)
                playerCountText.text = "Lobby beigetreten — warte auf Spieler...";
        }

        void SetStatus(string message)
        {
            if (statusText) statusText.text = message;
        }

        void OnBack()
        {
            SteamLobbyManager.Instance?.LeaveLobby();
            gameObject.SetActive(false);
        }
    }
}
