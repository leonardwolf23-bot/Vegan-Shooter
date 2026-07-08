# Multiplayer Setup

## Architektur

```
Steam Lobby  →  Host startet Mirror  →  FizzySteamworks Transport  →  6 Spieler (3v3)
```

| Komponente | Aufgabe |
|------------|---------|
| `SteamBootstrap` | Initialisiert Steam API |
| `SteamLobbyManager` | Erstellt/findet Lobbies, verbindet Spieler |
| `PlantStrikeNetworkManager` | Mirror NetworkManager, Team-Zuweisung |
| `NetworkGameManager` | Synchronisiert Runden, Score, Phasen |
| `NetworkPlayerController` | Bewegung (Server-authoritative Input) |
| `NetworkWeaponManager` | Waffen-Commands vom Client zum Server |
| `NetworkPlayerHealth` | Schaden-Synchronisation |

## Szene-Hierarchie

Erstelle eine Szene `Assets/Scenes/Main.unity`:

```
Main
├── SteamBootstrap
├── SteamLobbyManager
├── PlantStrikeNetworkManager
│   └── Transport: FizzySteamworks
├── GameBootstrap
├── GameManager
├── NetworkGameManager
├── TeamManager
├── RescueGameMode
├── FarmyardMapGenerator
├── MapLoader
├── MainMenuCanvas
│   ├── MainMenuUI
│   └── LobbyUI
└── EventSystem
```

## Player Prefab (Networked)

```
NetworkPlayer (Prefab)
├── NetworkIdentity
├── NetworkPlayerIdentity
├── NetworkPlayerController
├── NetworkPlayerHealth
├── NetworkWeaponManager
├── CharacterController
├── FirstPersonController
├── PlayerHealth
├── PlayerInteractor
├── Body
│   └── Camera
│       ├── MouseLook
│       ├── SmokeVisionBlocker
│       └── FlashEffectReceiver
└── WeaponHolder
    ├── TomatoLauncher
    ├── BeanSprayer
    ├── CarrotSniper
    ├── AvocadoShotgun
    ├── WatermelonCannon
    ├── CucumberKnife
    ├── SmokeGrenade
    └── FlashGrenade
```

**Wichtig:** Den Player Prefab in `PlantStrikeNetworkManager` → `Player Prefab` zuweisen.

## FizzySteamworks Transport

1. Mirror installiert sich über `Packages/manifest.json`
2. In Unity: `Assets/Mirror/Transports/FizzySteamworks/` ist enthalten
3. Am `PlantStrikeNetworkManager`:
   - Transport-Komponente: **FizzySteamworks** hinzufügen
   - `PlantStrikeNetworkManager` → Transport zuweisen

## Lokal testen (ohne Steam)

1. Build erstellen oder ParrelSync für zwei Editor-Instanzen nutzen
2. **Host** klicken → startet lokalen Mirror-Host
3. Zweite Instanz: `localhost` als Adresse

Alternativ ohne UI:
```csharp
PlantStrikeNetworkManager.Instance.StartHost();
// Zweiter Client:
PlantStrikeNetworkManager.Instance.networkAddress = "localhost";
PlantStrikeNetworkManager.Instance.StartClient();
```

## 3v3 Team-Balance

- `TeamManager.AssignBalancedTeam()` weist Spieler automatisch zu
- Max. 3 pro Team (`MatchSettings.PlayersPerTeam`)
- Bei 7. Spieler: Wartet auf freien Slot

## Netzwerk-Regeln

- **Friendly Fire:** Aus (TeamUtility prüft Schaden)
- **Schaden:** Server-authoritative via Commands
- **Tiere:** Server verwaltet Herden-Status
- **Rauch:** Lokal gespawnt, visuell auf allen Clients

## Bekannte Limitierungen

- Kein Lag Compensation für Hitscan (Phase 2)
- Kein Dedicated Server (nur P2P via Steam)
- Projektile noch nicht vollständig netzwerk-synchronisiert

## Debugging

| Problem | Lösung |
|---------|--------|
| Spieler spawnt nicht | Player Prefab im NetworkManager? |
| Keine Verbindung | FizzySteamworks Transport gesetzt? |
| Steam Lobby leer | Steam läuft? App-ID 480? |
| Waffen schießen nicht | NetworkWeaponManager am Player? |
