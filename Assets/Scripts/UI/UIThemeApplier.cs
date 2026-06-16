using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(-50)]
[ExecuteAlways]
public class UIThemeApplier : MonoBehaviour
{
    [Header("hud.png — icons (bar labels + quickslot icons)")]
    [SerializeField] Sprite hpIcon;
    [SerializeField] Sprite xpIcon;
    [SerializeField] Sprite mpIcon;

    [Header("hud.png — bars")]
    [SerializeField] Sprite barFrame;       // hud_6_1 — slider background track
    [SerializeField] Sprite barFill;        // hud_6_2 — slider fill tinted per stat
    [SerializeField] Sprite dockBackground; // hud_10

    [Header("Bar labels")]
    [SerializeField] TMP_FontAsset barLabelFont;

    [Header("ui_elements.png — buttons & panels")]
    [SerializeField] Sprite autoButtonSprite;  // ui_elements_96
    [SerializeField] Sprite textBarSprite;     // ui_elements_96
    [SerializeField] Sprite titleBarSprite;    // ui_elements_70
    [SerializeField] Sprite panelSprite;
    [SerializeField] Sprite afkCollectionPanelSprite; // ui_elements_70

    [Header("inventory.png — quick slot (fallback)")]
    [SerializeField] Sprite slotButtonBase;

    [Header("Bonuses.png — potion icons (kept for reference)")]
    [SerializeField] Sprite hpPotionIcon;
    [SerializeField] Sprite mpPotionIcon;
    [SerializeField] Sprite boostPotionIcon;

    [Header("Bar fill tints")]
    [SerializeField] Color hpFillTint = new Color(0.2f, 0.85f, 0.2f);
    [SerializeField] Color mpFillTint = new Color(0.35f, 0.65f, 1f);
    [SerializeField] Color xpFillTint = new Color(1f, 0.85f, 0.1f);

    const float BarFillPadLeft = 5f;
    const float BarFillPadRight = 15f;
    const float BarFillPadV = 0f;
    const float SlotIconSize = 34f;
    const float TextBarHeight = 44f;
    const float TitleBarHeight = 88f;
    const float TextBarWidthPad = 56f;
    const float TextBarLabelPadH = 20f;
    const float TextBarLabelPadV = 0f;

    // BottomDock — label column + HP / MP / XP bars stacked flush
    const float DockBarLabelLeft = 0.37f;
    const float DockBarLabelRight = 0.41f;
    const float DockBarLeft = 0.41f;
    const float DockBarRight = 0.94f;
    const float DockBarHeight = 0.16f;
    const float DockBarStackBottom = 0.36f;

    // BottomDock — left stats column (level + atk/def)
    const float StatsColumnLeft = 0.05f;
    const float StatsColumnRight = 0.36f;
    const float StatsPadLeft = 12f;
    const float StatsPadTop = 10f;
    const float StatsPadRight = 6f;
    const float StatsPadBottom = 6f;
    const float LevelRowYMin = 0.76f;
    const float LevelRowYMax = 0.90f;
    const float StatsRowYMin = 0.44f;
    const float StatsRowYMax = 0.72f;

    static readonly Color TrackColor = new Color(0.06f, 0.04f, 0.02f, 0.75f);
    static readonly Color TitleTextColor = new Color(0.36f, 0.22f, 0.08f);
    static readonly Color ButtonTextColor = Color.white;

    bool themeQueued;

    void Awake()
    {
        ApplyDockLayouts();
        if (Application.isPlaying)
            QueueApplyTheme();
    }

    void OnEnable()
    {
        ApplyDockLayouts();
        if (Application.isPlaying)
            QueueApplyTheme();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying) return;
        UnityEditor.EditorApplication.delayCall += ApplyDockLayoutsEditor;
    }

    void ApplyDockLayoutsEditor()
    {
        UnityEditor.EditorApplication.delayCall -= ApplyDockLayoutsEditor;
        if (this == null) return;
        ApplyDockLayouts();
    }
