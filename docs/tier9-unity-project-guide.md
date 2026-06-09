# Tier 9 Take-Home — Unity Project Setup Guide

## What the Assignment Actually Requires

The mail says: **"Build a demo version of early-game IdleOn"** and **"Use your judgment."**

The 3 areas (combat, woodcutting, mining) are NOT listed. They are the natural content
of early-game IdleOn. Your options:

| Approach | Risk | Reward |
|---|---|---|
| 3 areas (combat + 2 gathering) | More to build, risk of unpolished | Higher feature breadth score |
| 2 areas (combat + woodcutting) | Less breadth | More time for polish and architecture |

**Recommendation:** Start with combat + woodcutting. Add mining only if you have time.
The criteria are equally weighted — a polished 2-area game beats a rough 3-area game.

---

## Step 1 — Install Unity

- [ ] Download **Unity Hub** from unity.com/download
- [ ] Inside Unity Hub → Installs → Install Editor
- [ ] Choose **Unity 6 LTS** (or latest LTS — check unity.com/releases/lts)
- [ ] During install, add these modules:
  - **WebGL Build Support** (for web build submission)
  - **Windows Build Support** (optional backup)
  - **Mac Build Support** (if on Mac)
- [ ] Verify: Unity Hub shows the editor as installed with a green checkmark

---

## Step 2 — Create the Project

- [ ] Unity Hub → New Project
- [ ] Template: **2D (Core)** — not URP, not 3D
- [ ] Name: `IdleOnDemo`
- [ ] Location: choose your Projects folder
- [ ] Click **Create Project** — Unity takes 1–2 min to initialize
- [ ] When the editor opens, verify: Scene view shows a 2D camera, no 3D grid

---

## Step 3 — Set Up GitHub

```bash
# Inside the project folder (where Assets/ and ProjectSettings/ live)
git init
```

- [ ] Go to github.com → New repository → name: `idleon-demo` → Public
- [ ] Add Unity's `.gitignore` before first commit:

```bash
# Download Unity gitignore
curl -o .gitignore https://raw.githubusercontent.com/github/gitignore/main/Unity.gitignore
```

- [ ] First commit:
```bash
git add .gitignore Assets/ ProjectSettings/ Packages/
git commit -m "feat: initialize Unity 2D project"
git remote add origin https://github.com/YOUR_USERNAME/idleon-demo.git
git push -u origin main
```

- [ ] Add Tier9GameStudios as collaborator: GitHub repo → Settings → Collaborators → Add

**What NOT to commit:** `Library/`, `Temp/`, `Logs/`, `Build/` — the .gitignore handles this.

**Commit strategy:** one commit per feature (combat system, inventory, woodcutting area).
Tier 9 will look at your git history — meaningful commits matter.

---

## Step 4 — Project Folder Structure

Create these folders inside `Assets/`:

```
Assets/
├── Scripts/
│   ├── Core/          # GameManager, SaveManager, AFKManager
│   ├── Combat/        # CombatController, Monster, LootTable
│   ├── Gathering/     # WoodcuttingController, MiningController
│   ├── Inventory/     # InventoryManager, ItemDefinition
│   ├── Player/        # PlayerStats, PlayerController
│   └── UI/            # InventoryUI, StatsUI, QuestUI
├── ScriptableObjects/
│   ├── Items/         # sword.asset, log.asset, ore.asset
│   ├── Monsters/      # slime.asset, goblin.asset
│   └── Nodes/         # oak_tree.asset, copper_rock.asset
├── Prefabs/
│   ├── Monsters/
│   ├── UI/
│   └── Player/
├── Scenes/
│   ├── Town.unity
│   ├── CombatMap.unity
│   └── WoodcuttingArea.unity
├── Art/               # all free asset imports go here
└── Fonts/
```

- [ ] Create all folders in Unity editor (right-click in Project window → Create → Folder)
- [ ] Never put scripts directly in Assets/ root — Unity gets confused

---

## Step 5 — Project Settings

- [ ] Edit → Project Settings → Player:
  - Company Name: your name
  - Product Name: `IdleOn Demo`
  - Default Screen Width: 1280, Height: 720
  - Run In Background: ✅ (important for idle games)

