# Unity Setup — Schritt für Schritt

## 1. Projekt öffnen

1. Unity Hub → **Add** → Dieses Repo auswählen
2. Unity **6000.x** oder **2022.3 LTS**
3. Warten bis Packages geladen sind (Mirror, Steamworks.NET)

## 2. Szene erstellen

1. **File → New Scene** → Basic
2. Speichern als `Assets/Scenes/Main.unity`

### GameObjects in der Szene anlegen:

| GameObject | Komponenten |
|------------|-------------|
| `SteamBootstrap` | SteamBootstrap |
| `SteamLobbyManager` | SteamLobbyManager |
| `NetworkManager` | PlantStrikeNetworkManager, **FizzySteamworks** |
| `GameSystems` | GameManager, NetworkGameManager, TeamManager, RescueGameMode |
| `MapGenerator` | FarmyardMapGenerator, MapLoader, GameBootstrap |
| `MainMenuCanvas` | Canvas, MainMenuUI, LobbyUI |
| `EventSystem` | EventSystem |

## 3. Network Manager konfigurieren

Am `NetworkManager` (PlantStrikeNetworkManager):
- **Transport:** FizzySteamworks (gleiches GameObject)
- **Player Prefab:** Siehe unten
- **Max Connections:** 6
- **Default Map:** per GameBootstrap / FarmyardMapGenerator

## 4. Network Player Prefab

```
NetworkPlayer
├── NetworkIdentity
├── NetworkPlayerIdentity
├── NetworkPlayerController
├── NetworkPlayerHealth
├── NetworkWeaponManager
├── CharacterController (Height: 2, Radius: 0.5)
├── FirstPersonController
├── PlayerHealth
├── PlayerInteractor
├── Body
│   └── Camera
│       ├── MouseLook (Player Body = Body)
│       ├── SmokeVisionBlocker
│       └── FlashEffectReceiver
└── WeaponHolder
    ├── BeanSprayer (+ WeaponData)
    ├── TomatoLauncher
    ├── CarrotSniper
    ├── AvocadoShotgun
    ├── WatermelonCannon
    ├── CucumberKnife
    ├── SmokeGrenade
    └── FlashGrenade
```

Speichern als `Assets/Prefabs/NetworkPlayer.prefab`

**Wichtig für Multiplayer:**
- `PlayerInputHandler` **nicht** hinzufügen (wird von NetworkPlayerController ersetzt)
- Jede Waffe braucht ein `FirePoint` Child und `WeaponData` ScriptableObject

## 5. Weapon Data erstellen

Rechtsklick → **Create → Vegan Shooter → Weapon Data**

| Waffe | Damage | FireRate | Mag | Besonderheit |
|-------|--------|----------|-----|--------------|
| Bohnen-Sprüher | 8 | 0.08 | 50 | Spread: 3 |
| Tomate | 40 | 1.0 | 1 | Splash: 3m |
| Karotte | 75 | 1.5 | 5 | Hitscan |
| Avocado | 12 | 0.8 | 8 | 8 Pellets |
| Wassermelone | 90 | 2.0 | 3 | Heavy |
| Gurke | 55 | 0.6 | ∞ | Melee |
| Rauchgranate | 0 | 1.0 | 2 | Effect: 8m, 12s |
| Blendgranate | 0 | 1.0 | 2 | Effect: 10m, 3s |

## 6. Projektil-Prefab

1. **Sphere** → `TomatoProjectile`
2. Rigidbody + SphereCollider + `Projectile` Script
3. Als Prefab speichern, in WeaponData zuweisen

Für Rauchgranate: gleiches Prefab, aber `SmokeGrenade` Script auf der Waffe.

## 7. UI Setup

### Main Menu Canvas
- **Hosten** Button → MainMenuUI
- **Spiele finden** Button → MainMenuUI
- **Beenden** Button

### Lobby Panel
- ScrollView für Lobby-Liste
- Lobby Entry Prefab (Button + 2 Text-Felder)
- Refresh / Einladen / Zurück Buttons

### HUD (im Player oder separates Canvas)
- Health Slider
- Ammo Text
- Weapon Name
- Phase / Timer / Score
- Objective: "Gerettete Herden: 0/2"

## 8. Map testen

1. Play drücken
2. `GameBootstrap` generiert automatisch die Farmyard-Map
3. 2 Tierherden erscheinen mit Tieren
4. Als Aktivist zum Gehege laufen → Tiere befreien

## 9. Multiplayer testen

Siehe [MULTIPLAYER.md](MULTIPLAYER.md) und [STEAM_SETUP.md](STEAM_SETUP.md)

### Schnelltest ohne Steam:
- Build erstellen
- Eine Instanz: Host starten
- Zweite Instanz: localhost verbinden

## Troubleshooting

| Problem | Lösung |
|---------|--------|
| Kamera dreht nicht | MouseLook → Player Body zuweisen |
| Kein Schuss | FirePoint + WeaponData + NetworkWeaponManager |
| Map leer | FarmyardMapGenerator in Szene? GameBootstrap? |
| Steam Fehler | Steam läuft? steam_appid.txt vorhanden? |
| Mirror Fehler | Packages/manifest.json → Mirror installiert? |
