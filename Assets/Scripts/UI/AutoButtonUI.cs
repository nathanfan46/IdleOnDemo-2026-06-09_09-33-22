using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class AutoButtonUI : MonoBehaviour
{
    const string OverlayName = "AutoOverlay";

    static readonly Color OnTint = new Color(0.55f, 1f, 0.55f, 1f);
    static readonly Color OverlayOnColor = new Color(0.12f, 0.9f, 0.18f, 0.75f);

    Image baseImage;
    Image overlayImage;
    Button button;
    bool wired;

    void Awake() => Wire();

    void OnEnable()
    {
        Wire();
        SyncFromHud();
    }

    void Wire()
    {
        if (wired) return;
        wired = true;

        button = GetComponent<Button>();
        baseImage = GetComponent<Image>();

        button.transition = Selectable.Transition.None;
        button.onClick.RemoveListener(OnClicked);
        button.onClick.AddListener(OnClicked);

        foreach (var label in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
        }

        EnsureOverlay(null);
    }

    public void ApplyTheme(Sprite frameSprite)
    {
        Wire();

        if (frameSprite != null && baseImage != null)
        {
            baseImage.sprite = frameSprite;
            baseImage.type = Image.Type.Sliced;
            baseImage.preserveAspect = false;
            baseImage.raycastTarget = true;
        }

        if (button != null)
            button.targetGraphic = baseImage;

        EnsureOverlay(frameSprite);
        SyncFromHud();
    }

    public void SetAutoOn(bool on)
    {
        Wire();
        EnsureOverlay(null);

        if (overlayImage != null)
            overlayImage.enabled = on;

        if (baseImage != null)
            baseImage.color = on ? OnTint : Color.white;
    }

    public void SyncFromHud()
    {
        if (HUDController.Instance != null)
            SetAutoOn(HUDController.Instance.IsAutoOn);
    }

    void OnClicked()
    {
        if (HUDController.Instance != null)
            HUDController.Instance.ToggleAutoMode();
    }

    static Sprite whiteSprite;

    static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;

        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        return whiteSprite;
    }

    void EnsureOverlay(Sprite frameSprite)
    {
        Transform existing = transform.Find(OverlayName);
        if (existing == null)
        {
            var go = new GameObject(OverlayName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            existing = go.transform;
        }

        overlayImage = existing.GetComponent<Image>();
        var rt = existing as RectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(5f, 5f);
        rt.offsetMax = new Vector2(-5f, -5f);

        Sprite sprite = frameSprite ?? baseImage?.sprite;
        if (sprite != null)
        {
            overlayImage.sprite = sprite;
            overlayImage.type = Image.Type.Sliced;
        }
        else
        {
            overlayImage.sprite = GetWhiteSprite();
            overlayImage.type = Image.Type.Simple;
        }

        overlayImage.preserveAspect = false;
        overlayImage.color = OverlayOnColor;
        overlayImage.raycastTarget = false;

        int topTextIndex = -1;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).GetComponent<TextMeshProUGUI>() != null)
                topTextIndex = i;
        }

        existing.SetSiblingIndex(topTextIndex >= 0 ? topTextIndex : transform.childCount - 1);
    }
}
