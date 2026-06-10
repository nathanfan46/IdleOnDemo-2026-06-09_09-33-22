using UnityEngine;

public class MonsterController : MonoBehaviour
{
    MonsterDefinition def;
    float currentHp;
    float attackTimer;
    Transform player;

    public void Init(MonsterDefinition definition, float statMultiplier)
    {
        def = definition;
        currentHp = def.baseHp * statMultiplier;
        player = PlayerStats.Instance.transform;
        if (def.sprite != null)
            GetComponent<SpriteRenderer>().sprite = def.sprite;
    }

    void Update()
    {
        if (GameManager.Instance.IsGamePaused || player == null) return;
        DriftTowardPlayer();
        TryAttack();
    }

    void DriftTowardPlayer()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            def.moveSpeed * Time.deltaTime);
    }

    void TryAttack()
    {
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
        if (def.lootTable != null)
        {
            foreach (var entry in def.lootTable)
            {
                if (Random.value <= entry.dropChance)
                    WaveManager.Instance.SpawnLoot(transform.position, entry);
            }
        }
        WaveManager.Instance.SpawnXPOrb(transform.position, def.xpReward);
    }
}
