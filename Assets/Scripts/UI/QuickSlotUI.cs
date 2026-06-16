using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuickSlotUI : MonoBehaviour
{
    [SerializeField] ConsumableDefinition hpPotion;

    [SerializeField] Button hpButton;
    [SerializeField] Button mpButton;
    [SerializeField] Button boostButton;

    [SerializeField] TextMeshProUGUI hpCount;
    [SerializeField] TextMeshProUGUI mpCount;
    [SerializeField] TextMeshProUGUI boostCount;

    [SerializeField] Sprite silverHudIcon;
    [SerializeField] Sprite redHudIcon;

    public ConsumableDefinition HpPotion => hpPotion;

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Start()
    {
        EnsureHudIcons();
        SetupResourceSlots();
        WireButtons();
        LayoutQuickSlots();
        BindInventory();
    }

    void EnsureHudIcons()
    {
        if (silverHudIcon == null)
            silverHudIcon = LoadAsteroidSprite("Asteroids_1");
        if (redHudIcon == null)
            redHudIcon = LoadAsteroidSprite("Asteroids_0");
    }

    static Sprite LoadAsteroidSprite(string spriteName)
    {
        var sprites = Resources.LoadAll<Sprite>("Asteroids");
        foreach (var sprite in sprites)
        {
            if (sprite.name == spriteName)
                return sprite;
        }
#if UNITY_EDITOR
        var assets = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LootItems/Asteroids.png");
        foreach (var asset in assets)
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
                return sprite;
        }
#endif
        return null;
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
            mpButton.interactable = false;
        }
        if (boostButton != null)
        {
            boostButton.onClick.RemoveAllListeners();
            boostButton.interactable = false;
        }
    }

    void SetupResourceSlots()
    {
        ApplyResourceHudIcon(mpButton, silverHudIcon);
        ApplyResourceHudIcon(boostButton, redHudIcon);
    }

    void ApplyResourceHudIcon(Button button, Sprite icon)
    {
        if (button == null || icon == null) return;

        var emoji = button.transform.Find("EmojiText");
        if (emoji != null)
            emoji.gameObject.SetActive(false);

        var iconTransform = button.transform.Find("SlotIcon");
        if (iconTransform == null)
        {
            var go = new GameObject("SlotIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(button.transform, false);
            iconTransform = go.transform;
            var rt = (RectTransform)iconTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(34f, 34f);
        }

        var image = iconTransform.GetComponent<Image>();
        image.sprite = icon;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.color = Color.white;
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
        UpdateResourceSlot(ResourceKind.Silver, mpButton, mpCount);
        UpdateResourceSlot(ResourceKind.Red, boostButton, boostCount);
    }

    void UpdateSlot(ConsumableDefinition def, Button btn, TextMeshProUGUI label)
    {
        if (def == null) return;
        int count = InventoryManager.Instance.GetConsumableCount(def);
        label.text = "x" + count;
        btn.interactable = count > 0;
    }

    void UpdateResourceSlot(ResourceKind kind, Button btn, TextMeshProUGUI label)
    {
        if (InventoryManager.Instance == null) return;
        if (label != null)
            label.text = "x" + InventoryManager.Instance.GetResourceCount(kind);
        if (btn != null)
            btn.interactable = false;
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
