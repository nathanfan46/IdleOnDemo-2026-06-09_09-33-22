using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaveConfirmPopupUI : MonoBehaviour
{
    public static LeaveConfirmPopupUI Instance { get; private set; }

    const float PanelWidth = 320f;
    const float PanelHeight = 220f;
    const float ContentPadH = 36f;
    const float ContentPadTop = 34f;
    const float ContentPadBottom = 30f;
    const float ButtonHeight = 44f;
    static readonly Color PanelTextColor = new Color(0.36f, 0.22f, 0.08f);

    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI bodyText;
    [SerializeField] Button yesButton;
    [SerializeField] Button noButton;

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

    public static void Show()
    {
        EnsureInstance();
        Instance?.ShowInternal();
    }

    static void EnsureInstance()
    {
        if (Instance != null) return;

        var hud = Object.FindAnyObjectByType<PersistentHUD>(FindObjectsInactive.Include);
        if (hud != null)
            hud.gameObject.AddComponent<LeaveConfirmPopupUI>();
    }

    void ShowInternal()
    {
        EnsureUI();

        if (bodyText != null)
        {
            bodyText.text =
                "Go AFK and save progress?\n\n" +
                "Come back later to collect\noffline rewards.";
        }

        panel.transform.SetAsLastSibling();
        panel.SetActive(true);
        GameManager.Instance?.PauseGame();
    }

    public void OnYesClicked()
    {
        Hide();
        AutoController.Instance?.SetAutoMode(false);
        HUDController.Instance?.SetAutoMode(false);
        GameManager.Instance?.SaveProgress(recordExitTime: true);
        GameManager.Instance?.ReturnToMainMenu();
    }

    public void OnNoClicked()
    {
        Hide();
        GameManager.Instance?.ResumeGame();
    }

    void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void EnsureUI()
    {
        var existing = transform.Find("LeaveConfirmPanel");
        if (existing != null)
        {
            panel = existing.gameObject;
            var boxTf = panel.transform.Find("Box");
            bodyText = boxTf != null
                ? boxTf.Find("Body")?.GetComponent<TextMeshProUGUI>()
                : panel.GetComponentInChildren<TextMeshProUGUI>(true);
            var buttons = panel.GetComponentsInChildren<Button>(true);
            foreach (var button in buttons)
            {
                if (button.name == "YesButton") yesButton = button;
                if (button.name == "NoButton") noButton = button;
            }

            WireButtons();
            StyleExisting(boxTf);
            if (panel != null && bodyText != null && yesButton != null && noButton != null)
                return;
        }

        BuildUI();
    }

    void BuildUI()
    {
        var overlay = new GameObject("LeaveConfirmPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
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
        bodyText = textGo.GetComponent<TextMeshProUGUI>();
        ApplyBodyTextStyle(bodyText);
        bodyText.textWrappingMode = TextWrappingModes.Normal;

        yesButton = CreateDialogButton(box.transform, "YesButton", "Yes", new Vector2(-82f, ContentPadBottom));
        noButton = CreateDialogButton(box.transform, "NoButton", "No", new Vector2(82f, ContentPadBottom));

        WireButtons();
        ApplyContentLayout(box.transform);

        panel = overlay;
        panel.SetActive(false);
    }

    Button CreateDialogButton(Transform parent, string name, string label, Vector2 anchoredPosition)
    {
        var buttonGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(parent, false);

        var button = buttonGo.GetComponent<Button>();
        var buttonRect = buttonGo.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0f);
        buttonRect.anchorMax = new Vector2(0.5f, 0f);
        buttonRect.pivot = new Vector2(0.5f, 0f);
        buttonRect.anchoredPosition = anchoredPosition;
        buttonRect.sizeDelta = new Vector2(140f, ButtonHeight);

        var buttonLabelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        buttonLabelGo.transform.SetParent(buttonGo.transform, false);

        var buttonLabelRect = buttonLabelGo.GetComponent<RectTransform>();
        buttonLabelRect.anchorMin = Vector2.zero;
        buttonLabelRect.anchorMax = Vector2.one;
        buttonLabelRect.offsetMin = Vector2.zero;
        buttonLabelRect.offsetMax = Vector2.zero;

        var buttonLabel = buttonLabelGo.GetComponent<TextMeshProUGUI>();
        buttonLabel.text = label;
        ApplyDialogButtonStyle(button);

        return button;
    }

    void WireButtons()
    {
        if (yesButton != null)
        {
            yesButton.onClick.RemoveListener(OnYesClicked);
            yesButton.onClick.AddListener(OnYesClicked);
            ApplyDialogButtonStyle(yesButton);
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveListener(OnNoClicked);
            noButton.onClick.AddListener(OnNoClicked);
            ApplyDialogButtonStyle(noButton);
        }
    }

    void StyleExisting(Transform boxTf)
    {
        if (boxTf != null)
        {
            ApplyCollectionPanelBackground(boxTf);
            ApplyContentLayout(boxTf);
        }

        if (bodyText != null)
            ApplyBodyTextStyle(bodyText);
    }

    static void ApplyCollectionPanelBackground(Transform box)
    {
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
        if (sprite == null) return;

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
            body.offsetMin = new Vector2(ContentPadH, ContentPadBottom + ButtonHeight + 10f);
            body.offsetMax = new Vector2(-ContentPadH, -ContentPadTop);
        }
    }

    static void ApplyBodyTextStyle(TextMeshProUGUI label)
    {
        if (label == null) return;

        var theme = Object.FindAnyObjectByType<UIThemeApplier>(FindObjectsInactive.Include);
        label.color = theme != null ? theme.AfkPanelTextColor : PanelTextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 20f;
    }

    static void ApplyDialogButtonStyle(Button button)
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
