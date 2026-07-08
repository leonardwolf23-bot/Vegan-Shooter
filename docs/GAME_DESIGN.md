# Game Design Document — Plant Strike: Vegan Ops

## Elevator Pitch

Counter-Strike, aber alle Waffen sind Gemüse und Obst. Zwei Teams — Greens vs. Processed — kämpfen in rundenbasierten 5v5-Matches um den heiligen Salat-Busch.

## Zielgruppe

- CS/FPS-Spieler, die Humor mögen
- Veganer und Vegan-Curious (selbstironisch, nicht preachy)
- Casual-Gamer ab 12 Jahren

## Kern-Gameplay-Loop

```
Warmup → Buy Phase → Combat → Round End → (repeat) → Match End
```

1. **Warmup** (30s): Freies Schießen, keine Punkte
2. **Buy Phase** (20s): Waffen und „Upgrades" kaufen
3. **Combat** (115s): Objective-basiertes PvP
4. **Round End** (5s): Scoreboard, MVP-Anzeige

## Spielmodi

### Save the Garden (Hauptmodus)
- Greens müssen den **Salat-Busch** 45 Sekunden lang beschützen
- Processed muss den Bush „ernten" (planten = bomben)
- Nach der Ernte: Processed muss zur **Fabrik** fliehen

### Smoothie Royale (Zukunft)
- Battle Royale mit schrumpfender „Bio-Zone"
- Loot: Waffen spawnen in Kisten (Kiste = Umverpackter Karton)

## Waffen-Design-Philosophie

Jede Waffe soll sich **einzigartig anfühlen**, nicht nur andere Stats haben:

| Waffe | Gefühl | Audio-Idee |
|-------|--------|------------|
| Tomaten-Werfer | Satisfying SPLAT | Nasse Tomate auf Wand |
| Wassermelonen-Kanone | Schwer, mächtig | Tiefes THUD + Splitter |
| Karotten-Sniper | Präzise, trocken | Knackendes CRUNCH |
| Avocado-Shotgun | Breit, messy | Matschige Schüsse |
| Bohnen-Sprüher | Rattern, chaotisch | Bohnenregen |
| Gurken-Messer | Schnell, persönlich | Schweif-Swoosh |

## Map-Ideen

1. **Bio-Markt** — Enge Gänge, Obststände als Deckung
2. **Gewächshaus** — Glaswände, vertikales Gameplay
3. **Fabrikhof** — Offene Flächen, Conveyor Belts
4. **Dachgarten** — Rooftop, Absturzgefahr

## Wirtschaft (Buy System)

Spieler starten mit 800 **Grün-Geld** pro Runde.

| Waffe | Preis |
|-------|-------|
| Gurken-Messer | Gratis |
| Bohnen-Sprüher | 1200 |
| Tomaten-Werfer | 300 |
| Avocado-Shotgun | 1800 |
| Karotten-Sniper | 4750 |
| Wassermelonen-Kanone | 5000 |

Kill-Reward: +300 Grün-Geld
Round-Win: +3250 Grün-Geld

## Kill-Feed Sprüche

- „{Player} wurde zu Smoothie verarbeitet"
- „{Player} hat eine Tomate ins Gesicht bekommen"
- „{Player} wurde von einer Wassermelone zerquetscht"
- „{Player} wurde karottiert"
- „{Player} wurde avocadomäßig zerlegt"

## Technische Roadmap

### Phase 1 — Prototyp (aktuell)
- [x] FPS Movement
- [x] Waffen-System
- [x] 6 vegane Waffen
- [x] Runden-System
- [ ] Eine spielbare Test-Map

### Phase 2 — Alpha
- [ ] Multiplayer (Netcode for GameObjects)
- [ ] Buy-Menü UI
- [ ] 2 Maps
- [ ] Basis-Sounds

### Phase 3 — Beta
- [ ] 4 Maps
- [ ] Ranked Matchmaking
- [ ] Cosmetics (Hüte aus Gemüse)
- [ ] Steam-Release

## Monetarisierung (optional)

- Kosmetik only: Waffen-Skins (Goldene Tomate, Regenbogen-Melone)
- Battle Pass mit saisonalen Gemüse-Themen
- **Kein Pay-to-Win**
