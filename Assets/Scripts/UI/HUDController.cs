using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] Slider hpBar;
    [SerializeField] Slider mpBar;
    [SerializeField] Slider xpBar;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] TextMeshProUGUI statsText;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] Button autoButton;
    [SerializeField] Image autoButtonImage;

    Color autoOnColor = new Color(0.2f, 0.8f, 0.2f);
    Color autoOffColor = new Color(0.4f, 0.4f, 0.4f);

    bool autoOn = false;

    void Awake()
    {
        var panelImage = GetComponent<Image>();
        if (panelImage != null)
            panelImage.raycastTarget = false;
    }

    void Start()
    {
        autoButton.onClick.AddListener(ToggleAuto);
        UpdateAutoButton();
        InvokeRepeating(nameof(RefreshHUD), 0f, 0.1f);
    }

    void RefreshHUD()
    {
        var stats = PlayerStats.Instance;
        if (stats == null) return;
        hpBar.value = (float)stats.CurrentHP / stats.MaxHP;
        mpBar.value = (float)stats.CurrentMP / stats.MaxMP;
        xpBar.value = (float)stats.CurrentXP / stats.XPRequiredForNextLevel();
        if (levelText != null)
            levelText.text = "LV " + stats.Level;
        if (statsText != null)
            statsText.text = $"ATK {stats.TotalATK}  DEF {stats.TotalDEF}";
    }

    public void SetWaveText(int current, int total)
    {
        waveText.text = $"Wave {current}/{total}";
    }

    public void SetAutoMode(bool on)
    {
        autoOn = on;
        UpdateAutoButton();
        AutoController.Instance?.SetAutoMode(on);
    }

    void ToggleAuto() => SetAutoMode(!autoOn);

    void UpdateAutoButton()
    {
        autoButtonImage.color = autoOn ? autoOnColor : autoOffColor;
    }
}
