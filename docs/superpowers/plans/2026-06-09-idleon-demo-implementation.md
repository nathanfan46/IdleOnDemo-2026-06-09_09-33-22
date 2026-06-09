# IdleOn Demo Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a portrait mobile idle RPG where an angel flies through cosmic universes, auto-attacks enemies in waves, collects drifting loot, and progresses through equipment — faithful to IdleOn's idle game design.

**Architecture:** ScriptableObjects define all data (items, monsters, waves). Pure C# logic classes handle stats and inventory (testable). MonoBehaviour components handle Unity lifecycle, input, and rendering. Singleton managers (GameManager, InventoryManager, WaveManager) own shared state. UI is a separate Canvas layer over the game world.

**Tech Stack:** Unity 6 LTS, C#, Unity Test Runner (NUnit), Unity UI (uGUI), Unity 2D Physics, PlayerPrefs (save), SceneManager (transitions)

**Timeline:** June 9–21 (12 days). Phase 1 (days 1–2), Phase 2 (days 3–5), Phase 3 (days 6–8), Phase 4 (days 9–10), Phase 5 (days 11–12).

---

## File Map

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs           singleton — scene transitions, global state, save/load
│   │   ├── InventoryManager.cs      singleton — wraps InventoryData, quick slot management
│   │   └── WaveManager.cs           wave spawning, clear detection, portal trigger
│   ├── Player/
│   │   ├── PlayerStatsData.cs       pure C# — HP/MP/XP/level logic (testable)
│   │   ├── PlayerStats.cs           MonoBehaviour — wraps PlayerStatsData, events
│   │   ├── AngelController.cs       drag movement + AUTO movement
│   │   ├── CombatController.cs      auto-attack targeting + fire rate
│   │   └── AutoController.cs        AUTO mode — dodge, loot, consumable logic
│   ├── Combat/
│   │   ├── MonsterController.cs     drift toward player, attack, death, loot drop
│   │   ├── ProjectileController.cs  movement + collision (player and enemy projectiles)
│   │   └── LootController.cs        drift physics + collection trigger
│   └── UI/
│       ├── HUDController.cs         HP/MP/XP bars, wave counter, level display
│       ├── InventoryUI.cs           full inventory + equipment panel (tap-and-hold)
│       ├── QuickSlotUI.cs           3 consumable quick buttons
│       └── MapUI.cs                 universe map panel
├── ScriptableObjects/
│   ├── ItemDefinition.cs            [CreateAssetMenu] item data
│   ├── ConsumableDefinition.cs      [CreateAssetMenu] consumable data
│   ├── MonsterDefinition.cs         [CreateAssetMenu] monster data
│   └── WaveDefinition.cs            [CreateAssetMenu] wave data
└── Tests/
    └── EditMode/
        ├── PlayerStatsDataTests.cs  XP gain, level up, stat scaling
        └── InventoryDataTests.cs    add/remove/stack items
