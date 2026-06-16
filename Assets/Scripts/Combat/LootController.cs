using UnityEngine;

public enum LootType { Equipment, Consumable, XPOrb }

public class LootController : MonoBehaviour
{
    LootType lootType;
    ItemDefinition itemDef;
    ConsumableDefinition consumableDef;
    int xpValue;

    Vector2 driftDirection;
    float driftSpeed = 1f;
    float lifetime = 10f;

    public void Init(LootEntry entry)
    {
        lootType = entry.item != null ? LootType.Equipment : LootType.Consumable;
        itemDef = entry.item;
        consumableDef = entry.consumable;
        driftDirection = Random.insideUnitCircle.normalized;
        Destroy(gameObject, lifetime);
    }

    public void InitXP(int xp)
    {
        lootType = LootType.XPOrb;
        xpValue = xp;
        driftDirection = Vector2.up * 0.5f + Random.insideUnitCircle * 0.5f;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        driftSpeed = Mathf.Max(0.1f, driftSpeed - Time.deltaTime * 0.3f);
        transform.Translate(driftDirection * driftSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        Collect();
    }

    void Collect()
    {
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
        }
        Destroy(gameObject);
    }
}
