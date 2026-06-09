# IdleOn Demo — Game Design Spec
**Date:** 2026-06-09  
**Project:** Tier 9 Game Studios Take-Home Assignment  
**Deadline:** June 21, 2026 11:59PM EDT  

---

## 1. Concept

A portrait mobile idle RPG where the player controls an angel flying through cosmic universes, fighting waves of enemies with auto-combat mechanics. Faithful to IdleOn's idle game design — the game progresses whether the player is active or fully AFK.

**Elevator pitch:** IdleOn meets cosmic portrait shooter — drag your angel through space, fight waves of monsters, collect drifting loot, survive long enough to reach the next universe.

---

## 2. Core Game Loop

```
Wave starts → enemies drift toward angel
     ↓
Angel auto-attacks nearest enemy
     ↓
Player drags angel to dodge / collect drifting loot
     ↓
Enemy dies → loot drifts in space → fly to collect
     ↓
Use quick consumable slots if HP/MP low
     ↓
Wave cleared → brief pause → next wave (harder)
     ↓
After N waves → portal appears → next universe
```

---

## 3. Player Character — The Angel

- Large-winged humanoid, portrait-orientation sprite
- **Movement:** player drags finger/mouse to move angel anywhere on screen
- **Combat:** automatically attacks nearest enemy — no manual attack input
- **Stats:** HP, MP, ATK, DEF, SPD — all scale with level and equipment

---

## 4. AUTO Mode

The core idle mechanic — a toggle button in the HUD.

| | AUTO OFF | AUTO ON |
|---|---|---|
| Movement | Player drags to position | Angel auto-moves toward enemies |
| Dodge | Player drags to dodge bullets | Angel auto-dodges incoming projectiles |
| Loot | Player flies to collect drifting loot | Angel auto-flies to collect loot |
| Consumables | Player taps quick slots manually | Auto-uses when HP < 30% or MP < 20% |
| Attack | Auto (always) | Auto (always) |

**Design intent:** Active play (AUTO OFF) yields better results — more loot collected, better positioning. AUTO ON is for AFK — set it and come back to a leveled angel.

---

## 5. Enemy System

### Spawn Behavior
- Enemies spawn from **fixed spawn points** at screen edges (top-left, top-right, left, right)
- After spawning, enemies **drift toward the angel** — player does not need to chase them
- Spawn points are visible as subtle cosmic portals/rifts

### Wave System
- Each universe has **N waves** (tuned so full run = under 30 minutes)
- Wave clears when all enemies are dead
- Brief pause between waves (2–3 seconds) — breathing room
- Each wave: more enemies, slightly harder stats
- After final wave: **portal appears** to next universe

### Enemy Types (per universe)
| Universe | Enemy Types | Behavior |
|---|---|---|
| Nebula Fields (1) | Cosmic Wisps, Star Sprites | Slow drift, no projectiles |
| Void Rift (2) | Void Crawlers, Shadow Bats | Faster, shoot slow projectiles |
| Dark Cosmos (3) | Chaos Wraiths, Boss | Fast, multiple projectiles, boss wave |

---

## 6. Loot System

- Enemies drop loot on death — items appear at enemy's death position
- Loot **drifts slowly downward/outward** in space — does not auto-collect
- Player flies angel to loot to pick it up
- **AUTO ON:** angel automatically flies to nearest loot after clearing current target
- Loot types: Equipment (weapon/armor), Consumables (HP potion, MP potion), Gold/XP orbs

---

## 7. Equipment System

- **Slots:** Weapon, Armor (2 slots total for simplicity)
- **Access:** tap-and-hold anywhere on game area → game pauses → equipment panel opens
- **Equipping:** tap item in inventory → tap equipment slot → confirm
- **Stats shown:** current vs new (green/red diff display)
- **Rarities:** Common (grey), Uncommon (green), Rare (blue) — visual only, no gameplay complexity

---

## 8. Consumables & Quick Slots

- **3 quick slots** in HUD — one per consumable type:
  - 🧪 HP Potion — restores 30% max HP
  - 💙 MP Potion — restores 50% max MP  
  - ⚡ Boost Potion — +20% ATK for 10 seconds
- **Tap slot** → use one immediately
- **Count shown** on slot (e.g. x3)
- **Auto-refills** from backpack when slot empties (if more available)
- **Greyed out** when empty
- **AUTO ON:** auto-taps HP slot at < 30% HP, MP slot at < 20% MP

---

## 9. HUD Layout (Portrait)

```
┌─────────────────────┐
│  [Universe Name] 🌌  │  ← top bar: map name, wave counter
│  Wave 3/8           │
├─────────────────────┤
│                     │
│                     │
│    [game area]      │  ← full screen play area
│                     │
│                     │
├─────────────────────┤
│ HP ██████░  LV 5    │  ← stat bars
│ MP ████░░   XP ░░░  │
├─────────────────────┤
│  [🧪x3][💙x2][⚡x1] │  ← quick consumable slots
├─────────────────────┤
│ [AUTO] [ITEMS] [MAP]│  ← action buttons
└─────────────────────┘
```

