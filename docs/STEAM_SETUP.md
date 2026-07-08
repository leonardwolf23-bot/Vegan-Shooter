# Steam Setup

## Voraussetzungen

1. **Steam Client** installiert und eingeloggt
2. **Steamworks.NET** wird über `Packages/manifest.json` installiert
3. **Steam App ID** für Entwicklung: `480` (Valve Test App „Spacewar")

## Entwicklung mit Test-App-ID

Die Datei `steam_appid.txt` im Projektroot enthält `480`.

**Wichtig:** Beim Testen aus dem Unity Editor:
1. `steam_appid.txt` muss neben der Unity.exe oder im Build-Ordner liegen
2. Für Editor-Tests: Kopiere `steam_appid.txt` in den Projektroot (bereits vorhanden)
3. Starte Unity **über Steam** oder stelle sicher, dass Steam im Hintergrund läuft

## Scripting Define Symbol

In `Assets/csc.rsp` ist `-define:STEAMWORKS` gesetzt.

Falls Steamworks nicht kompiliert:
1. **Edit → Project Settings → Player → Scripting Define Symbols**
2. Füge `STEAMWORKS` hinzu
3. Warte auf Recompile

## Eigenen Steam-Eintrag erstellen (für Release)

1. [Steamworks Partner](https://partner.steamgames.com/) Account erstellen ($100 einmalig)
2. Neue App anlegen → App ID erhalten
3. `steam_appid.txt` mit deiner App ID ersetzen
4. `SteamBootstrap` → App ID im Inspector setzen
5. Build für Steam hochladen via SteamPipe

## FizzySteamworks konfigurieren

Nach Mirror-Installation:

1. Am `PlantStrikeNetworkManager` GameObject:
   - **Add Component → FizzySteamworks**
2. `PlantStrikeNetworkManager` → **Transport** = FizzySteamworks
3. FizzySteamworks Einstellungen:
   - **Allow Steam Relay:** An (für NAT-Traversal)

## Lobby-Flow

```
Spieler A: "Hosten" → Steam Lobby erstellt → Mirror Host gestartet
Spieler B: "Spiele finden" → Lobby-Liste → Beitritt → Mirror Client verbindet via Steam P2P
Spieler C: Steam Overlay Einladung → Direktjoin
```

## Steam Overlay

- **Shift+Tab** öffnet Steam Overlay
- „Freunde einladen" Button in der Lobby UI ruft `SteamFriends.ActivateGameOverlayInviteDialog` auf

## Builds für Steam

### Windows
```
Build → Windows x64
steam_appid.txt neben die .exe kopieren
```

### Linux
```
Build → Linux x64
steam_appid.txt neben die Binary kopieren
```

## Checkliste vor Release

- [ ] Eigene Steam App ID (nicht 480)
- [ ] Steamworks SDK Redistributables eingebunden
- [ ] `steam_appid.txt` **nicht** im Release-Build (nur für Dev)
- [ ] Steam Achievements konfiguriert
- [ ] Store Page mit Screenshots
- [ ] Depots in Steamworks konfiguriert

## Troubleshooting

| Problem | Lösung |
|---------|--------|
| `SteamAPI_Init() failed` | Steam Client läuft? Eingeloggt? |
| Lobby wird nicht erstellt | STEAMWORKS Define gesetzt? |
| Verbindung timeout | Firewall? Steam Relay aktivieren |
| `DllNotFoundException steam_api` | Steamworks.NET Redistributable fehlt im Build |

## Nützliche Links

- [Steamworks.NET Dokumentation](https://steamworks.github.io/)
- [Mirror + FizzySteamworks Guide](https://mirror-networking.gitbook.io/docs/transports/fizzy-steamworks)
- [Steam Partner Dokumentation](https://partner.steamgames.com/doc/home)
