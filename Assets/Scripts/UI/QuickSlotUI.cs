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

    public ConsumableDefinition HpPotion => hpPotion;
    public ConsumableDefinition MpPotion => mpPotion;

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Start()
    {
        WireButtons();
        LayoutQuickSlots();
        BindInventory();
    }

    void LayoutQuickSlots()
    {
        UIThemeApplier.LayoutQuickSlotButton(hpButton != null ? hpButton.transform : null);
        UIThemeApplier.LayoutQuickSlotButton(mpButton != null ? mpButton.transform : null);
        UIThemeApplier.LayoutQuickSlotButton(boostButton != null ? boostButton.transform : null);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerStats.ReconcileInstance();
        WireButtons();
        BindInventory();
    }

    void WireButtons()
    {
        if (hpButton != null)
        {
            hpButton.onClick.RemoveAllListeners();
            hpButton.onClick.AddListener(() => UsePotion(hpPotion));
        }
        if (mpButton != null)
        {
            mpButton.onClick.RemoveAllListeners();
            mpButton.onClick.AddListener(() => UsePotion(mpPotion));
        }
        if (boostButton != null)
        {
            boostButton.onClick.RemoveAllListeners();
            boostButton.onClick.AddListener(() => UsePotion(boostPotion));
        }
    }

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
        if (InventoryManager.Instance == null) return;
        if (InventoryManager.Instance.GetConsumableCount(def) <= 0) return;

        PlayerStats.ReconcileInstance();
        var stats = PlayerStats.Instance;
        if (stats == null) return;

        if (!TryApplyEffect(stats, def)) return;
        if (!InventoryManager.Instance.UseConsumable(def)) return;

        if (def.effect == ConsumableEffect.BoostATK)
            StartCoroutine(TemporaryATKBoost(def.value, def.duration));

        HUDController.Instance?.RefreshHUDNow();
        RefreshSlots();
    }

    bool TryApplyEffect(PlayerStats stats, ConsumableDefinition def)
    {
        switch (def.effect)
        {
            case ConsumableEffect.RestoreHP:
                stats.RestoreHP(Mathf.Max(1, Mathf.RoundToInt(stats.MaxHP * def.value)));
                return true;
            case ConsumableEffect.RestoreMP:
                stats.RestoreMP(Mathf.Max(1, Mathf.RoundToInt(stats.MaxMP * def.value)));
                return true;
            case ConsumableEffect.BoostATK:
                return true;
            default:
                return false;
        }
    }

    System.Collections.IEnumerator TemporaryATKBoost(float pct, float duration)
    {
        Debug.Log($"ATK boost +{pct * 100}% for {duration}s");
        yield return new WaitForSeconds(duration);
    }
}