- [ ] Edit → Project Settings → Physics 2D:
  - Gravity Y: 0 (top-down/side view idle game doesn't need gravity)

- [ ] File → Build Settings → WebGL → Switch Platform (do this early, switching later is slow)

---

## Step 6 — Import Free Assets

Sources allowed by assignment:
- https://itch.io/game-assets/free/tag-2d
- https://assetstore.unity.com/?category=2d&free=true
- https://www.gamedevmarket.net/category/2d?pricing=free

**What to look for:**
- [ ] RPG character sprite sheet (top-down or side-view)
- [ ] Monster sprites (slimes are universal)
- [ ] Tileset for ground/environment
- [ ] UI skin / panel sprites
- [ ] Tree and rock sprites for gathering areas
- [ ] Icon pack for inventory items

**How to import:**
- Unity Asset Store: Window → Asset Store → search → Add to My Assets → import via Package Manager
- Itch.io / GameDevMarket: download zip → drag into `Assets/Art/` folder in Unity

---

## Step 7 — Using AI (Claude Code or Codex) with Unity

### What AI can do well
- Write and edit `.cs` scripts in `Assets/Scripts/`
- Generate ScriptableObject definitions
- Implement game logic, managers, state machines
- Fix compiler errors in the Console

### What AI cannot do
- Drag components onto GameObjects in the scene (you must do this manually)
- Configure prefabs via Inspector
- Set up scene hierarchy visually

### Workflow with Claude Code
```bash
# Open your project folder in Claude Code
cd /path/to/IdleOnDemo
claude
```

Then prompt like:
- "Create a ScriptableObject class for ItemDefinition with fields: itemName, icon (Sprite), itemType (enum: Weapon/Resource/Equipment), statBonus (int)"
- "Write a MonsterController that auto-attacks the player every 2 seconds and dies when hp reaches 0"
- "Implement AFKManager that saves DateTime.UtcNow when leaving a scene and calculates kills earned on return"

### After AI writes a script
- [ ] Unity auto-detects file changes and recompiles (watch bottom-right for spinning icon)
- [ ] Check Console window for compiler errors
- [ ] If errors: paste them back to AI — "fix this compiler error: [paste error]"
- [ ] Attach the script to a GameObject: drag from Project window onto GameObject in Hierarchy

### Removing AI-generated code
- Delete the `.cs` file from `Assets/Scripts/` — Unity will recompile and remove it
- Remove the component from any GameObjects that reference it first (Inspector → right-click component → Remove)

---

## Step 8 — Scene Setup (manual work AI can't do)

For each scene:

### Town scene
- [ ] Create GameObject → name "Camera" → add Camera component, set to Orthographic
- [ ] Create tilemap for ground (GameObject → 2D Object → Tilemap)
- [ ] Place NPC sprite (Scripticus) as a SpriteRenderer GameObject
- [ ] Add Canvas → UI panels for: player stats, quest log, area portals
- [ ] Add EventSystem (auto-created with Canvas)

### Combat Map scene
- [ ] Tilemap for background
- [ ] Player GameObject with: SpriteRenderer, PlayerController script, PlayerStats script
- [ ] Monster spawn points (empty GameObjects with MonsterSpawner script)
- [ ] UI Canvas: HP bar, XP bar, inventory button

### Woodcutting Area scene
- [ ] Tilemap background
- [ ] Tree GameObjects (SpriteRenderer + WoodcuttingNode script)
- [ ] Player with WoodcuttingController script
- [ ] UI: skill XP bar, resource counter

---

## Step 9 — Testing in Unity

### Running the game
- [ ] Press **Play button** (▶) at top center of editor
- [ ] Game view switches to runtime — test your game here
- [ ] Press Play again to stop — **all changes made during Play mode are lost**, don't edit during play

### Console window (your best friend)
- Window → General → Console
- Green = Debug.Log (your prints)
- Yellow = warnings
- Red = errors (game may still run but something is wrong)

Add logs to verify logic:
```csharp
Debug.Log($"Player dealt {damage} damage to {monster.name}");
Debug.Log($"AFK time: {elapsedSeconds}s, kills earned: {kills}");
```

### Testing the AFK mechanic specifically
- Log a timestamp, manually edit `PlayerPrefs` or mock the time delta in a test method:
```csharp
// Temporary test method — call from a UI button
public void TestAFK() {
    AFKManager.Instance.SimulateAFKTime(300); // simulate 5 minutes away
}
```

### Testing scene transitions
- File → Build Settings → add all scenes → make sure Town is scene index 0
- Test with: `SceneManager.LoadScene("CombatMap")`

---

## Step 10 — Build for Submission

### WebGL build
- [ ] File → Build Settings → WebGL selected → Build And Run
- [ ] Output folder: `Builds/WebGL/`
- [ ] Host on **itch.io** (free) — upload the WebGL folder as an HTML5 game
- [ ] Set embed size to 1280x720, enable "SharedArrayBuffer" if prompted

### Video demo
- [ ] Use OBS or QuickTime (Mac) to record screen
- [ ] Walk through: town → combat area (show auto-attack, loot drops, level up) → woodcutting (show idle accumulation) → return to combat after being away (show AFK gains)
- [ ] Target: 3–5 min video
- [ ] Upload to YouTube (unlisted is fine) or Google Drive

---

## Submission Checklist

- [ ] GitHub repo public (or Tier9GameStudios added as collaborator)
- [ ] Clean git history — meaningful commits, no `fix fix fix` messages
- [ ] Runnable WebGL build hosted on itch.io (or Windows/Mac build)
- [ ] Video demo link (YouTube or Drive)
- [ ] Submit via: https://docs.google.com/forms/d/e/1FAIpQLSfWC_TGw_9cNJoAazN81plZ2oXwXwXwXwXwXwXwXwXwXwXwXw/viewform
- [ ] Deadline: **June 21, 11:59PM EDT**

---

## Architecture Reference (for AI prompts)

Paste this to AI when starting each system:

```
Project: IdleOn demo clone in Unity 2D (Unity 6)
Architecture:
- ScriptableObjects for data (ItemDefinition, MonsterDefinition, SkillNodeDefinition)
- Singleton managers: GameManager, InventoryManager, PlayerStats, AFKManager
- Scenes: Town, CombatMap, WoodcuttingArea
- No audio (assignment requirement)
- Client-only, no server

Current task: [describe what you want]
```
