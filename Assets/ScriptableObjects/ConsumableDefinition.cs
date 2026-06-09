using UnityEngine;

public enum ConsumableEffect { RestoreHP, RestoreMP, BoostATK }

[CreateAssetMenu(fileName = "NewConsumable", menuName = "IdleOn/Consumable")]
public class ConsumableDefinition : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ConsumableEffect effect;
    [Range(0f, 1f)] public float value;
    public float duration;
}
