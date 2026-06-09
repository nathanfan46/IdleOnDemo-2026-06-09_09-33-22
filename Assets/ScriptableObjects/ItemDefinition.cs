using UnityEngine;

public enum ItemType { Weapon, Armor }
public enum ItemRarity { Common, Uncommon, Rare }

[CreateAssetMenu(fileName = "NewItem", menuName = "IdleOn/Item")]
public class ItemDefinition : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ItemType itemType;
    public ItemRarity rarity;
    public int atkBonus;
    public int defBonus;
}
