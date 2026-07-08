# Unity Setup — Schritt für Schritt

## 1. Projekt erstellen

1. Unity Hub öffnen
2. **New Project** → Template: **3D (URP)** empfohlen für bessere Grafik
3. Projektname: `PlantStrike`
4. Dieses Repo klonen und den `Assets/`-Ordner in dein Unity-Projekt kopieren (bestehenden Assets-Ordner ersetzen oder mergen)

## 2. Input System (optional)

Die Scripts funktionieren mit dem alten und neuen Input System.

Für das neue Input System:
1. **Window → Package Manager → Input System** installieren
2. Bei der Abfrage: **Yes** (beide aktivieren)
3. In **Edit → Project Settings → Player → Active Input Handling**: `Both`

## 3. Player-Prefab bauen

### Schritt-für-Schritt in der Hierarchy:

1. **Create Empty** → Name: `Player`
2. Add Component: `Character Controller`
   - Height: 2, Radius: 0.5, Center Y: 1
3. Add Component: `First Person Controller`
4. Add Component: `Player Health`
5. Add Component: `Player Input Handler`
6. Add Component: `Weapon Manager`

7. Child erstellen: `Body` (leerer Transform bei 0,0,0)
8. Child von Body: `Camera`
   - Add Component: `Mouse Look` → Player Body = `Body` Transform zuweisen
9. Child von Player: `WeaponHolder` (Position vor der Kamera, z.B. 0, 1.5, 0.5)

### Waffen hinzufügen:

Für jede Waffe:
1. Child unter `WeaponHolder` erstellen (z.B. `TomatoLauncher`)
2. Passendes Script hinzufügen (`TomatoLauncher`, etc.)
3. Child `FirePoint` erstellen (Zeigt nach vorne)
4. **Weapon Data** ScriptableObject erstellen und zuweisen
5. Alle Waffen außer der ersten **deaktivieren**
6. Alle Waffen in der `Weapon Manager` → Weapons-Liste eintragen

## 4. Projektil-Prefab

1. **3D Object → Sphere** → Name: `TomatoProjectile`
2. Skalierung: 0.2, 0.2, 0.2
3. Material: Rot
4. Add Component: `Rigidbody` (Use Gravity: an)
5. Add Component: `Sphere Collider`
6. Add Component: `Projectile`
7. Als Prefab speichern unter `Assets/Prefabs/`
8. Im WeaponData → Projectile Prefab zuweisen

## 5. Test-Gegner

1. **3D Object → Capsule** → Name: `DummyTarget`
2. Add Component: `Player Health`
3. Tag: `Enemy` (optional)

## 6. Game Manager

1. **Create Empty** → `GameManager`
2. Add Component: `Game Manager`
3. Add Component: `Team Manager`
4. Spawn-Points als leere Transforms erstellen und zuweisen

## 7. HUD (UI)

1. **UI → Canvas**
2. Slider für Health Bar
3. Text-Elemente für Ammo, Weapon Name, Phase, Score, Timer
4. Empty GameObject mit `HUD Controller` — Referenzen zuweisen

## 8. Testen

Play drücken — du solltest dich bewegen, umschauen und schießen können!

### Troubleshooting

| Problem | Lösung |
|---------|--------|
| Kamera dreht nicht | MouseLook → Player Body zuweisen |
| Kein Schuss | FirePoint und WeaponData prüfen |
| Projektil fliegt nicht | Rigidbody am Projektil-Prefab |
| Kein Schaden | Ziel braucht `PlayerHealth` oder `IDamageable` |
