using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AFKPopupUI : MonoBehaviour
{
    public static AFKPopupUI Instance { get; private set; }

    const float PanelWidth = 320f;
    const float PanelHeight = 240f;
    const float ContentPadH = 40f;
    const float ContentPadTop = 38f;
    const float ContentPadBottom = 34f;
    const float ButtonHeight = 44f;
    static readonly Color PanelTextColor = new Color(0.36f, 0.22f, 0.08f);

    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI bodyText;
    [SerializeField] Button collectButton;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        EnsureUI();
        Hide();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static void Show(AFKResult result)
    {
        EnsureInstance();
        Instance?.ShowInternal(result);
    }

    static void EnsureInstance()
    {
        if (Instance != null) return;

        var hud = Object.FindAnyObjectByType<PersistentHUD>(FindObjectsInactive.Include);
        if (hud != null)
            hud.gameObject.AddComponent<AFKPopupUI>();
    }

    void ShowInternal(AFKResult result)
    {
        EnsureUI();

        if (bodyText != null)
        {
            string location = result.ReachedPortal
                ? $"U{result.ResultUniverse} Portal"
                : $"U{result.ResultUniverse} {result.ResultDisplayWave}/{result.ResultTotalWaves}";

            var rewards = new System.Collections.Generic.List<string>();
            if (result.XP > 0)
                rewards.Add($"+{result.XP} XP");
            if (result.RedAsteroids > 0)
                rewards.Add($"+{result.RedAsteroids} Red");
            if (result.SilverAsteroids > 0)
                rewards.Add($"+{result.SilverAsteroids} Silver");

            bodyText.text = rewards.Count > 0
                ? $"{location}\n{string.Join("  ", rewards)}"
                : location;
        }

        panel.transform.SetAsLastSibling();
        panel.SetActive(true);

        GameManager.Instance?.PauseGame();
    }

    public void OnCollectClicked() => Dismiss();

    void Dismiss()
    {
        Hide();

        bool resumeAuto = GameManager.Instance != null && GameManager.Instance.IsAfkCollectPending;
        GameManager.Instance?.CompleteAfkCollect();

        if (WaveManager.Instance != null && WaveManager.Instance.PortalIsOpen)
        {
            AutoController.Instance?.SetAutoMode(false);
            HUDController.Instance?.SetAutoMode(false);
        }
        else if (resumeAuto)
        {
            HUDController.Instance?.SetAutoMode(true);
        }
    }

    void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void EnsureUI()
    {
        var existing = transform.Find("AFKPanel");
        if (existing != null)
        {
            panel = existing.gameObject;
            var boxTf = panel.transform.Find("Box");
            bodyText = boxTf != null
                ? boxTf.Find("Body")?.GetComponent<TextMeshProUGUI>()
                : panel.GetComponentInChildren<TextMeshProUGUI>(true);
            collectButton = panel.GetComponentInChildren<Button>(true);
            if (collectButton != null)
                collectButton.onClick.AddListener(OnCollectClicked);

            if (bodyText != null)
                ApplyBodyTextStyle(bodyText);

            if (collectButton != null)
                ApplyCollectButtonStyle(collectButton);

            var existingBox = boxTf;
            if (existingBox != null)
            {
                ApplyCollectionPanelBackground(existingBox);
                ApplyContentLayout(existingBox);
            }

            if (panel != null && bodyText != null && collectButton != null)
                return;
        }

        var overlay = new GameObject("AFKPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        overlay.transform.SetParent(transform, false);

        var overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        var overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.65f);
        overlayImage.raycastTarget = true;

        var box = new GameObject("Box", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        box.transform.SetParent(overlay.transform, false);

        var boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0.5f, 0.5f);
        boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.pivot = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

        ApplyCollectionPanelBackground(box.transform);

        var textGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(box.transform, false);

        var textRect = textGo.GetComponent<RectTransform>();

        bodyText = textGo.GetComponent<TextMeshProUGUI>();
        ApplyBodyTextStyle(bodyText);
        bodyText.textWrappingMode = TextWrappingModes.Normal;

        var buttonGo = new GameObject("CollectButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(box.transform, false);

        collectButton = buttonGo.GetComponent<Button>();
        collectButton.onClick.AddListener(OnCollectClicked);

        var buttonLabelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        buttonLabelGo.transform.SetParent(buttonGo.transform, false);

        var buttonLabelRect = buttonLabelGo.GetComponent<RectTransform>();
        buttonLabelRect.anchorMin = Vector2.zero;
        buttonLabelRect.anchorMax = Vector2.one;
        buttonLabelRect.offsetMin = Vector2.zero;
        buttonLabelRect.offsetMax = Vector2.zero;

        var buttonLabel = buttonLabelGo.GetComponent<TextMeshProUGUI>();
        buttonLabel.text = "Collect";

        ApplyCollectButtonStyle(collectButton);

        ApplyContentLayout(box.transform);

        panel = overlay;
        panel.SetActive(false);
    }

    static void ApplyCollectionPanelBackground(Transform box)
    {
        Transform nineTile = box.Find("NineTilePanel");
        if (nineTile != null)
            Object.Destroy(nineTile.gameObject);

        var image = box.GetComponent<Image>();
        if (image == null)
            image = box.gameObject.AddComponent<Image>();

        var theme = Object.FindAnyObjectByType<UIThemeApplier>(FindObjectsInactive.Include);
        if (theme != null)
        {
            theme.ApplyAfkCollectionPanel(image);
            return;
        }

        Sprite sprite = UiElementsRuntimeSprites.Get("ui_elements_70");
        if (sprite == null)
            return;

        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.preserveAspect = false;
        image.color = Color.white;
        image.raycastTarget = false;
    }

    static void ApplyContentLayout(Transform box)
    {
        var body = box.Find("Body") as RectTransform;
        if (body != null)
        {
            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.offsetMin = new Vector2(ContentPadH, ContentPadBottom + ButtonHeight + 8f);
            body.offsetMax = new Vector2(-ContentPadH, -ContentPadTop);
        }

        var button = box.Find("CollectButton") as RectTransform;
        if (button != null)
        {
            button.anchorMin = new Vector2(0.5f, 0f);
            button.anchorMax = new Vector2(0.5f, 0f);
            button.pivot = new Vector2(0.5f, 0f);
            button.anchoredPosition = new Vector2(0f, ContentPadBottom);
            button.sizeDelta = new Vector2(160f, ButtonHeight);
        }
    }

    static void ApplyBodyTextStyle(TextMeshProUGUI label)
    {
        if (label == null) return;

        var theme = Object.FindAnyObjectByType<UIThemeApplier>(FindObjectsInactive.Include);
        label.color = theme != null ? theme.AfkPanelTextColor : PanelTextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 22f;
    }

    static void ApplyCollectButtonStyle(Button button)
    {
        if (button == null) return;

        var theme = Object.FindAnyObjectByType<UIThemeApplier>(FindObjectsInactive.Include);
        if (theme != null)
        {
            theme.ApplyAfkCollectButton(button);
            return;
        }

        var image = button.GetComponent<Image>();
        if (image != null)
            image.color = new Color(0.85f, 0.78f, 0.65f, 1f);

        foreach (var label in button.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.color = Color.white;
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Center;
        }
    }
}