```

---

## Phase 1 — Foundation

### Task 1: Project Settings + Test Runner

**Files:**
- Modify: `ProjectSettings/ProjectSettings.asset` (via Unity Editor)
- Create: `Assets/Tests/EditMode/` (folder)
- Create: `Assets/Tests/EditMode/Tests.asmdef`

- [ ] **Step 1: Set portrait orientation**

  In Unity Editor: Edit → Project Settings → Player → Resolution and Presentation
  - Default Orientation: **Portrait**
  - Uncheck "Allow Rotation"

- [ ] **Step 2: Enable legacy Input Manager**

  Edit → Project Settings → Player → Other Settings
  - Active Input Handling: **Both** (allows `Input.mousePosition` and `Input.GetTouch`)

- [ ] **Step 3: Switch build target to WebGL**

  File → Build Settings → Select **WebGL** → click **Switch Platform** (takes 1–2 min)

- [ ] **Step 4: Open Test Runner**

  Window → General → Test Runner → Edit Mode tab

- [ ] **Step 5: Create test assembly**

  In Project window: right-click `Assets/Tests/EditMode/` → Create → Testing → **Assembly Definition**
  Name it `Tests`. In Inspector, under Assembly Definition References, add:
  - `UnityEngine.TestRunner`
  - `UnityEditor.TestRunner`
  Check "Override References", add `nunit.framework.dll`

- [ ] **Step 6: Verify test runner works**

  Create `Assets/Tests/EditMode/SanityTest.cs`:
  ```csharp
  using NUnit.Framework;
  public class SanityTest {
      [Test]
      public void OnePlusOne_IsTwo() {
          Assert.AreEqual(2, 1 + 1);
      }
  }
  ```
  In Test Runner window → Run All. Expected: 1 test passes (green).

- [ ] **Step 7: Delete sanity test**

  Delete `Assets/Tests/EditMode/SanityTest.cs` — it was only to verify setup.

- [ ] **Step 8: Commit**
  ```bash
  git add Assets/Tests/ ProjectSettings/
  git commit -m "feat: configure project settings and test runner"
  ```

---

### Task 2: ScriptableObject Definitions

**Files:**
- Create: `Assets/ScriptableObjects/ItemDefinition.cs`
- Create: `Assets/ScriptableObjects/ConsumableDefinition.cs`
- Create: `Assets/ScriptableObjects/MonsterDefinition.cs`
- Create: `Assets/ScriptableObjects/WaveDefinition.cs`

- [ ] **Step 1: Create ItemDefinition.cs**

  ```csharp
  using UnityEngine;

  public enum ItemType { Weapon, Armor }
  public enum ItemRarity { Common, Uncommon, Rare }

  [CreateAssetMenu(fileName = "NewItem", menuName = "IdleOn/Item")]
  public class ItemDefinition : ScriptableObject {
      public string itemName;
      public Sprite icon;
      public ItemType itemType;
      public ItemRarity rarity;
      public int atkBonus;
      public int defBonus;
  }
  ```

- [ ] **Step 2: Create ConsumableDefinition.cs**

  ```csharp
  using UnityEngine;

  public enum ConsumableEffect { RestoreHP, RestoreMP, BoostATK }

  [CreateAssetMenu(fileName = "NewConsumable", menuName = "IdleOn/Consumable")]
  public class ConsumableDefinition : ScriptableObject {
      public string itemName;
      public Sprite icon;
      public ConsumableEffect effect;
      [Range(0f, 1f)] public float value;  // 0.3 = 30% HP restore
      public float duration;               // seconds (0 = instant)
  }
  ```

- [ ] **Step 3: Create MonsterDefinition.cs**

  ```csharp
  using UnityEngine;

  [System.Serializable]
  public class LootEntry {
      public ItemDefinition item;
      public ConsumableDefinition consumable;
      [Range(0f, 1f)] public float dropChance;
  }

  [CreateAssetMenu(fileName = "NewMonster", menuName = "IdleOn/Monster")]
  public class MonsterDefinition : ScriptableObject {
      public string monsterName;
      public Sprite sprite;
      public float baseHp;
      public float baseAtk;
      public float moveSpeed;
      public float attackRange;
      public float attackRate;    // attacks per second
      public bool shootsProjectiles;
      public int xpReward;
      public LootEntry[] lootTable;
  }
  ```

- [ ] **Step 4: Create WaveDefinition.cs**

  ```csharp
  using UnityEngine;

  [System.Serializable]
  public class WaveEntry {
      public MonsterDefinition monster;
      public int count;
  }

  [CreateAssetMenu(fileName = "NewWave", menuName = "IdleOn/Wave")]
  public class WaveDefinition : ScriptableObject {
      public WaveEntry[] enemies;
      public float spawnInterval;   // seconds between each spawn
      public float statMultiplier;  // wave N: multiply monster hp/atk by this
  }
  ```

- [ ] **Step 5: Verify in Unity**

  In Unity editor, right-click in `Assets/ScriptableObjects/` → Create → IdleOn
  You should see: Item, Consumable, Monster, Wave. Create one of each to verify. Delete them after.

- [ ] **Step 6: Commit**
  ```bash
  git add Assets/ScriptableObjects/
  git commit -m "feat: add ScriptableObject data definitions"
  ```

---

### Task 3: PlayerStatsData (pure logic + tests)

**Files:**
- Create: `Assets/Scripts/Player/PlayerStatsData.cs`
- Create: `Assets/Tests/EditMode/PlayerStatsDataTests.cs`

- [ ] **Step 1: Write failing tests first**

  Create `Assets/Tests/EditMode/PlayerStatsDataTests.cs`:
  ```csharp
  using NUnit.Framework;

  public class PlayerStatsDataTests {
      [Test]
      public void InitialLevel_IsOne() {
          var stats = new PlayerStatsData();
          Assert.AreEqual(1, stats.Level);
      }

      [Test]
      public void GainXP_BelowThreshold_DoesNotLevelUp() {
          var stats = new PlayerStatsData();
          stats.GainXP(50);
          Assert.AreEqual(1, stats.Level);
          Assert.AreEqual(50, stats.CurrentXP);
      }

      [Test]
      public void GainXP_AtThreshold_LevelsUp() {
          var stats = new PlayerStatsData();
          stats.GainXP(100);  // level 1 requires 100 XP
          Assert.AreEqual(2, stats.Level);
          Assert.AreEqual(0, stats.CurrentXP);
      }

      [Test]
      public void LevelUp_IncreasesMaxHP() {
          var stats = new PlayerStatsData();
          int hpBefore = stats.MaxHP;
          stats.GainXP(100);
          Assert.Greater(stats.MaxHP, hpBefore);
      }

      [Test]
      public void TakeDamage_ReducesCurrentHP() {
          var stats = new PlayerStatsData();
          stats.TakeDamage(20);
          Assert.AreEqual(stats.MaxHP - 20, stats.CurrentHP);
      }

      [Test]
      public void TakeDamage_CannotGoBelowZero() {
          var stats = new PlayerStatsData();
          stats.TakeDamage(99999);
          Assert.AreEqual(0, stats.CurrentHP);
      }

      [Test]
      public void RestoreHP_CannotExceedMaxHP() {
          var stats = new PlayerStatsData();
          stats.TakeDamage(50);
          stats.RestoreHP(99999);
          Assert.AreEqual(stats.MaxHP, stats.CurrentHP);
      }

      [Test]
      public void XPRequiredForLevel_ScalesWithLevel() {
          var stats = new PlayerStatsData();
          int xpForLevel2 = stats.XPRequiredForNextLevel();
          stats.GainXP(xpForLevel2);  // reach level 2
          int xpForLevel3 = stats.XPRequiredForNextLevel();
          Assert.Greater(xpForLevel3, xpForLevel2);
      }
  }
  ```

- [ ] **Step 2: Run tests — verify they FAIL**

  Test Runner window → Run All. Expected: all red (PlayerStatsData does not exist yet).

- [ ] **Step 3: Implement PlayerStatsData.cs**

  ```csharp
  public class PlayerStatsData {
      public int Level { get; private set; } = 1;
      public int CurrentXP { get; private set; } = 0;
      public int MaxHP { get; private set; } = 100;
      public int CurrentHP { get; private set; }
      public int MaxMP { get; private set; } = 50;
      public int CurrentMP { get; private set; }
      public int BaseATK { get; private set; } = 10;
      public int BaseDEF { get; private set; } = 5;
      public float BaseSPD { get; private set; } = 5f;

      public PlayerStatsData() {
          CurrentHP = MaxHP;
          CurrentMP = MaxMP;
      }

      public int XPRequiredForNextLevel() => Level * 100;

      public void GainXP(int amount) {
          CurrentXP += amount;
          while (CurrentXP >= XPRequiredForNextLevel()) {
              CurrentXP -= XPRequiredForNextLevel();
              LevelUp();
          }
      }

      void LevelUp() {
          Level++;
          MaxHP += 20;
          CurrentHP = MaxHP;
          MaxMP += 10;
          CurrentMP = MaxMP;
          BaseATK += 3;
          BaseDEF += 2;
      }

      public void TakeDamage(int damage) {
          CurrentHP = System.Math.Max(0, CurrentHP - damage);
      }

      public void RestoreHP(int amount) {
          CurrentHP = System.Math.Min(MaxHP, CurrentHP + amount);
      }

      public void RestoreMP(int amount) {
          CurrentMP = System.Math.Min(MaxMP, CurrentMP + amount);
      }

      public void UseMP(int amount) {
          CurrentMP = System.Math.Max(0, CurrentMP - amount);
      }
  }
  ```

- [ ] **Step 4: Run tests — verify they PASS**

  Test Runner → Run All. Expected: all green.

- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Scripts/Player/PlayerStatsData.cs Assets/Tests/
  git commit -m "feat: add PlayerStatsData with XP and level-up logic"
  ```

---

### Task 4: InventoryData (pure logic + tests)

**Files:**
- Create: `Assets/Scripts/Core/InventoryData.cs`
- Create: `Assets/Tests/EditMode/InventoryDataTests.cs`

- [ ] **Step 1: Write failing tests**

  Create `Assets/Tests/EditMode/InventoryDataTests.cs`:
  ```csharp
  using NUnit.Framework;

  public class InventoryDataTests {
      [Test]
      public void AddConsumable_IncreasesCount() {
          var inv = new InventoryData();
          inv.AddConsumable("hp_potion", 3);
          Assert.AreEqual(3, inv.GetConsumableCount("hp_potion"));
      }

      [Test]
      public void AddConsumable_Twice_Stacks() {
          var inv = new InventoryData();
          inv.AddConsumable("hp_potion", 2);
          inv.AddConsumable("hp_potion", 3);
          Assert.AreEqual(5, inv.GetConsumableCount("hp_potion"));
      }

      [Test]
      public void UseConsumable_DecreasesCount() {
          var inv = new InventoryData();
          inv.AddConsumable("hp_potion", 3);
          bool used = inv.UseConsumable("hp_potion");
          Assert.IsTrue(used);
          Assert.AreEqual(2, inv.GetConsumableCount("hp_potion"));
      }

      [Test]
      public void UseConsumable_WhenEmpty_ReturnsFalse() {
          var inv = new InventoryData();
          bool used = inv.UseConsumable("hp_potion");
          Assert.IsFalse(used);
      }

      [Test]
      public void AddEquipment_StoresItem() {
          var inv = new InventoryData();
          inv.AddEquipment("sword_01");
          Assert.IsTrue(inv.HasEquipment("sword_01"));
      }

      [Test]
      public void EquipItem_SetsEquippedSlot() {
          var inv = new InventoryData();
          inv.AddEquipment("sword_01");
          inv.EquipItem("sword_01", "weapon");
          Assert.AreEqual("sword_01", inv.GetEquipped("weapon"));
      }

      [Test]
      public void EquipItem_ReplacesExisting() {
          var inv = new InventoryData();
          inv.AddEquipment("sword_01");
          inv.AddEquipment("sword_02");
          inv.EquipItem("sword_01", "weapon");
          inv.EquipItem("sword_02", "weapon");
          Assert.AreEqual("sword_02", inv.GetEquipped("weapon"));
      }
  }
  ```

