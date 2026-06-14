using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    readonly InventoryData data = new();
    public event Action OnInventoryChanged;

    [SerializeField] ConsumableDefinition starterHpPotion;
    [SerializeField] ConsumableDefinition starterMpPotion;
    [SerializeField] ConsumableDefinition starterBoostPotion;

    void Awake() { Instance = this; }

    void Start()
    {
        if (starterHpPotion == null) return;
        if (GetConsumableCount(starterHpPotion) > 0) return;
        AddConsumable(starterHpPotion, 3);
        if (starterMpPotion != null) AddConsumable(starterMpPotion, 2);
        if (starterBoostPotion != null) AddConsumable(starterBoostPotion, 1);
    }

    public void AddConsumable(ConsumableDefinition def, int count)
    {
        data.AddConsumable(def.name, count);
        OnInventoryChanged?.Invoke();
    }

    public bool UseConsumable(ConsumableDefinition def)
    {
        bool used = data.UseConsumable(def.name);
        if (used) OnInventoryChanged?.Invoke();
        return used;
    }

    public int GetConsumableCount(ConsumableDefinition def) => data.GetConsumableCount(def.name);

    public void AddEquipment(ItemDefinition item)
    {
        data.AddEquipment(item.name);
        OnInventoryChanged?.Invoke();
    }

    public void EquipItem(ItemDefinition item, string slot)
    {
        data.EquipItem(item.name, slot);
        OnInventoryChanged?.Invoke();
    }

    public string GetEquipped(string slot) => data.GetEquipped(slot);
}
