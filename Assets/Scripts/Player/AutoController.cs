using UnityEngine;

public class AutoController : MonoBehaviour
{
    public static AutoController Instance { get; private set; }

    [SerializeField] GamerController gamerController;
    [SerializeField] QuickSlotUI quickSlotUI;
    [SerializeField] ConsumableDefinition hpPotion;
    [SerializeField] ConsumableDefinition mpPotion;

    bool autoOn = false;
    [SerializeField] float autoMoveSpeed = 4f;
    [SerializeField] float dodgeSpeed = 6f;
    [SerializeField] float dodgeRadius = 2.5f;
    [SerializeField] float combatStopRange = 3.5f;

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
        if (mpPotion == null && quickSlotUI != null)
            mpPotion = quickSlotUI.MpPotion;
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
        if ((float)stats.CurrentMP / stats.MaxMP < 0.2f)
            quickSlotUI?.UsePotion(mpPotion);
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
        Transform target = FindNearestEnemy() ?? FindNearestLoot();
        if (target == null) return;

        Vector3 goal = target.position;
        if (target.GetComponent<MonsterController>() != null)
        {
            float dist = Vector2.Distance(transform.position, target.position);
            if (dist <= combatStopRange) return;
            goal = transform.position + (target.position - transform.position).normalized * (dist - combatStopRange);
        }

        gamerController.MoveTo(goal, autoMoveSpeed);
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

    Transform FindNearestLoot()
    {
        LootController nearest = null;
        float minDist = float.MaxValue;
        foreach (var lc in FindObjectsByType<LootController>())
        {
            float d = Vector2.Distance(transform.position, lc.transform.position);
            if (d < minDist) { minDist = d; nearest = lc; }
        }
        return nearest?.transform;
    }
}