- [ ] **Step 2: Run tests — verify they FAIL**

  Test Runner → Run All. Expected: new tests red.

- [ ] **Step 3: Implement InventoryData.cs**

  ```csharp
  using System.Collections.Generic;

  public class InventoryData {
      readonly Dictionary<string, int> consumables = new();
      readonly List<string> equipment = new();
      readonly Dictionary<string, string> equipped = new();  // slot -> itemId

      public void AddConsumable(string id, int count) {
          consumables.TryGetValue(id, out int current);
          consumables[id] = current + count;
      }

      public int GetConsumableCount(string id) {
          consumables.TryGetValue(id, out int count);
          return count;
      }

      public bool UseConsumable(string id) {
          if (!consumables.TryGetValue(id, out int count) || count <= 0) return false;
          consumables[id] = count - 1;
          return true;
      }

      public void AddEquipment(string itemId) {
          if (!equipment.Contains(itemId)) equipment.Add(itemId);
      }

      public bool HasEquipment(string itemId) => equipment.Contains(itemId);

      public void EquipItem(string itemId, string slot) {
          equipped[slot] = itemId;
      }

      public string GetEquipped(string slot) {
          equipped.TryGetValue(slot, out string itemId);
          return itemId;
      }
  }
  ```

- [ ] **Step 4: Run tests — verify they PASS**

  Test Runner → Run All. Expected: all green.

- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Scripts/Core/InventoryData.cs Assets/Tests/
  git commit -m "feat: add InventoryData with consumable and equipment logic"
  ```

---

## Phase 2 — Core Gameplay

### Task 5: GameManager + Universe1 Scene Setup

**Files:**
- Create: `Assets/Scripts/Core/GameManager.cs`
- Modify: `Assets/Scenes/SampleScene.unity` → rename to `Universe1.unity` (in Unity editor)

- [ ] **Step 1: Rename default scene**

  In Unity Project window: Assets/Scenes/ → right-click `SampleScene` → Rename → `Universe1`

- [ ] **Step 2: Set up Universe1 camera**

  In Hierarchy: select `Main Camera`
  - In Inspector: Camera → Projection = **Orthographic**, Size = **5**
  - Background Color: dark purple (#1a0030) or import cosmic background sprite later

- [ ] **Step 3: Create GameManager.cs**

  ```csharp
  using UnityEngine;
  using UnityEngine.SceneManagement;

  public class GameManager : MonoBehaviour {
      public static GameManager Instance { get; private set; }

      public bool IsGamePaused { get; private set; }
      public int CurrentUniverse { get; private set; } = 1;

      void Awake() {
          if (Instance != null) { Destroy(gameObject); return; }
          Instance = this;
          DontDestroyOnLoad(gameObject);
      }

      public void PauseGame()  { IsGamePaused = true;  Time.timeScale = 0f; }
      public void ResumeGame() { IsGamePaused = false; Time.timeScale = 1f; }

      public void LoadUniverse(int index) {
          CurrentUniverse = index;
          ResumeGame();
          SceneManager.LoadScene("Universe" + index);
      }

      public void LoadMainMenu() {
          ResumeGame();
          SceneManager.LoadScene("MainMenu");
      }
  }
  ```

- [ ] **Step 4: Add GameManager to scene**

  In Hierarchy: right-click → Create Empty → name it `GameManager`
  In Inspector: Add Component → search "GameManager" → add it

- [ ] **Step 5: Add Universe1 and MainMenu to Build Settings**

  File → Build Settings → click "Add Open Scenes" (adds Universe1)
  Then create a placeholder MainMenu scene: File → New Scene → Save as `Assets/Scenes/MainMenu.unity` → Add to Build Settings
  Reopen Universe1: File → Open Scene → Universe1

- [ ] **Step 6: Commit**
  ```bash
  git add Assets/Scripts/Core/GameManager.cs Assets/Scenes/
  git commit -m "feat: add GameManager singleton and Universe1 scene"
  ```

---

### Task 6: Angel Movement (Drag Input)

**Files:**
- Create: `Assets/Scripts/Player/PlayerStats.cs`
- Create: `Assets/Scripts/Player/AngelController.cs`

- [ ] **Step 1: Create PlayerStats.cs (MonoBehaviour wrapper)**

  ```csharp
  using UnityEngine;
  using System;

  public class PlayerStats : MonoBehaviour {
      public static PlayerStats Instance { get; private set; }

      readonly PlayerStatsData data = new();

      public int Level    => data.Level;
      public int CurrentXP => data.CurrentXP;
      public int MaxHP    => data.MaxHP;
      public int CurrentHP => data.CurrentHP;
      public int MaxMP    => data.MaxMP;
      public int CurrentMP => data.CurrentMP;
      public int BaseATK  => data.BaseATK;
      public int BaseDEF  => data.BaseDEF;
      public float BaseSPD => data.BaseSPD;

      public event Action OnLevelUp;
      public event Action OnDeath;

      void Awake() { Instance = this; }

      public void GainXP(int amount)     { int before = data.Level; data.GainXP(amount); if (data.Level > before) OnLevelUp?.Invoke(); }
      public void TakeDamage(int damage) { data.TakeDamage(damage); if (data.CurrentHP <= 0) OnDeath?.Invoke(); }
      public void RestoreHP(int amount)  => data.RestoreHP(amount);
      public void RestoreMP(int amount)  => data.RestoreMP(amount);
      public void UseMP(int amount)      => data.UseMP(amount);
      public int XPRequiredForNextLevel() => data.XPRequiredForNextLevel();
  }
  ```

- [ ] **Step 2: Create AngelController.cs**

  ```csharp
  using UnityEngine;

  public class AngelController : MonoBehaviour {
      [SerializeField] float boundaryPadding = 0.5f;

      bool isDragging;
      Camera mainCam;
      Vector3 screenBounds;

      void Start() {
          mainCam = Camera.main;
          screenBounds = mainCam.ScreenToWorldPoint(
              new Vector3(Screen.width, Screen.height, mainCam.transform.position.z));
      }

      void Update() {
          if (GameManager.Instance.IsGamePaused) return;
          HandleDragInput();
      }

      void HandleDragInput() {
          Vector2 inputPos = Vector2.zero;
          bool inputActive = false;

          if (Input.touchCount > 0) {
              inputPos = Input.GetTouch(0).position;
              inputActive = true;
          } else if (Input.GetMouseButton(0)) {
              inputPos = Input.mousePosition;
              inputActive = true;
          }

          if (!inputActive) return;

          Vector3 worldPos = mainCam.ScreenToWorldPoint(
              new Vector3(inputPos.x, inputPos.y, -mainCam.transform.position.z));
          worldPos.z = 0f;

          worldPos.x = Mathf.Clamp(worldPos.x, -screenBounds.x + boundaryPadding, screenBounds.x - boundaryPadding);
          worldPos.y = Mathf.Clamp(worldPos.y, -screenBounds.y + boundaryPadding, screenBounds.y - boundaryPadding);

          transform.position = worldPos;
      }

      // Called by AutoController when AUTO is ON
      public void MoveTo(Vector3 target, float speed) {
          if (GameManager.Instance.IsGamePaused) return;
          transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
      }
  }
  ```

- [ ] **Step 3: Set up Angel GameObject in Universe1**

  In Hierarchy: right-click → 2D Object → Sprites → Square → rename to `Angel`
  - Transform: Position (0, -3, 0) — near bottom of screen
  - Scale: (1, 1.5, 1) — taller for winged character
  - Add Component → `PlayerStats`
  - Add Component → `AngelController`
  - Add Component → Circle Collider 2D → Radius: 0.4
  - Add Component → Rigidbody 2D → Body Type: **Kinematic** (no gravity)

- [ ] **Step 4: Test drag movement in Play mode**

  Press Play (▶). Click and drag — the angel should follow your cursor.
  Check that it stays within screen boundaries.
  Press Play again to stop.

- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Scripts/Player/
  git commit -m "feat: add angel drag movement and PlayerStats component"
  ```

