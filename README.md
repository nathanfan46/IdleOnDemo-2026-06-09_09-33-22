# IdleOn Demo

A wave survival idle RPG demo built for the Tier 9 Game Studios take-home assignment.
The GamerToon character fights through three cosmic universes with auto-combat, equipment
loot, asteroid gathering, and full AFK progression.

**Play it:** https://idleondemo.web.app/

---

## Concept

Early-game IdleOn reimagined as action survival — waves of enemies push toward you, loot
drops on kill, and the game keeps progressing whether you're actively playing or not.
The AUTO and AFK systems are the core — the same idle-first design philosophy from IdleOn
applied to a genre where it hasn't been explored.

---

## Features

- Wave survival combat with auto-attack and projectile dodge
- Equipment loot (weapon / armor) that buffs ATK and DEF stats
- AUTO mode — character navigates, fights, heals, and collects loot independently
- AFK progression — earn XP and potions while the game is closed
- Asteroid gathering — hover near a node for 3 seconds to mine resources
- Two resource types (Silver / Red) across three universes
- Persistent save via PlayerPrefs with continue from last checkpoint
- Three universes with increasing enemy difficulty

---

## Tech Stack

- Unity 6 LTS (6000.4.10f1)
- C# / uGUI / TextMeshPro
- WebGL build deployed on Firebase Hosting

---

## Project Structure

```
Assets/
├── Scripts/
│   ├── Core/           # Singleton managers and game systems
│   ├── Combat/         # Enemy, projectile, and loot behaviour
│   ├── Gathering/      # Asteroid resource nodes
│   ├── Player/         # Player movement, combat, stats, and AUTO logic
│   └── UI/             # All HUD, panels, and menu controllers
├── ScriptableObjects/  # Data definitions (monsters, waves, items, consumables)
│   ├── ItemDefinition.cs
│   ├── MonsterDefinition.cs
│   ├── WaveDefinition.cs
│   └── ConsumableDefinition.cs
├── Scenes/
│   ├── MainMenu.unity
│   ├── Universe1.unity  # Nebula Fields — silver asteroids
│   ├── Universe2.unity  # Void Rift — red asteroids
│   └── Universe3.unity  # Dark Cosmos — both asteroid types, boss wave
├── Prefabs/             # Monster, loot, projectile, portal, asteroid node prefabs
└── Art/                 # Sprites, backgrounds, UI sheets
```

### Scripts/Core
| File | Purpose |
|---|---|
| `GameManager.cs` | Scene transitions, pause/resume, AFK reward processing |
| `WaveManager.cs` | Wave spawning, monster tracking, portal trigger |
| `InventoryManager.cs` | Singleton wrapper for all inventory operations |
| `InventoryData.cs` | Pure C# inventory state — consumables, equipment, resources |
| `SaveManager.cs` | PlayerPrefs save/load including AFK exit timestamp |
| `AFKManager.cs` | Calculates kills/XP/potions earned while offline |
| `PlayAreaController.cs` | World bounds used by spawn and movement systems |
| `BackgroundFitter.cs` | Scales background sprite to fill camera bounds |

### Scripts/Combat
| File | Purpose |
|---|---|
| `MonsterController.cs` | Enemy drift AI, attack, death, and loot drop |
| `ProjectileController.cs` | Player and enemy projectile movement and collision |
| `LootController.cs` | Drifting loot physics, resource shard pickup delay |
| `CombatFormulas.cs` | Damage calculations shared across combat |

### Scripts/Player
| File | Purpose |
|---|---|
| `GamerController.cs` | Drag-to-move input and play area clamping |
| `CombatController.cs` | Auto-attack targeting and fire rate |
| `AutoController.cs` | AUTO mode — dodge, loot priority, healing, asteroid navigation |
| `PlayerStats.cs` | MonoBehaviour wrapping HP/MP/XP/level with events |
| `PlayerStatsData.cs` | Pure C# stat logic — XP curves, level-up scaling |
| `PersistentPlayer.cs` | DontDestroyOnLoad singleton for the player GameObject |

### Scripts/Gathering
| File | Purpose |
|---|---|
| `AsteroidNode.cs` | 3-second gather timer, cooldown, resource drop spawning |
| `UniverseAsteroidBootstrap.cs` | Places correct asteroid types per universe at startup |

### Scripts/UI
| File | Purpose |
|---|---|
| `HUDController.cs` | HP/MP/XP bars, wave counter, level display |
| `QuickSlotUI.cs` | Consumable quick slots with auto-use support |
| `AutoButtonUI.cs` | AUTO toggle button visual state |
| `InventoryUI.cs` | Tap-and-hold panel showing equipment and resource counts |
| `AFKPopupUI.cs` | AFK return popup showing offline rewards |
| `MainMenuController.cs` | New game / continue flow |
| `GameResultUI.cs` | Win/lose result screen |
| `UIThemeApplier.cs` | Runtime layout and theming for all HUD elements |
| `EventSystemBootstrap.cs` | Ensures a single EventSystem exists across scene loads |

---

## How to Run in Editor

1. Open the project in **Unity 6 LTS (6000.4.10f1)**
2. Open `Assets/Scenes/MainMenu.unity`
3. Press **Play** — use New Game to start from Universe 1

Make sure all four scenes are added to Build Settings in order:
```
0 - MainMenu
1 - Universe1
2 - Universe2
3 - Universe3
```

---

## How to Build (WebGL)

1. File → Build Settings → select **WebGL** → Switch Platform
2. Add all four scenes if not already listed
3. Click **Build** → choose an output folder (e.g. `Builds/WebGL/`)
4. Deploy the output folder to Firebase:

```bash
firebase deploy --only hosting
```

Requires Firebase CLI and an initialized `firebase.json` in the project root.

---

## How to Test AFK Mechanic

1. Start a game, play through at least one wave
2. Exit play mode (or close the built game) — exit timestamp is saved automatically
3. Manually advance the system clock a few minutes, or wait
4. Reopen and continue — the AFK popup appears showing offline rewards

To test quickly in the editor, add a temporary call in `GameManager`:
```csharp
SaveManager.SaveExitTime(); // then adjust clock and reload
```

---

## Data Configuration

All game balance lives in ScriptableObjects under `Assets/ScriptableObjects/`:

- **MonsterDefinition** — HP, ATK, DEF, speed, loot table per enemy type
- **WaveDefinition** — enemy composition, stat multiplier, spawn interval per wave
- **ItemDefinition** — equipment name, icon, type, ATK/DEF bonus
- **ConsumableDefinition** — effect type (HP/MP/ATK boost), value, duration

Adjust these assets in the Inspector to tune difficulty without touching code.
