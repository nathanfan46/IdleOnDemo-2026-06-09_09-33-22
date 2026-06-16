using UnityEngine;

public enum ResourceKind { Silver, Red }
public enum LootType { Equipment, Consumable, XPOrb, Resource }

public class LootController : MonoBehaviour
{
    [Header("Resource shard prefab")]
    [SerializeField] bool isResourceShardPrefab;
    [SerializeField] ResourceKind shardKind;

    LootType lootType;
    ItemDefinition itemDef;
    ConsumableDefinition consumableDef;
    ResourceKind resourceKind;
    int xpValue;

    Vector2 driftDirection;
    float driftSpeed = 1f;
    float lifetime = 10f;
    float pickupReadyTime;

    bool collected;

    public bool IsResourceLoot => lootType == LootType.Resource;
    public bool IsReadyForPickup =>
        !collected && (lootType != LootType.Resource || Time.time >= pickupReadyTime);

    void Awake()
    {
        if (!isResourceShardPrefab) return;
        lootType = LootType.Resource;
        resourceKind = shardKind;
        pickupReadyTime = Time.time + 1.2f;
        FitShardScaleToHpLoot();
        InitFloatingLoot();
    }

    /// <summary>Match LootItem HP potion drop: Bonuses_0 (24px @ 32 PPU, prefab scale 0.65).</summary>
    void FitShardScaleToHpLoot()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        const float hpLootPrefabScale = 0.65f;
        const float hpColliderRadius = 0.35f;
        const float hpWorldSize = (24f / 32f) * hpLootPrefabScale;

        float spriteWorld = Mathf.Max(sr.sprite.bounds.size.x, sr.sprite.bounds.size.y);
        if (spriteWorld <= 0.001f) return;

        float scale = hpWorldSize / spriteWorld;
        transform.localScale = Vector3.one * scale;

        var col = GetComponent<CircleCollider2D>();
        if (col != null)
            col.radius = (hpColliderRadius * hpLootPrefabScale) / scale;
    }

    public void Init(LootEntry entry)
    {
        lootType = entry.item != null ? LootType.Equipment : LootType.Consumable;
        itemDef = entry.item;
        consumableDef = entry.consumable;
        InitFloatingLoot();
    }

    public void InitXP(int xp)
    {
        lootType = LootType.XPOrb;
        xpValue = xp;
        driftDirection = Vector2.up * 0.5f + Random.insideUnitCircle * 0.5f;
        driftSpeed = 1f;
        Destroy(gameObject, lifetime);
    }

    void InitFloatingLoot()
    {
        driftDirection = Random.insideUnitCircle.normalized;
        driftSpeed = 1f;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        driftSpeed = Mathf.Max(0.1f, driftSpeed - Time.deltaTime * 0.3f);
        transform.Translate(driftDirection * driftSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCollect(other);

    void OnTriggerStay2D(Collider2D other) => TryCollect(other);

    void TryCollect(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;
        if (lootType == LootType.Resource && Time.time < pickupReadyTime) return;
        Collect();
    }

    void Collect()
    {
        if (collected) return;
        collected = true;
        switch (lootType)
        {
            case LootType.Equipment:
                InventoryManager.Instance.AddEquipment(itemDef);
                break;
            case LootType.Consumable:
                InventoryManager.Instance.AddConsumable(consumableDef, 1);
                break;
            case LootType.XPOrb:
                PlayerStats.Instance.GainXP(xpValue);
                break;
            case LootType.Resource:
                InventoryManager.Instance.AddResource(resourceKind, 1);
                break;
        }
        Destroy(gameObject);
    }
}
