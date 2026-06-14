using UnityEngine;

[System.Serializable]
public class LootEntry
{
    public ItemDefinition item;
    public ConsumableDefinition consumable;
    [Range(0f, 1f)] public float dropChance;
}

[CreateAssetMenu(fileName = "NewMonster", menuName = "IdleOn/Monster")]
public class MonsterDefinition : ScriptableObject
{
    public string monsterName;
    public Sprite sprite;
    public float baseHp;
    public float baseAtk;
    public int baseDef;
    public float moveSpeed;
    public float attackRange;
    public float attackRate;
    public bool shootsProjectiles;
    public bool isBoss;
    [Min(1)] public int projectileBurstCount = 1;
    public float projectileSpreadDegrees = 15f;
    public int xpReward;
    public LootEntry[] lootTable;
}