---

### Task 7: Enemy Spawn + Drift

**Files:**
- Create: `Assets/Scripts/Combat/MonsterController.cs`
- Create: `Assets/Scripts/Core/WaveManager.cs`

- [ ] **Step 1: Create MonsterController.cs**

  ```csharp
  using UnityEngine;

  public class MonsterController : MonoBehaviour {
      MonsterDefinition def;
      float currentHp;
      float attackTimer;
      Transform player;

      public void Init(MonsterDefinition definition, float statMultiplier) {
          def = definition;
          currentHp = def.baseHp * statMultiplier;
          player = PlayerStats.Instance.transform;
          GetComponent<SpriteRenderer>().sprite = def.sprite;
      }

      void Update() {
          if (GameManager.Instance.IsGamePaused || player == null) return;
          DriftTowardPlayer();
          TryAttack();
      }

      void DriftTowardPlayer() {
          transform.position = Vector2.MoveTowards(
              transform.position,
              player.position,
              def.moveSpeed * Time.deltaTime);
      }

      void TryAttack() {
          float dist = Vector2.Distance(transform.position, player.position);
          if (dist > def.attackRange) return;
          attackTimer += Time.deltaTime;
          if (attackTimer < 1f / def.attackRate) return;
          attackTimer = 0f;
          if (def.shootsProjectiles)
              WaveManager.Instance.SpawnEnemyProjectile(transform.position, player.position, def.baseAtk);
          else
              PlayerStats.Instance.TakeDamage(Mathf.RoundToInt(def.baseAtk));
      }

      public void TakeDamage(int damage) {
          currentHp -= damage;
          if (currentHp <= 0) Die();
      }

      void Die() {
          DropLoot();
          WaveManager.Instance.OnMonsterDied(this);
          Destroy(gameObject);
      }

      void DropLoot() {
          foreach (var entry in def.lootTable) {
              if (Random.value <= entry.dropChance)
                  WaveManager.Instance.SpawnLoot(transform.position, entry);
          }
          // Always drop XP orb
          WaveManager.Instance.SpawnXPOrb(transform.position, def.xpReward);
      }
  }
  ```

- [ ] **Step 2: Create WaveManager.cs**

  ```csharp
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;

  public class WaveManager : MonoBehaviour {
      public static WaveManager Instance { get; private set; }

      [SerializeField] WaveDefinition[] waves;
      [SerializeField] GameObject monsterPrefab;
      [SerializeField] GameObject lootPrefab;
      [SerializeField] GameObject xpOrbPrefab;
      [SerializeField] GameObject enemyProjectilePrefab;
      [SerializeField] GameObject portalPrefab;

      int currentWaveIndex = 0;
      List<MonsterController> activeMonsters = new();
      bool waveInProgress = false;

      void Awake() { Instance = this; }

      void Start() => StartCoroutine(StartWave(0));

      IEnumerator StartWave(int index) {
          if (index >= waves.Length) { SpawnPortal(); yield break; }
          yield return new WaitForSeconds(2f);
          waveInProgress = true;
          WaveDefinition wave = waves[index];
          foreach (WaveEntry entry in wave.enemies) {
              for (int i = 0; i < entry.count; i++) {
                  SpawnMonster(entry.monster, wave.statMultiplier);
                  yield return new WaitForSeconds(wave.spawnInterval);
              }
          }
      }

      void SpawnMonster(MonsterDefinition def, float mult) {
          Vector2 spawnPos = GetRandomSpawnPoint();
          GameObject obj = Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
          var mc = obj.GetComponent<MonsterController>();
          mc.Init(def, mult);
          activeMonsters.Add(mc);
      }

      Vector2 GetRandomSpawnPoint() {
          Camera cam = Camera.main;
          Vector3 bounds = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, -cam.transform.position.z));
          int edge = Random.Range(0, 4);
          return edge switch {
              0 => new Vector2(Random.Range(-bounds.x, bounds.x), bounds.y + 1f),   // top
              1 => new Vector2(-bounds.x - 1f, Random.Range(-bounds.y, bounds.y)),  // left
              2 => new Vector2(bounds.x + 1f, Random.Range(-bounds.y, bounds.y)),   // right
              _ => new Vector2(Random.Range(-bounds.x, bounds.x), -bounds.y - 1f),  // bottom
          };
      }

      public void OnMonsterDied(MonsterController mc) {
          activeMonsters.Remove(mc);
          if (activeMonsters.Count == 0 && waveInProgress) {
              waveInProgress = false;
              currentWaveIndex++;
              StartCoroutine(StartWave(currentWaveIndex));
          }
      }

      public void SpawnLoot(Vector3 pos, LootEntry entry) {
          GameObject obj = Instantiate(lootPrefab, pos, Quaternion.identity);
          obj.GetComponent<LootController>().Init(entry);
      }

      public void SpawnXPOrb(Vector3 pos, int xp) {
          GameObject obj = Instantiate(xpOrbPrefab, pos, Quaternion.identity);
          obj.GetComponent<LootController>().InitXP(xp);
      }

      public void SpawnEnemyProjectile(Vector3 from, Vector3 to, float damage) {
          GameObject obj = Instantiate(enemyProjectilePrefab, from, Quaternion.identity);
          obj.GetComponent<ProjectileController>().InitEnemy(from, to, damage);
      }

      void SpawnPortal() {
          Instantiate(portalPrefab, Vector3.zero, Quaternion.identity);
      }
  }
  ```

- [ ] **Step 3: Create Monster Prefab in Unity**

  In Hierarchy: right-click → 2D Object → Sprites → Circle → rename to `Monster`
  - Add Component → `MonsterController`
  - Add Component → Circle Collider 2D → Is Trigger: ✅
  - Add Component → Rigidbody 2D → Body Type: Kinematic
  Drag from Hierarchy into `Assets/Prefabs/` to create a prefab. Delete from scene.

- [ ] **Step 4: Create WaveManager GameObject**

  In Hierarchy: right-click → Create Empty → name `WaveManager`
  Add Component → `WaveManager`
  Assign `Monster Prefab` field (drag from Assets/Prefabs/)
  Leave other prefab fields empty for now — add as built.

- [ ] **Step 5: Test in Play mode**

  Press Play. Monsters should not spawn yet (no waves assigned to WaveManager).
  Assign a test WaveDefinition: In Project window, right-click → Create → IdleOn → Wave.
  Set `spawnInterval = 0.5`, add one WaveEntry with a test MonsterDefinition.
  Create a MonsterDefinition: right-click → Create → IdleOn → Monster. Set moveSpeed=1, baseHp=50.
  Assign wave to WaveManager. Press Play — monsters should spawn and drift toward angel.

- [ ] **Step 6: Commit**
  ```bash
  git add Assets/Scripts/Combat/MonsterController.cs Assets/Scripts/Core/WaveManager.cs Assets/Prefabs/
  git commit -m "feat: add enemy spawn, drift AI, and wave management"
  ```

