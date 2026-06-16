using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class BottomDockButtonLayout
{
    const float SlotWidth = 68f;
    const float SlotHeight = 52f;
    const float RowY = 36f;

    static readonly string[] SlotOrder =
    {
        "QuickSlotHP",
        "QuickSlotMP",
        "QuickSlotBoost",
        "AutoButton",
        "LeaveButton",
    };

    public static void Apply()
    {
        Transform dock = FindBottomDock();
        if (dock == null) return;

        EnsureLeaveButton(dock);
        LayoutRow(dock);
        ApplyThemes(dock);
    }

    static Transform FindBottomDock()
    {
        var dockGo = GameObject.Find("BottomDock");
        return dockGo != null ? dockGo.transform : null;
    }

    static void EnsureLeaveButton(Transform dock)
    {
        if (dock.Find("LeaveButton") != null) return;

        var auto = dock.Find("AutoButton");
        if (auto == null) return;

        var leaveGo = Object.Instantiate(auto.gameObject, dock);
        leaveGo.name = "LeaveButton";

        var autoUi = leaveGo.GetComponent<AutoButtonUI>();
        if (autoUi != null)
            DestroyObject(autoUi);

        if (leaveGo.GetComponent<LeaveButtonUI>() == null)
            leaveGo.AddComponent<LeaveButtonUI>();

        foreach (var label in leaveGo.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.text = "AFK";
            label.fontSize = 15f;
        }

        var overlay = leaveGo.transform.Find("AutoOverlay");
        if (overlay != null)
            DestroyObject(overlay.gameObject);
    }

    static void DestroyObject(Object obj)
    {
        if (obj == null) return;
#if UNITY_EDITOR
        if (!Application.isPlaying)
            Object.DestroyImmediate(obj);
        else
#endif
            Object.Destroy(obj);
    }

    static void LayoutRow(Transform dock)
    {
        float totalWidth = SlotOrder.Length * SlotWidth;
        float startX = -totalWidth * 0.5f + SlotWidth * 0.5f;

        for (int i = 0; i < SlotOrder.Length; i++)
        {
            var child = dock.Find(SlotOrder[i]);
            if (child == null) continue;

            var rt = child as RectTransform;
            if (rt == null) continue;

            rt.anchorMin = new Vector2(0.5f, 0.06f);
            rt.anchorMax = new Vector2(0.5f, 0.06f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(startX + i * SlotWidth, RowY);
            rt.sizeDelta = new Vector2(SlotWidth, SlotHeight);
        }
    }

    static void ApplyThemes(Transform dock)
    {
        var theme = Object.FindAnyObjectByType<UIThemeApplier>(FindObjectsInactive.Include);
        Sprite frame = null;
        if (theme != null)
            frame = theme.AutoButtonSprite;

        var auto = dock.Find("AutoButton");
        if (auto != null)
        {
            var autoUi = auto.GetComponent<AutoButtonUI>();
            if (autoUi == null)
                autoUi = auto.gameObject.AddComponent<AutoButtonUI>();
            autoUi.ApplyTheme(frame);
        }

        var leave = dock.Find("LeaveButton");
        if (leave != null)
        {
            var leaveUi = leave.GetComponent<LeaveButtonUI>();
            if (leaveUi == null)
                leaveUi = leave.gameObject.AddComponent<LeaveButtonUI>();
            leaveUi.ApplyTheme(frame);
        }

        foreach (var name in SlotOrder)
        {
            if (!name.StartsWith("QuickSlot")) continue;
            var slot = dock.Find(name);
            if (slot != null)
                UIThemeApplier.LayoutQuickSlotButton(slot);
        }
    }
}
