# Plant Strike: Vegan Ops

Ein CS-ähnlicher First-Person-Shooter mit veganem Humor und absurd-lustigen Waffen.

## Konzept

Zwei Teams kämpfen in rundenbasiertem 5v5-Match:

| Team | Name | Beschreibung |
|------|------|--------------|
| **Greens** | Das Vegan-Team | Verteidigt den Bio-Garten |
| **Processed** | Das Gegner-Team | Will alles industrialisieren |

**Spielmodus:** „Save the Garden" — das Greens-Team muss den heiligen Salat-Busch beschützen, während Processed ihn „verarbeiten" will (CS-Bomben-Äquivalent).

## Waffen-Arsenal

| Waffe | CS-Äquivalent | Beschreibung |
|-------|---------------|--------------|
| **Tomaten-Werfer** | Granate | Flächenschaden beim Aufprall |
| **Wassermelonen-Kanone** | AWP | Ein Schuss, maximaler Schaden |
| **Karotten-Sniper** | Scout/AWP | Präzisions-Hitscan |
| **Avocado-Shotgun** | Nova | 8 Pellets, Nahkampf |
| **Bohnen-Sprüher** | P90 | Schnelle Feuerrate |
| **Gurken-Messer** | Messer | Nahkampf, hoher Schaden |

## Setup in Unity

### Voraussetzungen
- Unity 2022.3 LTS oder neuer (empfohlen: 6000.x)
- Input System Package (optional, Scripts unterstützen beides)

### Installation

1. Neues 3D-Projekt in Unity erstellen
2. Den `Assets/`-Ordner aus diesem Repo in dein Unity-Projekt kopieren
3. Szene `Assets/Scenes/MainMenu.unity` erstellen (oder eigene Szene)

### Player Setup

```
Player (GameObject)
├── CharacterController
├── FirstPersonController
├── PlayerHealth
├── PlayerInputHandler
├── WeaponManager
├── Body (leerer Transform, Y-Rotation)
│   └── Camera
│       └── MouseLook
└── WeaponHolder
    ├── TomatoLauncher (deaktiviert)
    ├── WatermelonCannon (deaktiviert)
    ├── CarrotSniper (deaktiviert)
    ├── AvocadoShotgun (deaktiviert)
    ├── BeanSprayer (deaktiviert)
    └── CucumberKnife (deaktiviert)
```

### Weapon Data erstellen

Rechtsklick im Project-Fenster → **Create → Vegan Shooter → Weapon Data**

Beispiel-Werte:

| Waffe | Damage | FireRate | Mag | Spread | Splash |
|-------|--------|----------|-----|--------|--------|
| Tomate | 40 | 1.0 | 1 | 0 | 3m / 60 dmg |
| Wassermelone | 90 | 2.0 | 3 | 1 | 0 |
| Karotte | 75 | 1.5 | 5 | 0 | 0 |
| Avocado | 12 | 0.8 | 8 | 8 | 0 (8 pellets) |
| Bohnen | 8 | 0.08 | 50 | 3 | 0 |
| Gurke | 55 | 0.6 | ∞ | 0 | 0 |

### Steuerung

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

## Projektstruktur

```
Assets/
├── Scripts/
│   ├── Core/          # Interfaces (IDamageable)
│   ├── Player/        # FPS Controller, Input, Health
│   ├── Weapons/       # Waffen-System + 6 vegane Waffen
│   ├── Projectiles/   # Physik-Projektile
│   ├── Game/          # Runden, Teams, Scoring
│   └── UI/            # HUD
├── Scenes/
├── Prefabs/
├── ScriptableObjects/ # WeaponData Assets
└── Audio/
```

## Nächste Schritte

- [ ] 3D-Modelle für Waffen und Projektile (Tomaten, Melonen etc.)
- [ ] Karten-Design (Bio-Markt, Gewächshaus, Fabrikhof)
- [ ] Multiplayer mit Netcode for GameObjects oder Photon
- [ ] Buy-Menü („Gemüse-Laden")
- [ ] Sound-Design (platschende Tomaten, meloniges BOOM)
- [ ] Kill-Feed mit veganen Sprüchen („wurde zu Smoothie verarbeitet")

## Lizenz

MIT — Mach daraus was du willst!
