using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class QuickSlotUI : MonoBehaviour
{
    [SerializeField] ConsumableDefinition hpPotion;
    [SerializeField] ConsumableDefinition mpPotion;
    [SerializeField] ConsumableDefinition boostPotion;

    [SerializeField] Button hpButton;
    [SerializeField] Button mpButton;
    [SerializeField] Button boostButton;

    [SerializeField] TextMeshProUGUI hpCount;
    [SerializeField] TextMeshProUGUI mpCount;
    [SerializeField] TextMeshProUGUI boostCount;

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Start()
    {
        hpButton.onClick.AddListener(() => UsePotion(hpPotion));
        mpButton.onClick.AddListener(() => UsePotion(mpPotion));
        boostButton.onClick.AddListener(() => UsePotion(boostPotion));
        BindInventory();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) => BindInventory();

    void BindInventory()
    {
        if (InventoryManager.Instance == null) return;
        InventoryManager.Instance.OnInventoryChanged -= RefreshSlots;
        InventoryManager.Instance.OnInventoryChanged += RefreshSlots;
        RefreshSlots();
    }

    void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= RefreshSlots;
    }

    void RefreshSlots()
    {
        UpdateSlot(hpPotion, hpButton, hpCount);
        UpdateSlot(mpPotion, mpButton, mpCount);
        UpdateSlot(boostPotion, boostButton, boostCount);
    }

    void UpdateSlot(ConsumableDefinition def, Button btn, TextMeshProUGUI label)
    {
        if (def == null) return;
        int count = InventoryManager.Instance.GetConsumableCount(def);
        label.text = "x" + count;
        btn.interactable = count > 0;
    }

    public void UsePotion(ConsumableDefinition def)
    {
        if (def == null) return;
        if (!InventoryManager.Instance.UseConsumable(def)) return;
        ApplyEffect(def);
    }

    void ApplyEffect(ConsumableDefinition def)
    {
        var stats = PlayerStats.Instance;
        switch (def.effect)
        {
            case ConsumableEffect.RestoreHP:
                stats.RestoreHP(Mathf.RoundToInt(stats.MaxHP * def.value));
                break;
            case ConsumableEffect.RestoreMP:
                stats.RestoreMP(Mathf.RoundToInt(stats.MaxMP * def.value));
                break;
            case ConsumableEffect.BoostATK:
                StartCoroutine(TemporaryATKBoost(def.value, def.duration));
                break;
        }
    }

    System.Collections.IEnumerator TemporaryATKBoost(float pct, float duration)
    {
        Debug.Log($"ATK boost +{pct * 100}% for {duration}s");
        yield return new WaitForSeconds(duration);
    }
}
