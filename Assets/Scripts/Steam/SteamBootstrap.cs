using System;
using UnityEngine;
#if STEAMWORKS
using Steamworks;
#endif

namespace VeganShooter.Steam
{
    public class SteamBootstrap : MonoBehaviour
    {
        public static SteamBootstrap Instance { get; private set; }
        public static bool IsInitialized { get; private set; }

        [SerializeField] uint appId = 480;
        [SerializeField] bool dontDestroyOnLoad = true;

        public event Action OnSteamInitialized;
        public event Action OnSteamShutdown;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);
            TryInitialize();
        }

        void TryInitialize()
        {
#if STEAMWORKS
            try
            {
                if (SteamAPI.RestartAppIfNecessary(new AppId_t(appId)))
                {
                    Application.Quit();
                    return;
                }

                IsInitialized = SteamAPI.Init();
                if (IsInitialized)
                {
                    Debug.Log($"[Steam] Initialisiert — {SteamFriends.GetPersonaName()}");
                    OnSteamInitialized?.Invoke();
                }
                else
                {
                    Debug.LogWarning("[Steam] Initialisierung fehlgeschlagen. Läuft Steam?");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Steam] Nicht verfügbar: {e.Message}");
                IsInitialized = false;
            }
#else
            Debug.Log("[Steam] Steamworks nicht kompiliert — nutze STEAMWORKS define für Release-Builds.");
            IsInitialized = false;
#endif
        }

        void Update()
        {
#if STEAMWORKS
            if (IsInitialized) SteamAPI.RunCallbacks();
#endif
        }

        void OnDestroy()
        {
#if STEAMWORKS
            if (IsInitialized)
            {
                SteamAPI.Shutdown();
                IsInitialized = false;
                OnSteamShutdown?.Invoke();
            }
#endif
            if (Instance == this) Instance = null;
        }
    }
}
