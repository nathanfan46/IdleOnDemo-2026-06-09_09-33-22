using NUnit.Framework;

public class InventoryDataTests
{
    [Test]
    public void AddConsumable_IncreasesCount()
    {
        var inv = new InventoryData();
        inv.AddConsumable("hp_potion", 3);
        Assert.AreEqual(3, inv.GetConsumableCount("hp_potion"));
    }

    [Test]
    public void AddConsumable_Twice_Stacks()
    {
        var inv = new InventoryData();
        inv.AddConsumable("hp_potion", 2);
        inv.AddConsumable("hp_potion", 3);
        Assert.AreEqual(5, inv.GetConsumableCount("hp_potion"));
    }

    [Test]
    public void UseConsumable_DecreasesCount()
    {
        var inv = new InventoryData();
        inv.AddConsumable("hp_potion", 3);
        bool used = inv.UseConsumable("hp_potion");
        Assert.IsTrue(used);
        Assert.AreEqual(2, inv.GetConsumableCount("hp_potion"));
    }

    [Test]
    public void UseConsumable_WhenEmpty_ReturnsFalse()
    {
        var inv = new InventoryData();
        bool used = inv.UseConsumable("hp_potion");
        Assert.IsFalse(used);
    }

    [Test]
    public void AddEquipment_StoresItem()
    {
        var inv = new InventoryData();
        inv.AddEquipment("sword_01");
        Assert.IsTrue(inv.HasEquipment("sword_01"));
    }

    [Test]
    public void EquipItem_SetsEquippedSlot()
    {
        var inv = new InventoryData();
        inv.AddEquipment("sword_01");
        inv.EquipItem("sword_01", "weapon");
        Assert.AreEqual("sword_01", inv.GetEquipped("weapon"));
    }

    [Test]
    public void EquipItem_ReplacesExisting()
    {
        var inv = new InventoryData();
        inv.AddEquipment("sword_01");
        inv.AddEquipment("sword_02");
        inv.EquipItem("sword_01", "weapon");
        inv.EquipItem("sword_02", "weapon");
        Assert.AreEqual("sword_02", inv.GetEquipped("weapon"));
    }
}
