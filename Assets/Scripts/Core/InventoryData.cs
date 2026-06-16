using System.Collections.Generic;

public class InventoryData
{
    readonly Dictionary<string, int> consumables = new();
    readonly List<string> equipment = new();
    readonly Dictionary<string, string> equipped = new();
    int silverCount;
    int redCount;

    public void AddConsumable(string id, int count)
    {
        consumables.TryGetValue(id, out int current);
        consumables[id] = current + count;
    }

    public int GetConsumableCount(string id)
    {
        consumables.TryGetValue(id, out int count);
        return count;
    }

    public bool UseConsumable(string id)
    {
        if (!consumables.TryGetValue(id, out int count) || count <= 0) return false;
        consumables[id] = count - 1;
        return true;
    }

    public void AddEquipment(string itemId)
    {
        if (!equipment.Contains(itemId)) equipment.Add(itemId);
    }

    public bool HasEquipment(string itemId) => equipment.Contains(itemId);

    public void EquipItem(string itemId, string slot)
    {
        equipped[slot] = itemId;
    }

    public string GetEquipped(string slot)
    {
        equipped.TryGetValue(slot, out string itemId);
        return itemId;
    }

    public void AddResource(ResourceKind kind, int count)
    {
        if (kind == ResourceKind.Silver)
            silverCount += count;
        else
            redCount += count;
    }

    public int GetResourceCount(ResourceKind kind) =>
        kind == ResourceKind.Silver ? silverCount : redCount;

    public void Clear()
    {
        consumables.Clear();
        equipment.Clear();
        equipped.Clear();
        silverCount = 0;
        redCount = 0;
    }
}
