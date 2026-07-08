# Game Design Document — Plant Strike: Animal Rescue

## Elevator Pitch

3v3 Multiplayer-FPS über Steam. **Aktivisten** kämpfen gegen **Tierhändler**, um eingesperrte Tierherden zu befreien — mit Gemüse-Waffen, Rauchgranaten und viel Humor.

## Teams

### Aktivisten (3 Spieler)
- Spawnen auf der linken Seite der Map
- Müssen an den Gehegen interagieren (3 Sekunden), um das Tor zu öffnen
- Tiere laufen automatisch zur Rettungszone
- **Rundensieg:** Beide Herden vollständig gerettet

### Tierhändler (3 Spieler)
- Spawnen auf der rechten Seite
- Verteidigen die Gehege und eliminieren Aktivisten
- **Rundensieg:** Zeit läuft ab, bevor beide Herden gerettet sind

## Map-Design: Farmyard

```
┌─────────────────────────────────────────────────────┐
│  [Aktivisten-Spawn]          [Händler-Spawn]      │
│                                                     │
│  [Kuhherde]───→[Rettungszone A]     [Scheune]      │
│                                                     │
│           [LKW / Deckung]                           │
│                                                     │
│  [Schweineherde]─→[Rettungszone B]  [Heuballen]    │
└─────────────────────────────────────────────────────┘
```

- **2 Tierherden** pro Map (je 5 Tiere)
- **2 Rettungszonen** (grüne Markierungen)
- Interaktionspunkte an den Gehegetoren

## Waffen & Taktik

### Primärwaffen
| Waffe | Rolle | Preis (geplant) |
|-------|-------|-----------------|
| Bohnen-Sprüher | Entry / Rush | 1200 |
| Karotten-Sniper | Long Range | 4750 |
| Avocado-Shotgun | Close Quarters | 1800 |
| Wassermelonen-Kanone | AWP | 5000 |

### Taktische Ausrüstung
| Item | Effekt |
|------|--------|
| Brokkoli-Rauchgranate | Rauchwolke, blockiert Sicht 12s |
| Paprika-Blendgranate | Blendet Gegner 3s |
| Tomaten-Werfer | Flächenschaden |

### Nahkampf
| Waffe | Effekt |
|-------|--------|
| Gurken-Messer | Hoher Schaden, kurze Reichweite |

## Match-Struktur

- **Format:** 3v3, Best of 13 (7 Runden gewinnen)
- **Rundenzeit:** 3 Minuten
- **Buy Phase:** 15 Sekunden
- **Warmup:** 20 Sekunden

## Steam-Integration

- **Lobbies:** Freunde einladen über Steam Overlay
- **P2P:** Mirror + FizzySteamworks (kein dedizierter Server nötig)
- **Test-App-ID:** 480 (Spacewar) für Entwicklung

## Kill-Feed Sprüche

- „{Player} wurde zu Smoothie verarbeitet"
- „{Player} hat eine Tomate ins Gesicht bekommen"
- „{Player} wurde von einer Wassermelone zerquetscht"
- „{Player} wurde in Rauch eingewickelt"

## Roadmap

### Phase 1 — Prototyp ✅
- [x] FPS Movement
- [x] 8 Waffen inkl. Rauch/Blend
- [x] Tierherden-Befreiung
- [x] Prozedurale Farmyard-Map
- [x] Mirror Networking
- [x] Steam Lobbies

### Phase 2 — Alpha
- [ ] Eigene 3D-Maps
- [ ] Buy-Menü
- [ ] Sound Design
- [ ] Steam Achievements

### Phase 3 — Beta / Release
- [ ] 4+ Maps
- [ ] Ranked Matchmaking
- [ ] Cosmetics (Gemüse-Hüte)
- [ ] Steam Store Page

## Monetarisierung

- Kosmetik only — keine Pay-to-Win Waffen
- Battle Pass mit saisonalen Tier-Rettungs-Themen
