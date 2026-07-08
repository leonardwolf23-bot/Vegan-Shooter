# Plant Strike: Animal Rescue

**3v3 Multiplayer-FPS über Steam** — Aktivisten gegen Tierhändler. Befreie die Tiere!

## Spielkonzept

| Team | Rolle | Ziel |
|------|-------|------|
| **Aktivisten** (3 Spieler) | Befreier | Öffne die Gehege und bringe **2 Tierherden** in die Rettungszonen |
| **Tierhändler** (3 Spieler) | Verteidiger | Verhindere die Befreiung bis die Zeit abläuft |

### Ablauf pro Runde
1. **Aufwärmen** — 20 Sekunden
2. **Ausrüstung** — 15 Sekunden Waffen wählen
3. **Kampf** — 3 Minuten: Aktivisten müssen beide Herden retten
4. **Rundenende** — Punktestand, nächste Runde

**Sieg:** 7 Runden gewinnen (Best of 13)

## Waffen

| Waffe | Typ | Beschreibung |
|-------|-----|--------------|
| Tomaten-Werfer | Explosiv | Flächenschaden |
| Wassermelonen-Kanone | Heavy | Ein Schuss, viel Schaden |
| Karotten-Sniper | Hitscan | Präzision |
| Avocado-Shotgun | Hitscan | Nahkampf |
| Bohnen-Sprüher | SMG | Schnellfeuer |
| Gurken-Messer | Melee | Nahkampf |
| **Brokkoli-Rauchgranate** | Tactical | Sichtblocker |
| **Paprika-Blendgranate** | Tactical | Blendet Gegner |

## Map: Farmyard

Die erste Map wird **prozedural zur Laufzeit generiert**:
- 2 Tiergehege (Kühe + Schweine)
- 2 Rettungszonen (Freilauf-Wiese)
- 3 Spawn-Punkte pro Team
- Deckung (Heuballen, LKW, Scheune)

## Schnellstart

### 1. Unity-Projekt öffnen
- Unity **2022.3 LTS** oder **6000.x**
- Dieses Repo klonen und als Projekt öffnen
- Packages werden automatisch geladen (Mirror, Steamworks.NET)

### 2. Szene einrichten
Siehe [docs/UNITY_SETUP.md](docs/UNITY_SETUP.md) und [docs/MULTIPLAYER.md](docs/MULTIPLAYER.md)

### 3. Steam testen
Siehe [docs/STEAM_SETUP.md](docs/STEAM_SETUP.md)

## Steuerung

| Taste | Aktion |
|-------|--------|
| WASD | Bewegung |
| Maus | Umschauen |
| Linksklick | Schießen |
| R | Nachladen |
| Q / E | Waffe wechseln |
| Shift | Sprinten |
| Ctrl | Ducken |
| Leertaste | Springen |
| E (am Gehege) | Tor öffnen / Tiere befreien |

## Technologie-Stack

- **Unity** 6000.x / 2022.3 LTS
- **Mirror Networking** — Multiplayer Framework
- **Steamworks.NET** — Steam Lobbies & P2P
- **FizzySteamworks** — Steam Transport (in Mirror enthalten)

## Projektstruktur

```
Assets/
├── Scripts/
│   ├── Core/           # Interfaces, Team-Utilities
│   ├── Player/         # FPS Controller, Health, Input
│   ├── Weapons/        # 8 Waffen inkl. Rauch/Blend
│   ├── Projectiles/    # Physik-Projektile
│   ├── Effects/        # Rauchwolken, Sichtblocker
│   ├── Game/           # Map, Herden, Rescue-Modus, Teams
│   ├── Networking/     # Mirror NetworkManager & Sync
│   ├── Steam/          # Steam API & Lobbies
│   └── UI/             # HUD, Main Menu, Lobby
├── Scenes/
├── Prefabs/
└── ScriptableObjects/
docs/
├── GAME_DESIGN.md
├── UNITY_SETUP.md
├── MULTIPLAYER.md
└── STEAM_SETUP.md
```

## Nächste Schritte

- [ ] 3D-Modelle für Tiere und Waffen
- [ ] Eigene Maps in Unity bauen (statt prozedural)
- [ ] Buy-Menü UI
- [ ] Dedicated Server Support
- [ ] Steam Achievements
- [ ] Ranked Matchmaking

## Lizenz

MIT