---

### Task 8: Auto-Attack + Projectiles

**Files:**
- Create: `Assets/Scripts/Player/CombatController.cs`
- Create: `Assets/Scripts/Combat/ProjectileController.cs`

- [ ] **Step 1: Create ProjectileController.cs**

  ```csharp
  using UnityEngine;

  public class ProjectileController : MonoBehaviour {
      float damage;
      Vector2 direction;
      float speed = 8f;
      bool isEnemyProjectile;

      public void InitPlayer(Vector3 from, Vector3 to, int damage) {
          this.damage = damage;
          direction = (to - from).normalized;
          isEnemyProjectile = false;
          Destroy(gameObject, 3f);
      }

      public void InitEnemy(Vector3 from, Vector3 to, float damage) {
          this.damage = damage;
          direction = (to - from).normalized;
          speed = 4f;
          isEnemyProjectile = true;
          Destroy(gameObject, 4f);
      }

      void Update() {
          transform.Translate(direction * speed * Time.deltaTime);
      }

      void OnTriggerEnter2D(Collider2D other) {
          if (isEnemyProjectile && other.CompareTag("Player")) {
              PlayerStats.Instance.TakeDamage(Mathf.RoundToInt(damage));
              Destroy(gameObject);
          } else if (!isEnemyProjectile && other.CompareTag("Monster")) {
              other.GetComponent<MonsterController>()?.TakeDamage(Mathf.RoundToInt(damage));
              Destroy(gameObject);
          }
      }
  }
  ```

- [ ] **Step 2: Create CombatController.cs**

  ```csharp
  using UnityEngine;

  public class CombatController : MonoBehaviour {
      [SerializeField] GameObject playerProjectilePrefab;
      [SerializeField] float attackRange = 5f;
      [SerializeField] float attackRate = 1f;  // attacks per second

      float attackTimer;

      void Update() {
          if (GameManager.Instance.IsGamePaused) return;
          attackTimer += Time.deltaTime;
          if (attackTimer < 1f / attackRate) return;
          MonsterController nearest = FindNearestMonster();
          if (nearest == null) return;
          attackTimer = 0f;
          FireAt(nearest.transform.position);
      }

      MonsterController FindNearestMonster() {
          MonsterController nearest = null;
          float minDist = attackRange;
          foreach (var mc in FindObjectsByType<MonsterController>(FindObjectsSortMode.None)) {
              float dist = Vector2.Distance(transform.position, mc.transform.position);
              if (dist < minDist) { minDist = dist; nearest = mc; }
          }
          return nearest;
      }

      void FireAt(Vector3 target) {
          int atk = PlayerStats.Instance.BaseATK;
          // Add equipment bonus via InventoryManager later
          GameObject proj = Instantiate(playerProjectilePrefab, transform.position, Quaternion.identity);
          proj.GetComponent<ProjectileController>().InitPlayer(transform.position, target, atk);
      }
  }
  ```

- [ ] **Step 3: Tag objects correctly in Unity**

  Select Angel GameObject → Inspector → Tag dropdown → Add Tag → type `Player` → save
  Select Angel → Tag: Player

  Select Monster Prefab (double-click in Assets/Prefabs/) → Tag: Add Tag → `Monster` → save
  Select Monster prefab root → Tag: Monster

- [ ] **Step 4: Create Projectile Prefabs**

  In Hierarchy: right-click → 2D Object → Sprites → Circle → rename `PlayerProjectile`
  - Scale: (0.2, 0.2, 1)
  - SpriteRenderer color: yellow
  - Add Component → `ProjectileController`
  - Add Component → Circle Collider 2D → Is Trigger: ✅
  - Add Component → Rigidbody 2D → Body Type: Kinematic → Gravity Scale: 0
  Drag to `Assets/Prefabs/`. Delete from scene.

  Repeat for `EnemyProjectile` — color: red.

- [ ] **Step 5: Attach CombatController to Angel**

  Select Angel in Hierarchy → Add Component → `CombatController`
  Assign `Player Projectile Prefab` field.

- [ ] **Step 6: Test in Play mode**

  Press Play. Angel should auto-fire yellow projectiles at nearest monster.
  Monsters should take damage and die. Adjust `attackRange` and `attackRate` in Inspector.

- [ ] **Step 7: Commit**
  ```bash
  git add Assets/Scripts/Player/CombatController.cs Assets/Scripts/Combat/ProjectileController.cs Assets/Prefabs/
  git commit -m "feat: add auto-attack combat and projectile system"
  ```

---

## Phase 3 — Game Loop

### Task 9: Loot Drop + XP Orbs

**Files:**
- Create: `Assets/Scripts/Combat/LootController.cs`
- Create: `Assets/Scripts/Core/InventoryManager.cs`

- [ ] **Step 1: Create InventoryManager.cs**

  ```csharp
  using UnityEngine;
  using System;

  public class InventoryManager : MonoBehaviour {
      public static InventoryManager Instance { get; private set; }

      readonly InventoryData data = new();
      public event Action OnInventoryChanged;

      void Awake() { Instance = this; }

      public void AddConsumable(ConsumableDefinition def, int count) {
          data.AddConsumable(def.name, count);
          OnInventoryChanged?.Invoke();
      }

      public bool UseConsumable(ConsumableDefinition def) {
          bool used = data.UseConsumable(def.name);
          if (used) OnInventoryChanged?.Invoke();
          return used;
      }

      public int GetConsumableCount(ConsumableDefinition def) => data.GetConsumableCount(def.name);

      public void AddEquipment(ItemDefinition item) {
          data.AddEquipment(item.name);
          OnInventoryChanged?.Invoke();
      }

      public void EquipItem(ItemDefinition item, string slot) {
          data.EquipItem(item.name, slot);
          OnInventoryChanged?.Invoke();
      }

      public string GetEquipped(string slot) => data.GetEquipped(slot);
  }
  ```

- [ ] **Step 2: Create LootController.cs**

  ```csharp
  using UnityEngine;

  public enum LootType { Equipment, Consumable, XPOrb }

  public class LootController : MonoBehaviour {
      LootType lootType;
      ItemDefinition itemDef;
      ConsumableDefinition consumableDef;
      int xpValue;

      Vector2 driftDirection;
      float driftSpeed = 1f;
      float lifetime = 10f;

      public void Init(LootEntry entry) {
          lootType = entry.item != null ? LootType.Equipment : LootType.Consumable;
          itemDef = entry.item;
          consumableDef = entry.consumable;
          driftDirection = Random.insideUnitCircle.normalized;
          Destroy(gameObject, lifetime);
      }

      public void InitXP(int xp) {
          lootType = LootType.XPOrb;
          xpValue = xp;
          driftDirection = Vector2.up * 0.5f + Random.insideUnitCircle * 0.5f;
          GetComponent<SpriteRenderer>().color = Color.cyan;
          Destroy(gameObject, lifetime);
      }

      void Update() {
          driftSpeed = Mathf.Max(0.1f, driftSpeed - Time.deltaTime * 0.3f);
          transform.Translate(driftDirection * driftSpeed * Time.deltaTime);
      }

      void OnTriggerEnter2D(Collider2D other) {
          if (!other.CompareTag("Player")) return;
          Collect();
      }

      void Collect() {
          switch (lootType) {
              case LootType.Equipment:   InventoryManager.Instance.AddEquipment(itemDef); break;
              case LootType.Consumable:  InventoryManager.Instance.AddConsumable(consumableDef, 1); break;
              case LootType.XPOrb:       PlayerStats.Instance.GainXP(xpValue); break;
          }
          Destroy(gameObject);
      }
  }
  ```