- **AUTO**: toggle idle mode (green = on, grey = off)
- **ITEMS**: open full inventory/equipment panel
- **MAP**: show universe map, portal status

---

## 10. Maps — Three Universes

| Universe | Theme | Enemies | Waves | Unlock |
|---|---|---|---|---|
| Nebula Fields | Purple cosmic, soft stars | Wisps, Sprites | 5 waves | Start |
| Void Rift | Dark blue, cracked space | Crawlers, Bats | 7 waves | Clear Universe 1 |
| Dark Cosmos | Black, chaos energy | Wraiths, Boss | 8 waves + boss | Clear Universe 2 |

**Portal:** appears center-screen after final wave cleared. Tap to travel.

---

## 11. Progression

- **XP** drops from enemies as orbs (auto-collected like loot)
- **Level up:** every level increases base HP, MP, ATK, DEF
- **Level cap:** 20 (tuned for 30-minute session)
- **Equipment:** primary progression driver — rare drops from later universes are significantly stronger

---

## 12. Architecture

### Scenes
```
MainMenu.unity       ← start screen, new game / continue
Universe1.unity      ← Nebula Fields
Universe2.unity      ← Void Rift  
Universe3.unity      ← Dark Cosmos
```

### ScriptableObjects (data definitions)
```
Assets/ScriptableObjects/
├── Items/
│   ├── ItemDefinition.cs       (name, icon, type, stats, rarity)
│   └── ConsumableDefinition.cs (name, icon, effectType, value, duration)
├── Monsters/
│   └── MonsterDefinition.cs    (name, sprite, hp, atk, speed, lootTable, xpReward)
└── Waves/
    └── WaveDefinition.cs       (monsters[], count, spawnInterval, spawnPoints[])
```

### Managers (Singletons)
```
Assets/Scripts/Core/
├── GameManager.cs          ← global state, scene transitions, save/load
├── InventoryManager.cs     ← items, stacks, quick slot management
├── WaveManager.cs          ← wave spawning, clear detection, portal trigger
└── AudioManager.cs         ← (stub only — no audio per assignment rules)

Assets/Scripts/Player/
├── AngelController.cs      ← drag movement, AUTO movement logic
├── PlayerStats.cs          ← HP, MP, ATK, DEF, SPD, XP, level
├── CombatController.cs     ← auto-attack targeting, attack rate, projectile
└── AutoController.cs       ← AUTO mode: dodge, loot collection, consumable use

Assets/Scripts/Combat/
├── MonsterController.cs    ← drift toward player, attack, death, loot drop
├── ProjectileController.cs ← enemy projectiles, player projectiles
└── LootController.cs       ← drift physics, collection trigger

Assets/Scripts/UI/
├── HUDController.cs        ← HP/MP/XP bars, wave counter, quick slots
├── InventoryUI.cs          ← full inventory panel, equipment slots
├── QuickSlotUI.cs          ← 3 quick consumable buttons, count display
└── MapUI.cs                ← universe map, portal status
```

---

## 13. Save System

Simple `PlayerPrefs` save (no server, client-only per assignment):
- Player level, XP, HP, MP
- Inventory contents
- Current universe + wave number
- Equipment loadout
- AUTO mode preference

---

## 14. Implementation Priority

| Priority | Feature | Why |
|---|---|---|
| 1 | Angel movement (drag) | Nothing works without this |
| 2 | Enemy spawn + drift | Core combat loop |
| 3 | Auto-attack | Idle mechanic |
| 4 | Wave system | Game structure |
| 5 | Loot drop + collection | Progression feel |
| 6 | HP/MP bars + XP | Feedback loop |
| 7 | Equipment system | Progression depth |
| 8 | Quick consumable slots | QoL |
| 9 | AUTO mode | Idle identity |
| 10 | 3 universes + portals | Feature breadth |
| 11 | Boss wave | Polish |
| 12 | Main menu + save | Completeness |

---

## 15. Free Asset Sources

Per assignment rules — only from:
- https://itch.io/game-assets/free/tag-2d
- https://assetstore.unity.com/?category=2d&free=true
- https://www.gamedevmarket.net/category/2d?pricing=free

**What to search for:**
- "angel sprite sheet 2D"
- "space background purple cosmic"
- "fantasy monster sprites 2D"
- "RPG UI kit mobile portrait"
- "pixel potion icons"

---

## 16. Submission Checklist

- [ ] GitHub repo (public or Tier9GameStudios as collaborator)
- [ ] Clean git history — one commit per feature
- [ ] WebGL or Windows/Mac runnable build
- [ ] Short video demo (3–5 min) on YouTube/Drive
- [ ] 30-minute playthrough achievable
- [ ] Submit via form link in Tier 9 recruiter email
- [ ] Deadline: June 21, 2026 11:59PM EDT
