using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class ResultPanelUI : MonoBehaviour
{
    const float TextBarWidth = 280f;
    const float TextBarHeight = 44f;
    const float TitleY = 56f;
    const float ButtonY = -56f;
    const float ButtonFontSize = 22f;

    UIThemeApplier theme;

    void Awake() => theme = GetComponentInParent<UIThemeApplier>();

    void OnEnable() => Apply();

    public void Apply()
    {
        if (theme == null)
            theme = GetComponentInParent<UIThemeApplier>();

        RepairMainMenuButton();
        ApplyTitle();
        ApplyMainMenuButton();
    }

    void ApplyTitle()
    {
        Transform titleTextTf = transform.Find("TitleBanner/TitleText");
        if (titleTextTf == null)
            titleTextTf = transform.Find("TitleText");
        if (titleTextTf == null) return;

        var titleLabel = titleTextTf.GetComponent<TextMeshProUGUI>();
        if (titleLabel == null || theme == null) return;

        theme.ApplyResultTitle(titleLabel);

        Transform titleRoot = titleTextTf.parent != null && titleTextTf.parent.name == "TitleBanner"
            ? titleTextTf.parent
            : titleTextTf;

        var titleRt = titleRoot as RectTransform;
        if (titleRt == null) return;

        titleRt.anchorMin = new Vector2(0.5f, 0.5f);
        titleRt.anchorMax = new Vector2(0.5f, 0.5f);
        titleRt.pivot = new Vector2(0.5f, 0.5f);
        titleRt.anchoredPosition = new Vector2(0f, TitleY);
        titleRt.SetAsLastSibling();
    }

    void ApplyMainMenuButton()
    {
        Button button = FindMainMenuButton();
        if (button == null || theme == null) return;

        var rt = button.transform as RectTransform;
        var image = button.GetComponent<Image>();
        if (rt == null || image == null) return;

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, ButtonY);
        rt.sizeDelta = new Vector2(TextBarWidth, TextBarHeight);
        rt.localScale = Vector3.one;
        rt.SetSiblingIndex(0);

        theme.ApplyTextBarButton(button, image);

        foreach (var label in button.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.fontSize = ButtonFontSize;
            label.fontSizeMin = ButtonFontSize;
            label.fontSizeMax = ButtonFontSize;
            label.enableAutoSizing = false;
        }
    }

    void RepairMainMenuButton()
    {
        Button button = FindMainMenuButton();
        if (button == null) return;

        var remove = new System.Collections.Generic.List<GameObject>();
        foreach (Transform child in button.transform)
        {
            if (child.name == "TitleBanner")
                remove.Add(child.gameObject);
        }

        foreach (var go in remove)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(go);
            else
#endif
                Destroy(go);
        }

        foreach (var label in button.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            var labelRt = label.rectTransform;
            if (labelRt.parent == button.transform) continue;

            labelRt.SetParent(button.transform, false);
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            labelRt.localScale = Vector3.one;
        }
    }

    Button FindMainMenuButton()
    {
        foreach (Transform child in transform)
        {
            var button = child.GetComponent<Button>();
            if (button != null)
                return button;
        }

        return null;
    }
}