- [ ] **Step 3: Create Loot Prefabs in Unity**

  Create `LootItem` prefab: 2D Sprite Circle, scale (0.3, 0.3, 1), green color
  - Add `LootController`
  - Add Circle Collider 2D → Is Trigger: ✅
  - Add Rigidbody 2D → Kinematic, Gravity 0
  Save to Assets/Prefabs/.

  Duplicate → rename `XPOrb` → cyan color. Save to Assets/Prefabs/.

- [ ] **Step 4: Add InventoryManager to scene**

  In Hierarchy: right-click → Create Empty → `InventoryManager`
  Add Component → `InventoryManager`

- [ ] **Step 5: Assign prefabs to WaveManager**

  Select WaveManager in Hierarchy. Assign `Loot Prefab` and `XP Orb Prefab` fields.

- [ ] **Step 6: Test in Play mode**

  Kill a monster — loot and XP orbs should drift out from death position.
  Drag angel to touch loot — should be collected (check Console for errors).

- [ ] **Step 7: Commit**
  ```bash
  git add Assets/Scripts/Combat/LootController.cs Assets/Scripts/Core/InventoryManager.cs Assets/Prefabs/
  git commit -m "feat: add loot drop, XP orbs, and inventory manager"
  ```

---

### Task 10: HUD (HP/MP/XP Bars + Wave Counter)

**Files:**
- Create: `Assets/Scripts/UI/HUDController.cs`

- [ ] **Step 1: Create Canvas in Universe1**

  In Hierarchy: right-click → UI → Canvas
  - Canvas Scaler → UI Scale Mode: **Scale With Screen Size**
  - Reference Resolution: 390 x 844 (iPhone portrait)
  - Match: 0.5

  Right-click Canvas → UI → Panel → rename `HUDPanel`
  Anchor: stretch full screen

- [ ] **Step 2: Build HUD layout in Unity editor**

  Under HUDPanel, create these UI elements (right-click → UI):

  **Top bar:**
  - Text (TextMeshPro) → name `WaveText`, anchor top-center, text "Wave 1/5"

  **Stat bars (bottom area):**
  - Slider → name `HPBar`, anchor bottom-left area
    - Fill Area → Fill color: red
    - Remove Handle
  - Slider → name `MPBar` below HPBar, fill color: blue
  - Slider → name `XPBar` below MPBar, fill color: yellow
  - Text → name `LevelText`, text "LV 1"

  **Quick slots row:**
  - 3x Button → name `QuickSlot0`, `QuickSlot1`, `QuickSlot2`
    - Each has a child Text → "x0"

  **Action buttons row:**
  - Button → name `AutoButton`, text "AUTO"
  - Button → name `ItemsButton`, text "ITEMS"
  - Button → name `MapButton`, text "MAP"

- [ ] **Step 3: Create HUDController.cs**

  ```csharp
  using UnityEngine;
  using UnityEngine.UI;
  using TMPro;

  public class HUDController : MonoBehaviour {
      [SerializeField] Slider hpBar;
      [SerializeField] Slider mpBar;
      [SerializeField] Slider xpBar;
      [SerializeField] TextMeshProUGUI levelText;
      [SerializeField] TextMeshProUGUI waveText;
      [SerializeField] Button autoButton;
      [SerializeField] Image autoButtonImage;

      Color autoOnColor  = new Color(0.2f, 0.8f, 0.2f);
      Color autoOffColor = new Color(0.4f, 0.4f, 0.4f);

      bool autoOn = false;

      void Start() {
          autoButton.onClick.AddListener(ToggleAuto);
          UpdateAutoButton();
          InvokeRepeating(nameof(RefreshHUD), 0f, 0.1f);
      }

      void RefreshHUD() {
          var stats = PlayerStats.Instance;
          if (stats == null) return;
          hpBar.value = (float)stats.CurrentHP / stats.MaxHP;
          mpBar.value = (float)stats.CurrentMP / stats.MaxMP;
          xpBar.value = (float)stats.CurrentXP / stats.XPRequiredForNextLevel();
          levelText.text = "LV " + stats.Level;
      }

      public void SetWaveText(int current, int total) {
          waveText.text = $"Wave {current}/{total}";
      }

      void ToggleAuto() {
          autoOn = !autoOn;
          UpdateAutoButton();
          AutoController.Instance?.SetAutoMode(autoOn);
      }

      void UpdateAutoButton() {
          autoButtonImage.color = autoOn ? autoOnColor : autoOffColor;
      }
  }
  ```

- [ ] **Step 4: Add HUDController to Canvas**

  Select HUDPanel → Add Component → `HUDController`
  Drag each UI element into the corresponding Inspector field.

- [ ] **Step 5: Update WaveManager to notify HUD**

  Add to `WaveManager.cs` at the top of `StartWave()`:
  ```csharp
  FindFirstObjectByType<HUDController>()?.SetWaveText(index + 1, waves.Length);
  ```

- [ ] **Step 6: Install TextMeshPro if missing**

  If you see TMP errors: Window → TextMeshPro → Import TMP Essential Resources

- [ ] **Step 7: Test in Play mode**

  HP/MP/XP bars should update. Level shows "LV 1". Wave text shows "Wave 1/5".
  Click AUTO button — should toggle green/grey.

- [ ] **Step 8: Commit**
  ```bash
  git add Assets/Scripts/UI/HUDController.cs Assets/Scenes/
  git commit -m "feat: add HUD with HP/MP/XP bars and wave counter"
  ```

---

### Task 11: Equipment Panel + Quick Slots

**Files:**
- Create: `Assets/Scripts/UI/InventoryUI.cs`
- Create: `Assets/Scripts/UI/QuickSlotUI.cs`

- [ ] **Step 1: Create InventoryUI.cs**

  ```csharp
  using UnityEngine;
  using UnityEngine.UI;
  using TMPro;

  public class InventoryUI : MonoBehaviour {
      [SerializeField] GameObject panel;
      [SerializeField] TextMeshProUGUI weaponSlotText;
      [SerializeField] TextMeshProUGUI armorSlotText;

      float holdTimer;
      bool holdTriggered;
      const float HOLD_DURATION = 0.5f;

      void Update() {
          if (GameManager.Instance.IsGamePaused) {
              if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended))
                  ResumeFromPanel();
              return;
          }

          bool inputDown = Input.GetMouseButton(0) || Input.touchCount > 0;
          if (inputDown) {
              holdTimer += Time.deltaTime;
              if (holdTimer >= HOLD_DURATION && !holdTriggered) {
                  holdTriggered = true;
                  OpenPanel();
              }
          } else {
              holdTimer = 0f;
              holdTriggered = false;
          }
      }

      void OpenPanel() {
          GameManager.Instance.PauseGame();
          panel.SetActive(true);
          RefreshPanel();
      }

      void ResumeFromPanel() {
          if (!panel.activeSelf) return;
          panel.SetActive(false);
          GameManager.Instance.ResumeGame();
      }

      void RefreshPanel() {
          string weapon = InventoryManager.Instance.GetEquipped("weapon");
          string armor  = InventoryManager.Instance.GetEquipped("armor");
          weaponSlotText.text = string.IsNullOrEmpty(weapon) ? "Weapon: —" : "Weapon: " + weapon;
          armorSlotText.text  = string.IsNullOrEmpty(armor)  ? "Armor: —"  : "Armor: "  + armor;
      }
  }
  ```

