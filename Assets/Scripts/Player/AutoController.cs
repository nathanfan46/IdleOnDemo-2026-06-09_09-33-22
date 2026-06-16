using UnityEngine;

public class AutoController : MonoBehaviour
{
    public static AutoController Instance { get; private set; }

    [SerializeField] GamerController gamerController;
    [SerializeField] QuickSlotUI quickSlotUI;
    [SerializeField] ConsumableDefinition hpPotion;

    bool autoOn = false;
    [SerializeField] float autoMoveSpeed = 4f;
    [SerializeField] float dodgeSpeed = 6f;
    [SerializeField] float dodgeRadius = 2.5f;
    [SerializeField] float combatStopRange = 3.5f;
    [SerializeField] float combatLootPriorityRange = 8f;
    [SerializeField] float resourceLootPriorityRange = 6f;

    public bool IsAutoOn => autoOn;

    void Awake()
    {
        Instance = this;
        ResolveReferences();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void ResolveReferences()
    {
        if (gamerController == null)
            gamerController = GetComponent<GamerController>();
        if (quickSlotUI == null)
            quickSlotUI = FindAnyObjectByType<QuickSlotUI>();
        if (hpPotion == null && quickSlotUI != null)
            hpPotion = quickSlotUI.HpPotion;
    }

    public void SetAutoMode(bool on) { autoOn = on; }

    void Update()
    {
        if (!autoOn) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;
        AutoHeal();

        if (WaveManager.Instance != null && WaveManager.Instance.PortalIsOpen)
        {
            AutoMoveToPortal();
            return;
        }

        if (TryDodge()) return;
        AutoMove();
    }

    void AutoMoveToPortal()
    {
        Transform portal = WaveManager.Instance.PortalTransform;
        if (portal == null || gamerController == null) return;
        gamerController.MoveTo(portal.position, autoMoveSpeed);
    }

    void AutoHeal()
    {
        if (!autoOn) return;

        ResolveReferences();
        var stats = PlayerStats.Instance;
        if (stats == null) return;

        if ((float)stats.CurrentHP / stats.MaxHP < 0.3f)
            quickSlotUI?.UsePotion(hpPotion);
    }

    bool TryDodge()
    {
        Vector2 fleeFrom = Vector2.zero;
        bool threat = false;

        foreach (var proj in FindObjectsByType<ProjectileController>())
        {
            if (!proj.IsEnemyProjectile) continue;
            float d = Vector2.Distance(transform.position, proj.transform.position);
            if (d > dodgeRadius) continue;
            fleeFrom += ((Vector2)transform.position - (Vector2)proj.transform.position).normalized;
            threat = true;
        }

        foreach (var mc in FindObjectsByType<MonsterController>())
        {
            float d = Vector2.Distance(transform.position, mc.transform.position);
            if (d > dodgeRadius) continue;
            fleeFrom += ((Vector2)transform.position - (Vector2)mc.transform.position).normalized;
            threat = true;
        }

        if (!threat) return false;

        if (fleeFrom.sqrMagnitude < 0.01f)
            fleeFrom = Random.insideUnitCircle.normalized;
        else
            fleeFrom.Normalize();

        Vector3 dodgeTarget = transform.position + (Vector3)(fleeFrom * dodgeRadius);
        if (gamerController != null)
            dodgeTarget = gamerController.ClampToPlayArea(dodgeTarget);
        gamerController.MoveTo(dodgeTarget, dodgeSpeed);
        return true;
    }

    void AutoMove()
    {
        if (TryMoveToIfWithinRange(FindNearestCombatLoot(), combatLootPriorityRange)) return;
        if (TryMoveToIfWithinRange(FindNearestResourceLoot(onlyReady: true), resourceLootPriorityRange)) return;

        Transform enemy = FindNearestEnemy();
        if (enemy != null)
        {
            float dist = Vector2.Distance(transform.position, enemy.position);
            if (dist <= combatStopRange) return;

            Vector3 enemyGoal = transform.position +
                (enemy.position - transform.position).normalized * (dist - combatStopRange);
            MoveTo(enemyGoal, autoMoveSpeed);
            return;
        }

        Transform nearestTarget = FindNearestTransform(
            transform.position,
            FindNearestCombatLoot()?.transform,
            FindNearestResourceLoot(onlyReady: true)?.transform,
            FindNearestMineableAsteroid());
        if (nearestTarget != null)
            MoveTo(nearestTarget.position, autoMoveSpeed);
    }

    bool TryMoveToIfWithinRange(LootController loot, float range)
    {
        if (loot == null) return false;
        if (Vector2.Distance(transform.position, loot.transform.position) > range) return false;
        MoveTo(loot.transform.position, autoMoveSpeed);
        return true;
    }

    static Transform FindNearestTransform(Vector3 from, params Transform[] candidates)
    {
        Transform best = null;
        float minDist = float.MaxValue;
        foreach (var candidate in candidates)
        {
            if (candidate == null) continue;
            float d = Vector2.Distance(from, candidate.position);
            if (d < minDist) { minDist = d; best = candidate; }
        }
        return best;
    }

    void MoveTo(Vector3 goal, float speed)
    {
        if (gamerController == null) return;
        gamerController.MoveTo(goal, speed);
    }

    Transform FindNearestEnemy()
    {
        MonsterController nearest = null;
        float minDist = float.MaxValue;
        foreach (var mc in FindObjectsByType<MonsterController>())
        {
            float d = Vector2.Distance(transform.position, mc.transform.position);
            if (d < minDist) { minDist = d; nearest = mc; }
        }
        return nearest?.transform;
    }

    LootController FindNearestResourceLoot(bool onlyReady)
    {
        LootController nearest = null;
        float minDist = float.MaxValue;
        foreach (var lc in FindObjectsByType<LootController>())
        {
            if (!lc.IsResourceLoot) continue;
            if (onlyReady && !lc.IsReadyForPickup) continue;
            float d = Vector2.Distance(transform.position, lc.transform.position);
            if (d < minDist) { minDist = d; nearest = lc; }
        }
        return nearest;
    }

    LootController FindNearestCombatLoot()
    {
        LootController nearest = null;
        float minDist = float.MaxValue;
        foreach (var lc in FindObjectsByType<LootController>())
        {
            if (lc.IsResourceLoot) continue;
            float d = Vector2.Distance(transform.position, lc.transform.position);
            if (d < minDist) { minDist = d; nearest = lc; }
        }
        return nearest;
    }

    Transform FindNearestMineableAsteroid()
    {
        AsteroidNode nearest = null;
        float minDist = float.MaxValue;
        foreach (var node in FindObjectsByType<AsteroidNode>())
        {
            if (!node.IsMineable) continue;
            float d = Vector2.Distance(transform.position, node.transform.position);
            if (d < minDist) { minDist = d; nearest = node; }
        }
        return nearest?.transform;
    }
}