#endif

    void ApplyDockLayouts()
    {
        ApplyQuickSlotLayouts();
        ApplyStatsBlockLayout();
        ApplyAutoButtonLayout();
        ApplyLeaveButtonLayout();
        BottomDockButtonLayout.Apply();
        ApplyHudTextBanners();
        EnsureResultPanels();
    }

    void ApplyQuickSlotLayouts()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (!button.name.StartsWith("QuickSlot")) continue;
            LayoutQuickSlotButton(button.transform);
        }
    }

    void QueueApplyTheme()
    {
        if (!Application.isPlaying) return;
        if (themeQueued) return;
        themeQueued = true;
        StartCoroutine(ApplyThemeNextFrame());
    }

    IEnumerator ApplyThemeNextFrame()
    {
        yield return null;
        themeQueued = false;
        if (this == null || !isActiveAndEnabled) yield break;
        ApplyTheme();
    }

    public void ApplyTheme()
    {
        ApplyBottomDock();
        ApplyStackedStatBars();
        ApplyStatsBlockLayout();

        foreach (var slider in GetComponentsInChildren<Slider>(true))
            ApplyStatBar(slider);

        ApplyHudTextBanners();
        EnsureResultPanels();

        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (IsResultPanelButton(button)) continue;
            ApplyButton(button);
        }

        foreach (var image in GetComponentsInChildren<Image>(true))
            ApplyPanelImage(image);

        HUDController.Instance?.RefreshAutoButtonVisual();
    }

    void ApplyBottomDock()
    {
        if (dockBackground == null) return;

        Transform dock = transform.Find("HUDPanel/BottomDock");
        if (dock == null)
        {
            var go = GameObject.Find("BottomDock");
            if (go != null) dock = go.transform;
        }

        if (dock == null) return;

        var img = dock.GetComponent<Image>();
        if (img == null) return;

        img.sprite = dockBackground;
        img.type = Image.Type.Sliced;
        img.color = new Color(1f, 1f, 1f, 0.92f);
    }

    public void ApplyAfkCollectionPanel(Image image)
    {
        if (image == null) return;

        Sprite sprite = afkCollectionPanelSprite != null
            ? afkCollectionPanelSprite
            : titleBarSprite != null
                ? titleBarSprite
                : UiElementsRuntimeSprites.Get("ui_elements_70");
        if (sprite == null) return;

        image.sprite = sprite;
        image.type = HasSliceBorder(sprite) ? Image.Type.Sliced : Image.Type.Simple;
        image.preserveAspect = false;
        image.color = Color.white;
        image.raycastTarget = false;
    }

    public void ApplyAfkCollectButton(Button button)
    {
        if (button == null) return;

        var image = button.GetComponent<Image>();
        if (image == null) return;

        ApplyTextBarButton(button, image);
        foreach (var label in button.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.color = ButtonTextColor;
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Center;
        }
    }

    public Color AfkPanelTextColor => TitleTextColor;
    public Sprite AutoButtonSprite => autoButtonSprite;

    static bool HasSliceBorder(Sprite sprite)
    {
        Vector4 border = sprite.border;
        return border.x > 0f || border.y > 0f || border.z > 0f || border.w > 0f;
    }

    void ApplyStackedStatBars()
    {
        LayoutDockBar("HPBar", 2);
        LayoutDockBar("MPBar", 1);
        LayoutDockBar("XPBar", 0);
        LayoutDockBarLabel("HP", hpFillTint, 2);
        LayoutDockBarLabel("MP", mpFillTint, 1);
        LayoutDockBarLabel("XP", xpFillTint, 0);
    }

    void LayoutDockBar(string barName, int stackIndex)
    {
        Transform dock = transform.Find("HUDPanel/BottomDock");
        if (dock == null)
        {
            var go = GameObject.Find("BottomDock");
            if (go != null) dock = go.transform;
        }

        if (dock == null) return;

        Transform bar = dock.Find(barName);
        if (bar == null) return;

        var rt = bar as RectTransform;
        if (rt == null) return;

        float yMin = DockBarStackBottom + stackIndex * DockBarHeight;
        float yMax = yMin + DockBarHeight;
        rt.anchorMin = new Vector2(DockBarLeft, yMin);
        rt.anchorMax = new Vector2(DockBarRight, yMax);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void LayoutDockBarLabel(string text, Color color, int stackIndex)
    {
        Transform dock = transform.Find("HUDPanel/BottomDock");
        if (dock == null)
        {
            var go = GameObject.Find("BottomDock");
            if (go != null) dock = go.transform;
        }

        if (dock == null) return;

        string labelName = text + "BarLabel";
        Transform existing = dock.Find(labelName);
        RectTransform rt;
        TextMeshProUGUI tmp;

        if (existing != null)
        {
            rt = existing as RectTransform;
            tmp = existing.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            var go = new GameObject(labelName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(dock, false);
            rt = go.GetComponent<RectTransform>();
            tmp = go.GetComponent<TextMeshProUGUI>();
        }

        float yMin = DockBarStackBottom + stackIndex * DockBarHeight;
        float yMax = yMin + DockBarHeight;
        rt.anchorMin = new Vector2(DockBarLabelLeft, yMin);
        rt.anchorMax = new Vector2(DockBarLabelRight, yMax);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        if (barLabelFont != null) tmp.font = barLabelFont;
        tmp.text = text;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        tmp.fontSize = 13f;
        tmp.alignment = TextAlignmentOptions.MidlineRight;
        tmp.characterSpacing = -2f;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
    }

    void ApplyStatsBlockLayout()
    {
        Transform dock = transform.Find("HUDPanel/BottomDock");
        if (dock == null)
        {
            var go = GameObject.Find("BottomDock");
            if (go != null) dock = go.transform;
        }

        if (dock == null) return;

        LayoutStatsLabel(dock, "LevelText", LevelRowYMin, LevelRowYMax, false);
        LayoutStatsLabel(dock, "StatsText", StatsRowYMin, StatsRowYMax, true);

        foreach (var tmp in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (tmp.gameObject.name == "LevelText" || tmp.gameObject.name == "StatsText")
                RemovePanelBackground(tmp.transform);
        }
    }

    void LayoutStatsLabel(Transform dock, string objectName, float yMin, float yMax, bool isStats)
    {
        Transform t = dock.Find(objectName);
        if (t == null) return;

        var rt = t as RectTransform;
        if (rt == null) return;

        rt.anchorMin = new Vector2(StatsColumnLeft, yMin);
        rt.anchorMax = new Vector2(StatsColumnRight, yMax);
        rt.pivot = new Vector2(0f, 1f);
        rt.offsetMin = new Vector2(StatsPadLeft, StatsPadBottom);
        rt.offsetMax = new Vector2(-StatsPadRight, -StatsPadTop);

        var tmp = t.GetComponent<TextMeshProUGUI>();
        if (tmp == null) return;

        tmp.margin = Vector4.zero;
        tmp.enableAutoSizing = false;
        tmp.fontSize = 14f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.raycastTarget = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.textWrappingMode = isStats ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        if (isStats)
            tmp.lineSpacing = -2f;
    }

    static void RemovePanelBackground(Transform target)
    {
        Transform bg = target.Find("PanelBackground");
        if (bg == null) return;
#if UNITY_EDITOR
        if (!Application.isPlaying)
            Object.DestroyImmediate(bg.gameObject);
        else
#endif
            Object.Destroy(bg.gameObject);
    }

    void ApplyStatBar(Slider slider)
    {
        slider.interactable = false;
        string barName = slider.gameObject.name;

        Color fillTint = Color.white;
        if (barName.Contains("HP")) fillTint = hpFillTint;
        else if (barName.Contains("MP")) fillTint = mpFillTint;
        else if (barName.Contains("XP")) fillTint = xpFillTint;

        var legacyLabel = slider.transform.Find("BarLabel");
        if (legacyLabel != null)
            DestroyUiObject(legacyLabel.gameObject);

        var handleArea = slider.transform.Find("Handle Slide Area");
        if (handleArea != null)
            handleArea.gameObject.SetActive(false);

        InsetBarTrack(slider.transform);

        var background = slider.transform.Find("Background")?.GetComponent<Image>();
        if (background != null)
        {
            background.raycastTarget = false;
            background.sprite = barFrame;
            background.color = Color.white;
            background.type = Image.Type.Simple;
        }

        if (slider.fillRect == null || barFill == null) return;

        var fillRt = slider.fillRect;
        fillRt.localScale = Vector3.one;
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.pivot = new Vector2(0.5f, 0.5f);
        fillRt.anchoredPosition = Vector2.zero;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        var fill = fillRt.GetComponent<Image>();
        if (fill == null) return;

        fill.raycastTarget = false;
        fill.sprite = barFill;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = slider.value;
        fill.preserveAspect = false;
        fill.color = fillTint;
    }

    public static void SyncSliderFill(Slider slider, float normalized)
    {
        if (slider == null) return;

        normalized = Mathf.Clamp01(normalized);
        slider.value = normalized;

        if (slider.fillRect == null) return;

        var fillRt = slider.fillRect;
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        var fill = fillRt.GetComponent<Image>();
        if (fill == null) return;

        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = normalized;
    }

    public static void LayoutQuickSlotButton(Transform button)
    {
        if (button == null) return;

        var buttonRt = button as RectTransform;
        float slotWidth = 84f;
        float slotHeight = 52f;
        if (buttonRt != null)
        {
            slotWidth = buttonRt.rect.width > 1f ? buttonRt.rect.width : buttonRt.sizeDelta.x;
            slotHeight = buttonRt.rect.height > 1f ? buttonRt.rect.height : buttonRt.sizeDelta.y;
            if (slotWidth <= 1f) slotWidth = 84f;
            if (slotHeight <= 1f) slotHeight = 52f;
        }

        float labelWidth = Mathf.Max(slotWidth - 8f, 40f);
        float labelHeight = Mathf.Max(slotHeight - 18f, 20f);

        foreach (Transform child in button)
        {
            if (child.name == "EmojiText")
            {
                child.gameObject.SetActive(true);
                var rt = child as RectTransform;
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = new Vector2(labelWidth, labelHeight);
                }

                var label = child.GetComponent<TextMeshProUGUI>();
                if (label != null)
                {
                    label.color = ButtonTextColor;
                    label.fontSize = 17f;
                    label.enableAutoSizing = false;
                    label.fontStyle = FontStyles.Bold;
                    label.alignment = TextAlignmentOptions.Center;
                    label.raycastTarget = false;
                }
            }
            else if (child.name.EndsWith("CountText"))
            {
                var rt = child as RectTransform;
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 0f);
                    rt.anchorMax = new Vector2(0.5f, 0f);
                    rt.pivot = new Vector2(0.5f, 0f);
                    rt.anchoredPosition = new Vector2(0f, 1f);
                    rt.sizeDelta = new Vector2(labelWidth, 12f);
                }

                var label = child.GetComponent<TextMeshProUGUI>();
                if (label != null)
                {
                    label.color = ButtonTextColor;
                    label.fontSize = 9f;
                    label.enableAutoSizing = false;
                    label.fontStyle = FontStyles.Bold;
                    label.alignment = TextAlignmentOptions.Center;
                    label.raycastTarget = false;
                }
            }
        }
    }

    void InsetBarTrack(Transform bar)
    {
        var background = bar.Find("Background") as RectTransform;
        if (background != null)
        {
            background.localScale = Vector3.one;
            background.anchorMin = Vector2.zero;
            background.anchorMax = Vector2.one;
            background.offsetMin = Vector2.zero;
            background.offsetMax = Vector2.zero;
        }

        var fillArea = bar.Find("Fill Area") as RectTransform;
        if (fillArea != null)
        {
            fillArea.localScale = Vector3.one;
            fillArea.anchorMin = Vector2.zero;
            fillArea.anchorMax = Vector2.one;
            fillArea.offsetMin = new Vector2(BarFillPadLeft, BarFillPadV);
            fillArea.offsetMax = new Vector2(-BarFillPadRight, -BarFillPadV);
        }
    }

    void ApplyHudTextBanners()
    {
        if (titleBarSprite == null) return;

        foreach (var tmp in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (IsInResultPanel(tmp.transform)) continue;
            if (tmp.gameObject.name == "TitleText")
                ApplyResultTitle(tmp);
        }
    }

    public void ApplyResultTitle(TextMeshProUGUI title)
    {
        if (title == null || titleBarSprite == null) return;
        ApplyTitleTextBanner(title);
    }

    public void ApplyTextBarButton(Button button, Image image)
    {
        if (button == null || image == null) return;

        SetupButtonBar(button.transform, image, textBarSprite);
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        StyleButtonLabels(button.transform);
    }

    public void RefreshResultPanels()
    {
        EnsureResultPanels();
    }

    void EnsureResultPanels()
    {
        foreach (var panelUi in GetComponentsInChildren<ResultPanelUI>(true))
            panelUi.Apply();

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.name != "VictoryPanel" && child.name != "DefeatPanel") continue;
            if (child.GetComponent<ResultPanelUI>() != null) continue;
            child.gameObject.AddComponent<ResultPanelUI>().Apply();
        }
    }

    static bool IsInResultPanel(Transform t)
    {
        while (t != null)
        {
            if (t.name == "VictoryPanel" || t.name == "DefeatPanel")
                return true;
            t = t.parent;
        }

        return false;
    }

    void ApplyTitleTextBanner(TextMeshProUGUI title)
    {
        Transform banner = title.transform.parent;
        if (banner == null || banner.name != "TitleBanner")
            banner = WrapInBanner(title.transform as RectTransform, "TitleBanner");

        var img = banner.GetComponent<Image>();
        if (img == null) img = banner.gameObject.AddComponent<Image>();

        img.sprite = titleBarSprite;
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.color = Color.white;
        img.raycastTarget = false;

        FitTitleBarRect(banner as RectTransform, title);

        title.color = TitleTextColor;
        title.fontStyle = FontStyles.Bold;
        title.fontSize = 34f;
        title.enableAutoSizing = true;
        title.fontSizeMin = 22f;
        title.fontSizeMax = 40f;
        title.alignment = TextAlignmentOptions.Center;
        title.raycastTarget = false;
        ApplyTextPadding(title.rectTransform);
    }

    Transform WrapInBanner(RectTransform textRt, string bannerName)
    {
        if (textRt == null) return textRt;

        var parent = textRt.parent;
        var go = new GameObject(bannerName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var bannerRt = go.GetComponent<RectTransform>();
        go.transform.SetParent(parent, false);

        bannerRt.anchorMin = textRt.anchorMin;
        bannerRt.anchorMax = textRt.anchorMax;
        bannerRt.anchoredPosition = textRt.anchoredPosition;
        bannerRt.pivot = textRt.pivot;
        bannerRt.sizeDelta = new Vector2(textRt.sizeDelta.x + TextBarWidthPad, TitleBarHeight);
        bannerRt.SetSiblingIndex(textRt.GetSiblingIndex());

        textRt.SetParent(go.transform, false);
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        return go.transform;
    }

    void ApplyButton(Button button)
    {
        button.interactable = true;

        string name = button.gameObject.name;
        var image = button.GetComponent<Image>();
        if (image == null) return;

        if (name.StartsWith("QuickSlot"))
        {
            ApplyQuickSlotButton(button, image);
            return;
        }

        if (name == "AutoButton")
        {
            ApplyAutoButton(button, image);
            return;
        }

        if (name == "LeaveButton")
        {
            ApplyLeaveButton(button, image);
            return;
        }

        if (IsResultPanelButton(button))
            return;

        FitTextBarRect(button.transform as RectTransform);
        SetupButtonBar(button.transform, image, textBarSprite);
        button.targetGraphic = image;
        StyleButtonLabels(button.transform);
    }

    static bool IsResultPanelButton(Button button)
    {
        if (button == null) return false;
        Transform panel = button.transform.parent;
        while (panel != null)
        {
            if (panel.name == "VictoryPanel" || panel.name == "DefeatPanel")
                return true;
            panel = panel.parent;
        }

        return false;
    }

    void ApplyAutoButtonLayout()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (button.name != "AutoButton") continue;
            var image = button.GetComponent<Image>();
            if (image == null) return;
            ApplyAutoButton(button, image);
            return;
        }
    }

    void ApplyAutoButton(Button button, Image image)
    {
        var autoUi = button.GetComponent<AutoButtonUI>();
        if (autoUi == null)
            autoUi = button.gameObject.AddComponent<AutoButtonUI>();

        Sprite sprite = autoButtonSprite != null ? autoButtonSprite : textBarSprite;
        autoUi.ApplyTheme(sprite);
    }

    void ApplyLeaveButtonLayout()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (button.name != "LeaveButton") continue;
            var image = button.GetComponent<Image>();
            if (image == null) return;
            ApplyLeaveButton(button, image);
            return;
        }
    }

    void ApplyLeaveButton(Button button, Image image)
    {
        var leaveUi = button.GetComponent<LeaveButtonUI>();
        if (leaveUi == null)
            leaveUi = button.gameObject.AddComponent<LeaveButtonUI>();

        Sprite sprite = autoButtonSprite != null ? autoButtonSprite : textBarSprite;
        leaveUi.ApplyTheme(sprite);
    }

    void ApplyQuickSlotButton(Button button, Image baseImage)
    {
        Sprite sprite = autoButtonSprite != null ? autoButtonSprite : slotButtonBase;
        if (sprite != null)
        {
            baseImage.sprite = sprite;
            baseImage.type = Image.Type.Sliced;
            baseImage.preserveAspect = false;
            baseImage.color = Color.white;
            baseImage.raycastTarget = true;
        }

        LayoutQuickSlotButton(button.transform);
    }


    Sprite GetQuickSlotIcon(string buttonName)
    {
        if (buttonName.Contains("HP")) return hpIcon;
        if (buttonName.Contains("MP")) return mpIcon;
        if (buttonName.Contains("Boost")) return xpIcon;
        return null;
    }

    void StyleButtonLabels(Transform button)
    {
        foreach (var label in button.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.color = ButtonTextColor;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
        }
    }

    // Buttons use Sliced (ui_elements_96 has proper 9-slice borders)
    void SetupButtonBar(Transform container, Image hostImage, Sprite sprite)
    {
        if (sprite == null || hostImage == null) return;

        RemoveLegacyBarAssembly(container);

        hostImage.sprite = sprite;
        hostImage.type = Image.Type.Sliced;
        hostImage.preserveAspect = false;
        hostImage.color = Color.white;
        hostImage.raycastTarget = hostImage.GetComponent<Button>() != null;
    }

    void RemoveLegacyBarAssembly(Transform container)
    {
        var remove = new System.Collections.Generic.List<GameObject>();
        foreach (Transform child in container)
        {
            if (child.name == "BarBackground" || child.name == "BarLeft" ||
                child.name == "BarRight" || child.name == "BarCenter")
                remove.Add(child.gameObject);
        }

        Transform nested = container.Find("BarBackground");
        if (nested != null)
        {
            foreach (Transform child in nested)
                remove.Add(child.gameObject);
            remove.Add(nested.gameObject);
        }

        foreach (var go in remove)
            DestroyUiObject(go);
    }

    void DestroyUiObject(GameObject go)
    {
        if (go == null) return;
#if UNITY_EDITOR
        if (!Application.isPlaying)
            DestroyImmediate(go);
        else
#endif
            Destroy(go);
    }

    void FitTitleBarRect(RectTransform banner, TextMeshProUGUI title)
    {
        if (banner == null || title == null) return;

        title.ForceMeshUpdate();
        float textWidth = title.preferredWidth;
        if (textWidth <= 0f)
            textWidth = title.GetPreferredValues(title.text).x;

        float width = textWidth + TextBarLabelPadH * 2f + 48f;
        banner.sizeDelta = new Vector2(Mathf.Max(width, 280f), TitleBarHeight);
    }

    void FitTextBarRect(RectTransform rt)
    {
        if (rt == null) return;
        var size = rt.sizeDelta;
        if (Mathf.Approximately(size.y, TextBarHeight)) return;
        rt.sizeDelta = new Vector2(size.x, TextBarHeight);
    }

    void ApplyTextPadding(RectTransform labelRt)
    {
        if (labelRt == null) return;
        labelRt.offsetMin = new Vector2(TextBarLabelPadH, TextBarLabelPadV);
        labelRt.offsetMax = new Vector2(-TextBarLabelPadH, -TextBarLabelPadV);
    }

    Image SetupOverlayImage(Transform parent, string childName, Sprite sprite, float size, Vector2 offset, bool behindLabels)
    {
        Transform existing = parent.Find(childName);
        RectTransform rt;
        Image img;

        if (existing != null)
        {
            rt = existing as RectTransform;
            img = existing.GetComponent<Image>();
        }
        else
        {
            var go = new GameObject(childName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            rt = go.GetComponent<RectTransform>();
            img = go.GetComponent<Image>();
        }

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(size, size);
        rt.SetSiblingIndex(behindLabels ? 0 : parent.childCount - 1);

        img.sprite = sprite;
        img.type = Image.Type.Simple;
        img.preserveAspect = true;
        img.raycastTarget = false;
        img.color = Color.white;

        return img;
    }

    void ApplyPanelImage(Image image)
    {
        if (image.GetComponent<Button>() != null) return;

        string name = image.gameObject.name;
        if (name.EndsWith("Banner")) return;

        if (name == "VictoryPanel" || name == "DefeatPanel")
        {
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.color = new Color(0f, 0f, 0f, 0.5f);
            image.raycastTarget = true;
            return;
        }

        if (panelSprite == null) return;
        if (name != "InventoryPanel") return;

        image.sprite = panelSprite;
        image.type = Image.Type.Sliced;
    }
}