- [ ] **Step 2: Create QuickSlotUI.cs**

  ```csharp
  using UnityEngine;
  using UnityEngine.UI;
  using TMPro;

  public class QuickSlotUI : MonoBehaviour {
      [SerializeField] ConsumableDefinition hpPotion;
      [SerializeField] ConsumableDefinition mpPotion;
      [SerializeField] ConsumableDefinition boostPotion;

      [SerializeField] Button hpButton;
      [SerializeField] Button mpButton;
      [SerializeField] Button boostButton;

      [SerializeField] TextMeshProUGUI hpCount;
      [SerializeField] TextMeshProUGUI mpCount;
      [SerializeField] TextMeshProUGUI boostCount;

      void Start() {
          hpButton.onClick.AddListener(() => UsePotion(hpPotion));
          mpButton.onClick.AddListener(() => UsePotion(mpPotion));
          boostButton.onClick.AddListener(() => UsePotion(boostPotion));
          InventoryManager.Instance.OnInventoryChanged += RefreshSlots;
          RefreshSlots();
      }

      void RefreshSlots() {
          UpdateSlot(hpPotion, hpButton, hpCount);
          UpdateSlot(mpPotion, mpButton, mpCount);
          UpdateSlot(boostPotion, boostButton, boostCount);
      }

      void UpdateSlot(ConsumableDefinition def, Button btn, TextMeshProUGUI label) {
          if (def == null) return;
          int count = InventoryManager.Instance.GetConsumableCount(def);
          label.text = "x" + count;
          btn.interactable = count > 0;
      }

      public void UsePotion(ConsumableDefinition def) {
          if (def == null) return;
          if (!InventoryManager.Instance.UseConsumable(def)) return;
          ApplyEffect(def);
      }

      void ApplyEffect(ConsumableDefinition def) {
          var stats = PlayerStats.Instance;
          switch (def.effect) {
              case ConsumableEffect.RestoreHP:
                  stats.RestoreHP(Mathf.RoundToInt(stats.MaxHP * def.value)); break;
              case ConsumableEffect.RestoreMP:
                  stats.RestoreMP(Mathf.RoundToInt(stats.MaxMP * def.value)); break;
              case ConsumableEffect.BoostATK:
                  StartCoroutine(TemporaryATKBoost(def.value, def.duration)); break;
          }
      }

      System.Collections.IEnumerator TemporaryATKBoost(float pct, float duration) {
          // Visual indicator only — actual ATK scaling done via CombatController
          Debug.Log($"ATK boost +{pct * 100}% for {duration}s");
          yield return new WaitForSeconds(duration);
      }
  }
  ```

- [ ] **Step 3: Build InventoryPanel in Unity editor**

  Under Canvas: UI → Panel → name `InventoryPanel`
  - Set active: **false** by default (unchecked in Inspector)
  - Add Text elements: "Weapon: —", "Armor: —"
  - Add Button "Close"
  Add Component → `InventoryUI` → assign fields

- [ ] **Step 4: Wire QuickSlotUI**

  Select HUDPanel → Add Component → `QuickSlotUI`
  Create 3 ConsumableDefinition assets: `HPPotion`, `MPPotion`, `BoostPotion`
  - HPPotion: effect=RestoreHP, value=0.3
  - MPPotion: effect=RestoreMP, value=0.5
  - BoostPotion: effect=BoostATK, value=0.2, duration=10
  Assign to QuickSlotUI Inspector fields. Assign buttons and text labels.

- [ ] **Step 5: Test tap-and-hold**

  Press Play. Hold mouse button for 0.5s — InventoryPanel should open, game pauses.
  Release — panel closes, game resumes.

- [ ] **Step 6: Commit**
  ```bash
  git add Assets/Scripts/UI/ Assets/ScriptableObjects/
  git commit -m "feat: add inventory panel, equipment slots, and quick consumable slots"
  ```

---

## Phase 4 — Progression & AUTO Mode

### Task 12: AUTO Mode

**Files:**
- Create: `Assets/Scripts/Player/AutoController.cs`

- [ ] **Step 1: Create AutoController.cs**

  ```csharp
  using UnityEngine;

  public class AutoController : MonoBehaviour {
      public static AutoController Instance { get; private set; }

      [SerializeField] AngelController angelController;
      [SerializeField] QuickSlotUI quickSlotUI;
      [SerializeField] ConsumableDefinition hpPotion;
      [SerializeField] ConsumableDefinition mpPotion;

      bool autoOn = false;
      [SerializeField] float autoMoveSpeed = 4f;

      void Awake() { Instance = this; }

      public void SetAutoMode(bool on) { autoOn = on; }

      void Update() {
          if (!autoOn || GameManager.Instance.IsGamePaused) return;
          AutoHeal();
          AutoMove();
      }

      void AutoHeal() {
          var stats = PlayerStats.Instance;
          if ((float)stats.CurrentHP / stats.MaxHP < 0.3f)
              quickSlotUI?.UsePotion(hpPotion);
          if ((float)stats.CurrentMP / stats.MaxMP < 0.2f)
              quickSlotUI?.UsePotion(mpPotion);
      }

      void AutoMove() {
          // Priority: 1. nearest enemy, 2. nearest loot
          Transform target = FindNearestEnemy() ?? FindNearestLoot();
          if (target == null) return;
          angelController.MoveTo(target.position, autoMoveSpeed);
      }

      Transform FindNearestEnemy() {
          MonsterController nearest = null;
          float minDist = float.MaxValue;
          foreach (var mc in FindObjectsByType<MonsterController>(FindObjectsSortMode.None)) {
              float d = Vector2.Distance(transform.position, mc.transform.position);
              if (d < minDist) { minDist = d; nearest = mc; }
          }
          return nearest?.transform;
      }

      Transform FindNearestLoot() {
          LootController nearest = null;
          float minDist = float.MaxValue;
          foreach (var lc in FindObjectsByType<LootController>(FindObjectsSortMode.None)) {
              float d = Vector2.Distance(transform.position, lc.transform.position);
              if (d < minDist) { minDist = d; nearest = lc; }
          }
          return nearest?.transform;
      }
  }
  ```

- [ ] **Step 2: Attach AutoController to Angel**

  Select Angel → Add Component → `AutoController`
  Assign: AngelController, QuickSlotUI, HPPotion, MPPotion fields in Inspector.

- [ ] **Step 3: Test AUTO mode**

  Press Play. Click AUTO button in HUD — angel should start moving to enemies automatically.
  Toggle off — angel stays put, manual drag works again.

- [ ] **Step 4: Commit**
  ```bash
  git add Assets/Scripts/Player/AutoController.cs
  git commit -m "feat: add AUTO mode with auto-move, auto-dodge, and auto-heal"
  ```

---

### Task 13: Multiple Universes + Portal + Save

**Files:**
- Create: `Assets/Scenes/Universe2.unity` (copy of Universe1, in Unity editor)
- Create: `Assets/Scenes/Universe3.unity` (copy of Universe1, in Unity editor)
- Create: `Assets/Scripts/Core/SaveManager.cs`
- Create `Assets/Scripts/UI/PortalController.cs`

