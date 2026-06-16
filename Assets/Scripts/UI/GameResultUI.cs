using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResultUI : MonoBehaviour
{
    public static GameResultUI Instance { get; private set; }

    [SerializeField] GameObject victoryPanel;
    [SerializeField] GameObject defeatPanel;

    bool gameEnded;

    public bool IsGameEnded => gameEnded;

    void Awake()
    {
        Instance = this;
        ResolvePanelRefs();
        HideAll();
    }

    void Start()
    {
        BindPlayerDeath();
        RefreshPanelTheme();
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!scene.name.StartsWith("Universe")) return;
        gameEnded = false;
        HideAll();
        BindPlayerDeath();
    }

    void ResolvePanelRefs()
    {
        if (victoryPanel == null)
        {
            var t = transform.Find("VictoryPanel");
            if (t != null) victoryPanel = t.gameObject;
        }
        if (defeatPanel == null)
        {
            var t = transform.Find("DefeatPanel");
            if (t != null) defeatPanel = t.gameObject;
        }
    }

    void BindPlayerDeath()
    {
        if (PlayerStats.Instance != null)
            SubscribeDeath();
        else
            StartCoroutine(WaitForPlayerStats());
    }

    IEnumerator WaitForPlayerStats()
    {
        while (PlayerStats.Instance == null)
            yield return null;
        SubscribeDeath();
    }

    void SubscribeDeath()
    {
        PlayerStats.Instance.OnDeath -= HandleDefeat;
        PlayerStats.Instance.OnDeath += HandleDefeat;
    }

    void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnDeath -= HandleDefeat;
        if (Instance == this)
            Instance = null;
    }

    public void ShowVictory()
    {
        if (gameEnded) return;
        gameEnded = true;
        SaveManager.ClearSave();
        GameManager.Instance?.PauseGame();
        AutoController.Instance?.SetAutoMode(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        if (victoryPanel != null)
        {
            victoryPanel.transform.SetAsLastSibling();
            victoryPanel.SetActive(true);
            RefreshPanelTheme();
        }
    }

    void HandleDefeat()
    {
        if (gameEnded) return;
        ShowDefeat();
    }

    public void ShowDefeat()
    {
        if (gameEnded) return;
        gameEnded = true;
        SaveManager.ClearSave();
        GameManager.Instance?.PauseGame();
        AutoController.Instance?.SetAutoMode(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null)
        {
            defeatPanel.transform.SetAsLastSibling();
            defeatPanel.SetActive(true);
            RefreshPanelTheme();
        }
    }

    void RefreshPanelTheme()
    {
        var theme = GetComponent<UIThemeApplier>();
        if (theme != null)
            theme.RefreshResultPanels();
    }

    public void OnReturnToMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToMainMenu();
        else
        {
            GameManager.CleanupPersistentObjects();
            SceneManager.LoadScene("MainMenu");
        }
    }

    void HideAll()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
    }
}
