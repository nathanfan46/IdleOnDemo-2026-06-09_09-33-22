using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    static GameObject inventoryRoot;

    readonly InventoryData data = new();
    public event Action OnInventoryChanged;

    [SerializeField] ConsumableDefinition starterHpPotion;
    [SerializeField] ConsumableDefinition starterMpPotion;
    [SerializeField] ConsumableDefinition starterBoostPotion;

    void Awake()
    {
        if (inventoryRoot != null && inventoryRoot != gameObject)
        {
            Destroy(gameObject);
            return;
        }

        inventoryRoot = gameObject;
        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureStarterConsumables();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
        if (inventoryRoot == gameObject)
            inventoryRoot = null;
    }

    public static void DestroyIfExists(bool immediate = false)
    {
        if (inventoryRoot == null) return;
        if (immediate || !Application.isPlaying)
            DestroyImmediate(inventoryRoot);
        else
            Destroy(inventoryRoot);
        inventoryRoot = null;
        Instance = null;
    }

    public void ResetToStarters()
    {
        data.Clear();
        EnsureStarterConsumables();
        OnInventoryChanged?.Invoke();
    }

    void EnsureStarterConsumables()
    {
        if (starterHpPotion == null) return;
        if (GetConsumableCount(starterHpPotion) > 0) return;
        AddConsumable(starterHpPotion, 3);
    }

    public void AddResource(ResourceKind kind, int count = 1)
    {
        data.AddResource(kind, count);
        OnInventoryChanged?.Invoke();
    }

    public int GetResourceCount(ResourceKind kind) => data.GetResourceCount(kind);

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