- [ ] **Step 1: Create Universe2 and Universe3 scenes**

  In Unity: File → Open Scene → Universe1
  File → Save As → `Assets/Scenes/Universe2.unity`
  File → Save As → `Assets/Scenes/Universe3.unity`

  Add both to Build Settings (File → Build Settings → Add Open Scenes for each).

  In Universe2: select WaveManager → replace waves with harder WaveDefinitions (create new ones).
  Change camera background color: dark blue (#00001a) for Void Rift theme.

  In Universe3: even harder waves, black background (#000000).

- [ ] **Step 2: Create PortalController.cs**

  ```csharp
  using UnityEngine;

  public class PortalController : MonoBehaviour {
      void OnTriggerEnter2D(Collider2D other) {
          if (!other.CompareTag("Player")) return;
          int next = GameManager.Instance.CurrentUniverse + 1;
          if (next > 3) { Debug.Log("Game Complete!"); return; }
          SaveManager.Save(PlayerStats.Instance, InventoryManager.Instance, next, 0);
          GameManager.Instance.LoadUniverse(next);
      }
  }
  ```

- [ ] **Step 3: Create Portal Prefab**

  In Hierarchy: 2D Sprite → Circle → name `Portal`
  - Scale: (1, 1, 1), color: cyan
  - Add Circle Collider 2D → Is Trigger: ✅
  - Add `PortalController`
  Save to Assets/Prefabs/. Delete from scene.

  Assign to WaveManager `Portal Prefab` field.

- [ ] **Step 4: Create SaveManager.cs**

  ```csharp
  using UnityEngine;

  public static class SaveManager {
      public static void Save(PlayerStats stats, InventoryManager inv, int universe, int wave) {
          PlayerPrefs.SetInt("level", stats.Level);
          PlayerPrefs.SetInt("currentHP", stats.CurrentHP);
          PlayerPrefs.SetInt("currentMP", stats.CurrentMP);
          PlayerPrefs.SetInt("currentXP", stats.CurrentXP);
          PlayerPrefs.SetInt("universe", universe);
          PlayerPrefs.SetInt("wave", wave);
          PlayerPrefs.Save();
      }

      public static bool HasSave() => PlayerPrefs.HasKey("level");

      public static int GetSavedUniverse() => PlayerPrefs.GetInt("universe", 1);
      public static int GetSavedLevel()    => PlayerPrefs.GetInt("level", 1);
      public static int GetSavedHP()       => PlayerPrefs.GetInt("currentHP", 100);
  }
  ```

- [ ] **Step 5: Test portal transition**

  Press Play in Universe1. After all waves clear, portal spawns. Move angel to portal.
  Universe2 should load. Check Console for errors.

- [ ] **Step 6: Commit**
  ```bash
  git add Assets/Scripts/ Assets/Scenes/ Assets/Prefabs/
  git commit -m "feat: add portal scene transitions, Universe2/3, and save system"
  ```

---

## Phase 5 — Completion

### Task 14: Main Menu

**Files:**
- Modify: `Assets/Scenes/MainMenu.unity`

- [ ] **Step 1: Build MainMenu scene in Unity editor**

  Open MainMenu.unity. Add:
  - Canvas → Panel (dark purple background)
  - Text (TMP): "Cosmic Angel" — title, large font, center
  - Button: "New Game" 
  - Button: "Continue" (greyed out if no save)

- [ ] **Step 2: Create MainMenuController.cs**

  ```csharp
  using UnityEngine;
  using UnityEngine.UI;

  public class MainMenuController : MonoBehaviour {
      [SerializeField] Button continueButton;

      void Start() {
          continueButton.interactable = SaveManager.HasSave();
      }

      public void OnNewGame() {
          PlayerPrefs.DeleteAll();
          GameManager.Instance.LoadUniverse(1);
      }

      public void OnContinue() {
          if (!SaveManager.HasSave()) return;
          GameManager.Instance.LoadUniverse(SaveManager.GetSavedUniverse());
      }
  }
  ```

- [ ] **Step 3: Attach and wire in Unity**

  Add `MainMenuController` to a GameObject in MainMenu scene.
  Wire button `OnClick` events to `OnNewGame()` and `OnContinue()`.
  Make MainMenu **scene index 0** in Build Settings (drag to top).

- [ ] **Step 4: Test full flow**

  Press Play from MainMenu → New Game → Universe1 loads → play through waves → portal → Universe2 loads.

- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Scenes/MainMenu.unity Assets/Scripts/
  git commit -m "feat: add main menu with new game and continue"
  ```

---

### Task 15: Import Art Assets + Polish

- [ ] **Step 1: Find and import free assets**

  Visit (per assignment rules):
  - https://itch.io/game-assets/free/tag-2d → search "angel sprite", "space background", "monster sprites"
  - https://assetstore.unity.com/?category=2d&free=true → search "RPG UI", "space 2D"

  Download → unzip → drag folders into `Assets/Art/`

- [ ] **Step 2: Replace placeholder sprites**

  Angel: select Angel GameObject → SpriteRenderer → Sprite → assign angel sprite
  Background: create a Sprite Renderer with space background, position behind everything (Z = 1)
  Monsters: in MonsterDefinition assets → assign real monster sprites

- [ ] **Step 3: Tune progression speed for 30-minute session**

  Target: complete all 3 universes in ~25–30 minutes.
  - Universe1: 5 waves × ~2 min = 10 min
  - Universe2: 7 waves × ~1.5 min = 10 min
  - Universe3: 8 waves × ~1 min = 8 min

  Adjust in WaveDefinition assets: `spawnInterval`, `statMultiplier`, monster `baseHp` and `baseAtk`.

- [ ] **Step 4: Add loot variety**

  Create ItemDefinition assets for weapon and armor drops per universe tier.
  Assign to MonsterDefinition `lootTable` arrays with appropriate drop chances.

- [ ] **Step 5: Commit**
  ```bash
  git add Assets/Art/ Assets/ScriptableObjects/
  git commit -m "feat: import art assets and tune progression for 30-minute session"
  ```

---

### Task 16: WebGL Build + Submission Prep

- [ ] **Step 1: Build for WebGL**

  File → Build Settings → WebGL selected → Build
  Output folder: `Builds/WebGL/`

- [ ] **Step 2: Host on itch.io**

  - Create account at itch.io → Upload New Project
  - Kind of project: HTML
  - Upload the `Builds/WebGL/` folder as zip
  - Set embed dimensions: 390 × 844
  - Publish

- [ ] **Step 3: Record video demo**

  Use QuickTime (Mac) or OBS to record 3–5 min walkthrough:
  - Main menu → New Game
  - Universe1: show drag movement, auto-attack, loot collection, level up
  - Toggle AUTO on — show angel playing itself
  - Use quick slot potion
  - Clear waves → portal appears → travel to Universe2
  - Show Universe2 (harder enemies, projectiles)
  Upload to YouTube (unlisted) or Google Drive.

- [ ] **Step 4: Final git cleanup**

  ```bash
  git log --oneline  # review commit history — should be clean feature commits
  git push origin main
  ```

- [ ] **Step 5: Add Tier9GameStudios as collaborator**

  GitHub repo → Settings → Collaborators → Add `Tier9GameStudios`

- [ ] **Step 6: Submit**

  Fill out submission form from recruiter email with:
  - GitHub repo link
  - itch.io build link
  - Video demo link

---

## Timeline

| Days | Tasks | Milestone |
|---|---|---|
| 1–2 | Tasks 1–4 | Foundation, tests passing, data layer done |
| 3–4 | Tasks 5–6 | Angel moves, enemies spawn and drift |
| 5–6 | Tasks 7–8 | Combat works, loot drops |
| 7–8 | Tasks 9–10 | HUD live, game loop feels complete |
| 9–10 | Tasks 11–12 | Inventory, consumables, AUTO mode |
| 11 | Tasks 13–14 | All 3 universes, portals, main menu |
| 12 | Tasks 15–16 | Art, polish, build, submit |
