using UnityEngine;

public class MonsterController : MonoBehaviour
{
    MonsterDefinition def;
    float currentHp;
    float attackTimer;
    Transform player;
    bool shootsProjectiles;

    public float MaxHp { get; private set; }
    public int Defense => def != null ? def.baseDef : 0;
    public bool IsBoss => def != null && def.isBoss;

    public Vector2 HitCenter
    {
        get
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                return sr.bounds.center;
            return transform.position;
        }
    }

    public float HitRadius
    {
        get
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Vector3 extents = sr.bounds.extents;
                return Mathf.Max(extents.x, extents.y) * 0.82f;
            }

            var col = GetComponent<CircleCollider2D>();
            if (col == null) return 0.4f;
            float s = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
            return col.radius * s;
        }
    }

    public void Init(MonsterDefinition definition, float statMultiplier)
    {
        def = definition;
        MaxHp = def.baseHp * statMultiplier;
        currentHp = MaxHp;
        if (PlayerStats.Instance != null)
            player = PlayerStats.Instance.transform;
        int universe = GameManager.GetCurrentUniverse();
        shootsProjectiles = def.shootsProjectiles || universe >= 2;
        if (def.sprite != null)
            GetComponent<SpriteRenderer>().sprite = def.sprite;

        if (def.isBoss)
            transform.localScale = Vector3.one * 3.5f;

        FitColliderToSprite();
    }

    void FitColliderToSprite()
    {
        var sr = GetComponent<SpriteRenderer>();
        var col = GetComponent<CircleCollider2D>();
        if (sr == null || sr.sprite == null || col == null) return;

        Bounds bounds = sr.bounds;
        Vector3 localCenter = transform.InverseTransformPoint(bounds.center);
        col.offset = new Vector2(localCenter.x, localCenter.y);
        col.radius = Mathf.Max(bounds.extents.x, bounds.extents.y) * 0.82f / Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
    }

    void Update()
    {
        if (player == null || def == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;
        DriftTowardPlayer();
        TryAttack();
    }

    void DriftTowardPlayer()
    {
        float speed = def.isBoss ? def.moveSpeed * 0.6f : def.moveSpeed;
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime);
    }

    void TryAttack()
    {
        float attackRange = shootsProjectiles ? Mathf.Max(def.attackRange, 4f) : def.attackRange;
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist > attackRange) return;

        attackTimer += Time.deltaTime;
        if (attackTimer < 1f / def.attackRate) return;
        attackTimer = 0f;

        var stats = PlayerStats.Instance;
        int playerDef = stats != null ? stats.TotalDEF : 0;
        int universe = GameManager.GetCurrentUniverse();

        if (shootsProjectiles)
            FireProjectiles(playerDef, universe);
        else
            stats?.TakeDamage(CombatFormulas.CalcEnemyDamage(def.baseAtk, universe, playerDef));
    }

    void FireProjectiles(int playerDef, int universe)
    {
        int count = Mathf.Max(1, def.projectileBurstCount);
        float spread = def.projectileSpreadDegrees;
        Vector3 from = transform.position;
        Vector3 to = player.position;

        if (count == 1)
        {
            SpawnEnemyProjectile(from, to, playerDef, universe);
            return;
        }

        float baseAngle = Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
        float step = count > 1 ? spread / (count - 1) : 0f;
        float start = baseAngle - spread * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float angle = start + step * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            Vector3 target = from + dir * 10f;
            SpawnEnemyProjectile(from, target, playerDef, universe);
        }
    }

    void SpawnEnemyProjectile(Vector3 from, Vector3 to, int playerDef, int universe)
    {
        float dmg = CombatFormulas.CalcEnemyDamage(def.baseAtk, universe, playerDef);
        WaveManager.Instance.SpawnEnemyProjectile(from, to, dmg);
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        if (currentHp <= 0) Die();
    }

    void Die()
    {
        DropLoot();
        WaveManager.Instance.OnMonsterDied(this);
        Destroy(gameObject);
    }

    void DropLoot()
    {
        if (def.lootTable != null && def.lootTable.Length > 0)
        {
            foreach (var entry in def.lootTable)
            {
                if (Random.value <= entry.dropChance)
                    WaveManager.Instance.SpawnLoot(transform.position, entry);
            }
        }
        else
        {
            TryDropDefaultHpPotion();
        }
        WaveManager.Instance.SpawnXPOrb(transform.position, def.xpReward);
    }

    void TryDropDefaultHpPotion()
    {
        var potion = WaveManager.Instance.DefaultHpPotion;
        if (potion == null) return;
        float chance = def.isBoss ? 1f : 0.28f;
        if (Random.value > chance) return;
        WaveManager.Instance.SpawnLoot(transform.position, new LootEntry
        {
            consumable = potion,
            dropChance = 1f
        });
    }
}
