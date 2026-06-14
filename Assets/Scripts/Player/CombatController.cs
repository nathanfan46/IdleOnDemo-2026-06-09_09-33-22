using UnityEngine;

public class CombatController : MonoBehaviour
{
    [SerializeField] GameObject playerProjectilePrefab;

    float meleeTimer;
    float projectileTimer;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;

        MonsterController nearest = FindNearestMonster(CombatFormulas.ProjectileRange);
        if (nearest == null) return;

        float dist = Vector2.Distance(transform.position, nearest.transform.position);
        float dt = Time.deltaTime;

        meleeTimer += dt;
        if (dist <= CombatFormulas.MeleeRange && meleeTimer >= CombatFormulas.MeleeCooldown)
        {
            meleeTimer = 0f;
            PerformMelee(nearest);
        }

        if (playerProjectilePrefab != null)
        {
            projectileTimer += dt;
            if (projectileTimer >= CombatFormulas.ProjectileCooldown)
            {
                projectileTimer = 0f;
                FireProjectile(nearest.transform.position);
            }
        }
    }

    MonsterController FindNearestMonster(float maxRange)
    {
        MonsterController nearest = null;
        float minDist = float.MaxValue;
        foreach (var mc in FindObjectsByType<MonsterController>(FindObjectsSortMode.None))
        {
            float dist = Vector2.Distance(transform.position, mc.transform.position);
            if (dist <= maxRange && dist < minDist)
            {
                minDist = dist;
                nearest = mc;
            }
        }
        return nearest;
    }

    void PerformMelee(MonsterController target)
    {
        var stats = PlayerStats.Instance;
        if (stats == null || target == null) return;

        int damage = CombatFormulas.CalcPlayerMeleeDamage(
            stats.Level,
            stats.TotalATK,
            target.MaxHp,
            target.Defense);
        target.TakeDamage(damage);
    }

    void FireProjectile(Vector3 targetPos)
    {
        var stats = PlayerStats.Instance;
        if (stats == null) return;

        GameObject proj = Instantiate(playerProjectilePrefab, transform.position, Quaternion.identity);
        proj.GetComponent<ProjectileController>().InitPlayer(transform.position, targetPos, stats.TotalATK);
    }
}
