using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    [SerializeField] Slider hpBar;
    [SerializeField] Slider mpBar;
    [SerializeField] Slider xpBar;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] TextMeshProUGUI statsText;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] Button autoButton;
    [SerializeField] AutoButtonUI autoButtonUI;

    bool autoOn;

    public bool IsAutoOn => autoOn;

    void Awake()
    {
        Instance = this;

        var panelImage = GetComponent<Image>();
        if (panelImage != null)
            panelImage.raycastTarget = false;

        ResolveAutoButtonUi();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindStats();
    }

    void Start()
    {
        RefreshAutoButtonVisual();
        BindStats();
        RefreshHUD();
        BottomDockButtonLayout.Apply();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerStats.ReconcileInstance();
        BindStats();
        RefreshHUD();
        if (scene.name.StartsWith("Universe"))
            BottomDockButtonLayout.Apply();
    }

    void BindStats()
    {
        UnbindStats();
        if (PlayerStats.Instance == null) return;
        PlayerStats.Instance.OnStatsChanged += RefreshHUD;
    }

    void UnbindStats()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged -= RefreshHUD;
    }

    void Update()
    {
        if (PlayerStats.Instance == null)
            PlayerStats.ReconcileInstance();
    }

    void ResolveAutoButtonUi()
    {
        if (autoButtonUI != null) return;
        if (autoButton != null)
            autoButtonUI = autoButton.GetComponent<AutoButtonUI>();
        if (autoButtonUI == null && autoButton != null)
            autoButtonUI = autoButton.gameObject.AddComponent<AutoButtonUI>();
    }

    void RefreshHUD()
    {
        var stats = PlayerStats.Instance;
        if (stats == null) return;

        UIThemeApplier.SyncSliderFill(hpBar, (float)stats.CurrentHP / stats.MaxHP);
        UIThemeApplier.SyncSliderFill(mpBar, (float)stats.CurrentMP / stats.MaxMP);
        UIThemeApplier.SyncSliderFill(xpBar, (float)stats.CurrentXP / stats.XPRequiredForNextLevel());

        if (levelText != null)
            levelText.text = "LV " + stats.Level;
        if (statsText != null)
            statsText.text = $"ATK {stats.TotalATK}\nDEF {stats.TotalDEF}";
    }

    public void RefreshHUDNow() => RefreshHUD();

    public void SetWaveText(int current, int total)
    {
        waveText.text = $"Wave {current}/{total}";
    }

    public void ToggleAutoMode() => SetAutoMode(!autoOn);

    public void SetAutoMode(bool on)
    {
        autoOn = on;
        RefreshAutoButtonVisual();
        AutoController.Instance?.SetAutoMode(on);
    }

    public void RefreshAutoButtonVisual()
    {
        ResolveAutoButtonUi();
        autoButtonUI?.SetAutoOn(autoOn);
    }
}
