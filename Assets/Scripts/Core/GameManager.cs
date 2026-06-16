using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    const float AFKMinSecondsToShow = (float)SaveManager.AfkReturnMinSeconds;

    public bool IsGamePaused { get; private set; }
    public int CurrentUniverse { get; private set; } = 1;
    public bool IsHudBootstrapping { get; private set; }

    bool loadSaveOnNextScene;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Application.quitting += OnApplicationQuitting;
    }

    void OnDestroy()
    {
        Application.quitting -= OnApplicationQuitting;
    }

    void OnApplicationQuitting()
    {
        SaveManager.SaveExitTime();
        SaveCurrentProgressIfInUniverse();
    }

    void SaveCurrentProgressIfInUniverse()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (!sceneName.StartsWith("Universe")) return;
        if (PlayerStats.Instance == null || InventoryManager.Instance == null) return;
        if (GameResultUI.Instance != null && GameResultUI.Instance.IsGameEnded) return;

        int wave = WaveManager.Instance != null
            ? WaveManager.Instance.CurrentWaveIndex
            : SaveManager.GetSavedWave();
        SaveManager.Save(PlayerStats.Instance, InventoryManager.Instance, CurrentUniverse, wave);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (TryParseUniverse(scene.name, out int universe))
            CurrentUniverse = universe;

        if (!scene.name.StartsWith("Universe")) return;

        EnsureGameCamera();
        PlayerStats.ReconcileInstance();
        StartCoroutine(ProcessAFKRewards());

        if (HUDController.Instance != null && AutoController.Instance != null)
            HUDController.Instance.SetAutoMode(AutoController.Instance.IsAutoOn);
    }

    IEnumerator ProcessAFKRewards()
    {
        if (!SaveManager.HasExitTime())
            yield break;

        for (int i = 0; i < 30 && PlayerStats.Instance == null; i++)
            yield return null;

        for (int i = 0; i < 60 && WaveManager.Instance == null; i++)
            yield return null;

        var waveManager = WaveManager.Instance;
        if (waveManager != null)
        {
            while (!waveManager.IsRunInitialized)
                yield return null;
        }

        float seconds = (float)SaveManager.GetAFKSeconds();
        if (seconds <= AFKMinSecondsToShow)
        {
            SaveManager.ClearExitTime();
            yield break;
        }

        var stats = PlayerStats.Instance;
        if (stats == null)
            yield break;

        AFKResult result = AFKManager.Calculate(stats, seconds);
        if (result.XP > 0)
            stats.GainXP(result.XP);

        ConsumableDefinition hpPotion = null;
        for (int i = 0; i < 30 && hpPotion == null; i++)
        {
            hpPotion = WaveManager.Instance?.DefaultHpPotion;
            if (hpPotion == null)
                yield return null;
        }

        if (hpPotion != null && result.Potions > 0 && InventoryManager.Instance != null)
            InventoryManager.Instance.AddConsumable(hpPotion, result.Potions);

        SaveManager.ClearExitTime();
        AFKPopupUI.Show(result);
    }

    static void EnsureGameCamera()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            foreach (var candidate in Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude))
            {
                if (!candidate.enabled || !candidate.gameObject.activeInHierarchy)
                    continue;

                cam = candidate;
                if (!cam.CompareTag("MainCamera"))
                    cam.tag = "MainCamera";
                break;
            }
        }

        if (cam == null) return;

        cam.enabled = true;
        cam.gameObject.SetActive(true);
        cam.rect = new Rect(0f, 0f, 1f, 1f);
    }

    public static bool TryParseUniverse(string sceneName, out int universe)
    {
        universe = 1;
        if (!sceneName.StartsWith("Universe")) return false;
        return int.TryParse(sceneName.Substring("Universe".Length), out universe);
    }

    public static int GetCurrentUniverse()
    {
        if (Instance != null) return Instance.CurrentUniverse;
        if (TryParseUniverse(SceneManager.GetActiveScene().name, out int universe))
            return universe;
        return 1;
    }

    public void PauseGame() { IsGamePaused = true; Time.timeScale = 0f; }
    public void ResumeGame() { IsGamePaused = false; Time.timeScale = 1f; }

    public void LoadUniverse(int index)
    {
        CurrentUniverse = index;
        ResumeGame();
        SceneManager.LoadScene("Universe" + index);
    }

    public void LoadUniverseFromMenu(int index, bool loadSave = false)
    {
        if (loadSave)
            loadSaveOnNextScene = true;

        PersistentPlayer.DestroyIfExists(immediate: true);
        InventoryManager.DestroyIfExists(immediate: true);
        if (!loadSave)
            PersistentHUD.DestroyIfExists(immediate: true);

        DestroyMainMenuUi();

        if (loadSave && NeedsHudBootstrap(index))
            StartCoroutine(BootstrapHudThenLoadUniverse(index));
        else
            LoadUniverse(index);
    }

    public void LoadAfkReturn()
    {
        SaveManager.SetAfkRunEndpoint();
        LoadUniverseFromMenu(SaveManager.AfkDemoUniverse, loadSave: true);
    }

    static bool NeedsHudBootstrap(int universeIndex)
    {
        if (universeIndex <= 1) return false;

        foreach (var hud in Object.FindObjectsByType<PersistentHUD>(FindObjectsInactive.Include))
        {
            if (hud.gameObject.scene.name == "DontDestroyOnLoad")
                return false;
        }

        return true;
    }

    IEnumerator BootstrapHudThenLoadUniverse(int index)
    {
        IsHudBootstrapping = true;

        var load = SceneManager.LoadSceneAsync("Universe1", LoadSceneMode.Additive);
        while (!load.isDone)
            yield return null;

        yield return null;

        var universeOne = SceneManager.GetSceneByName("Universe1");
        if (universeOne.IsValid())
            yield return SceneManager.UnloadSceneAsync(universeOne);

        IsHudBootstrapping = false;
        LoadUniverse(index);
    }

    static void DestroyMainMenuUi()
    {
        var menus = Object.FindObjectsByType<MainMenuController>(FindObjectsInactive.Include);
        foreach (var menu in menus)
        {
            if (menu == null) continue;
            var root = menu.transform.root.gameObject;

            if (root.scene.name == "DontDestroyOnLoad")
            {
                Object.DestroyImmediate(root);
                continue;
            }

            foreach (Transform child in menu.transform)
                child.gameObject.SetActive(false);
        }
    }

    public void LoadUniverseFromSave(int index)
    {
        loadSaveOnNextScene = true;
        LoadUniverse(index);
    }

    public bool ConsumeLoadSaveFlag()
    {
        if (!loadSaveOnNextScene) return false;
        loadSaveOnNextScene = false;
        return true;
    }

    public void LoadMainMenu() => ReturnToMainMenu();

    public void ReturnToMainMenu()
    {
        ResumeGame();
        CurrentUniverse = 1;
        loadSaveOnNextScene = false;
        CleanupPersistentObjects(immediate: true);
        SceneManager.LoadScene("MainMenu");
    }

    public static void CleanupPersistentObjects(bool immediate = false)
    {
        PersistentPlayer.DestroyIfExists(immediate);
        PersistentHUD.DestroyIfExists(immediate);
        InventoryManager.DestroyIfExists(immediate);
    }
}
