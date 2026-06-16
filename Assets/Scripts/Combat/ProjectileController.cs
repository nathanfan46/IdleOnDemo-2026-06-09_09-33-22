using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    const float HitSlop = 0.04f;
    const float PlayerCoreRadius = 0.08f;
    const float EnemyCoreRadius = 0.06f;

    float atkOrDamage;
    Vector2 direction;
    float speed = 8f;
    bool isEnemyProjectile;
    Vector2 previousPosition;
    float worldHitRadius;

    public bool IsEnemyProjectile => isEnemyProjectile;

    public void InitPlayer(Vector3 from, Vector3 to, int totalAtk)
    {
        atkOrDamage = totalAtk;
        direction = ((Vector2)to - (Vector2)from).normalized;
        isEnemyProjectile = false;
        previousPosition = from;
        worldHitRadius = PlayerCoreRadius;
        Destroy(gameObject, 3f);
    }

    public void InitEnemy(Vector3 from, Vector3 to, float damage)
    {
        atkOrDamage = damage;
        direction = ((Vector2)to - (Vector2)from).normalized;
        speed = 4f;
        isEnemyProjectile = true;
        previousPosition = from;
        worldHitRadius = EnemyCoreRadius;
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        Vector2 from = previousPosition;
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        Vector2 to = transform.position;

        if (!isEnemyProjectile)
            TryHitMonsterAlongPath(from, to);

        previousPosition = to;
    }

    void TryHitMonsterAlongPath(Vector2 from, Vector2 to)
    {
        float travel = Vector2.Distance(from, to);
        int steps = Mathf.Max(1, Mathf.CeilToInt(travel / 0.06f));

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 sample = Vector2.Lerp(from, to, t);
            if (TryHitMonsterAt(sample))
                return;
        }
    }

    bool TryHitMonsterAt(Vector2 point)
    {
        foreach (var mc in FindObjectsByType<MonsterController>())
        {
            float combinedRadius = mc.HitRadius + worldHitRadius + HitSlop;
            if (Vector2.Distance(point, mc.HitCenter) > combinedRadius)
                continue;

            int dmg = CombatFormulas.CalcPlayerProjectileDamage(Mathf.RoundToInt(atkOrDamage), mc.Defense);
            mc.TakeDamage(dmg);
            Destroy(gameObject);
            return true;
        }
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isEnemyProjectile && other.CompareTag("Player"))
        {
            PlayerStats.Instance.TakeDamage(Mathf.RoundToInt(atkOrDamage));
            Destroy(gameObject);
            return;
        }

        if (!isEnemyProjectile && other.CompareTag("Monster"))
        {
            var mc = other.GetComponent<MonsterController>();
            if (mc == null) return;
            int dmg = CombatFormulas.CalcPlayerProjectileDamage(Mathf.RoundToInt(atkOrDamage), mc.Defense);
            mc.TakeDamage(dmg);
            Destroy(gameObject);
        }
    }
}
