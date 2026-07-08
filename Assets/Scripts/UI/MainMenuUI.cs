using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if STEAMWORKS
using Steamworks;
#endif
using VeganShooter.Steam;

namespace VeganShooter.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] GameObject mainPanel;
        [SerializeField] GameObject lobbyPanel;
        [SerializeField] Button hostButton;
        [SerializeField] Button findGamesButton;
        [SerializeField] Button quitButton;
        [SerializeField] Text statusText;

        void Start()
        {
            if (hostButton) hostButton.onClick.AddListener(OnHostClicked);
            if (findGamesButton) findGamesButton.onClick.AddListener(OnFindGamesClicked);
            if (quitButton) quitButton.onClick.AddListener(() => Application.Quit());

            if (SteamLobbyManager.Instance)
                SteamLobbyManager.Instance.OnStatusMessage += SetStatus;
        }

        void OnDestroy()
        {
            if (SteamLobbyManager.Instance)
                SteamLobbyManager.Instance.OnStatusMessage -= SetStatus;
        }

        void OnHostClicked()
        {
            ShowLobby();
            SteamLobbyManager.Instance?.CreateLobby();
        }

        void OnFindGamesClicked()
        {
            ShowLobby();
            SteamLobbyManager.Instance?.RefreshLobbyList();
        }

        void ShowLobby()
        {
            if (mainPanel) mainPanel.SetActive(false);
            if (lobbyPanel) lobbyPanel.SetActive(true);
        }

        void SetStatus(string message)
        {
            if (statusText) statusText.text = message;
        }
    }
}
