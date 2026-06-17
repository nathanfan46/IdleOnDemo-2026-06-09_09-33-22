using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    const float AFKMinSecondsToShow = (float)SaveManager.AfkReturnMinSeconds;
    const float AutoSaveInterval = 5f;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern void IdleOn_RegisterPageHideSave();
#endif

    public bool IsGamePaused { get; private set; }
    public int CurrentUniverse { get; private set; } = 1;
    public bool IsHudBootstrapping { get; private set; }

    bool loadSaveOnNextScene;
    int pendingContinueUniverse;
    float autoSaveTimer;
    AFKResult pendingAfkResult;
    bool hasPendingAfkResult;
    bool afkCollectPending;

    public bool IsAfkCollectPending => afkCollectPending;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Application.quitting += OnApplicationQuitting;
        RegisterWebPageHideSave();
    }

    void OnDestroy()
    {
        Application.quitting -= OnApplicationQuitting;
    }

    void OnApplicationQuitting()
    {
        SaveProgress(recordExitTime: true);
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveProgress(recordExitTime: true);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            SaveProgress(recordExitTime: true);
    }

    void Update()
    {
        if (IsGamePaused) return;

        autoSaveTimer += Time.unscaledDeltaTime;
        if (autoSaveTimer < AutoSaveInterval) return;

        autoSaveTimer = 0f;
        SaveProgress(recordExitTime: false);
    }

    public void SaveProgress(bool recordExitTime)
    {
        if (recordExitTime)
            SaveManager.SaveExitTime();
        SaveCurrentProgressIfInUniverse();
    }

    public void OnWebPageHide()
    {
        SaveProgress(recordExitTime: true);
    }

    void RegisterWebPageHideSave()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { IdleOn_RegisterPageHideSave(); }
        catch (System.Exception ex) { Debug.LogWarning("WebGL page-hide save hook unavailable: " + ex.Message); }
#endif
    }

    void SaveCurrentProgressIfInUniverse()
    {
        if (IsHudBootstrapping) return;

        string sceneName = SceneManager.GetActiveScene().name;
        if (!sceneName.StartsWith("Universe")) return;
        if (PlayerStats.Instance == null) return;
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
        EnsureSingleGlobalLight2D();

        if (TryParseUniverse(scene.name, out int universe))
            CurrentUniverse = universe;

        if (!scene.name.StartsWith("Universe")) return;

        EnsureGameCamera();
        PlayerStats.ReconcileInstance();
        StartCoroutine(ProcessAFKRewards());
        StartCoroutine(SaveAfterUniverseReady());
        StartCoroutine(FinishContinueSetup(scene.name));

        if (HUDController.Instance != null && AutoController.Instance != null)
            HUDController.Instance.SetAutoMode(AutoController.Instance.IsAutoOn);
    }

    IEnumerator FinishContinueSetup(string sceneName)
    {
        if (!TryParseUniverse(sceneName, out int universe))
            yield break;
        if (!ShouldApplyContinueSetup(universe))
            yield break;

        for (int i = 0; i < 120 && PlayerStats.Instance == null; i++)
            yield return null;

        var stats = PlayerStats.Instance;
        if (stats == null)
            yield break;

        int savedWave = SaveManager.GetSavedWave();
        stats.ApplyContinueCatchUp(universe, savedWave);
        if (!afkCollectPending)
            HUDController.Instance?.SetAutoMode(true);
    }

    bool ShouldApplyContinueSetup(int universe)
    {
        if (pendingContinueUniverse <= 0) return false;
        if (universe != pendingContinueUniverse) return false;
        pendingContinueUniverse = 0;
        return true;
    }

    IEnumerator SaveAfterUniverseReady()
    {
        for (int i = 0; i < 120 && PlayerStats.Instance == null; i++)
            yield return null;

        for (int i = 0; i < 120 && WaveManager.Instance == null; i++)
            yield return null;

        var waveManager = WaveManager.Instance;
        if (waveManager != null)
        {
            for (int i = 0; i < 120 && !waveManager.IsRunInitialized; i++)
                yield return null;
        }

        SaveProgress(recordExitTime: false);
    }

    static void EnsureSingleGlobalLight2D()
    {
        GameObject keeper = null;
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (!scene.IsValid()) continue;

            foreach (var root in scene.GetRootGameObjects())
                DestroyDuplicateGlobalLights(root, ref keeper);
        }
    }

    static void DestroyDuplicateGlobalLights(GameObject go, ref GameObject keeper)
    {
        if (go.name == "Global Light 2D")
        {
            if (keeper == null)
                keeper = go;
            else
                Object.Destroy(go);
        }

        for (int i = 0; i < go.transform.childCount; i++)
            DestroyDuplicateGlobalLights(go.transform.GetChild(i).gameObject, ref keeper);
    }

    IEnumerator ProcessAFKRewards()
    {
        if (!SaveManager.HasExitTime())
            yield break;

        bool showAfkPopup = hasPendingAfkResult
            || SaveManager.GetAFKSeconds() > AFKMinSecondsToShow;
        if (showAfkPopup)
            BeginAfkCollectPending();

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
        if (seconds <= AFKMinSecondsToShow && !hasPendingAfkResult)
        {
            SaveManager.ClearExitTime();
            if (showAfkPopup)
                CompleteAfkCollect();
            yield break;
        }

        var stats = PlayerStats.Instance;
        if (stats == null)
        {
            if (showAfkPopup)
                CompleteAfkCollect();
            yield break;
        }

        AFKResult result = hasPendingAfkResult
            ? pendingAfkResult
            : AFKManager.Calculate(
                SaveManager.GetSavedLevel(),
                seconds,
                SaveManager.GetSavedUniverse(),
                SaveManager.GetSavedWave());

        hasPendingAfkResult = false;

        if (result.XP > 0)
            stats.GainXP(result.XP);

        if (InventoryManager.Instance != null)
        {
            if (result.SilverAsteroids > 0)
                InventoryManager.Instance.AddResource(ResourceKind.Silver, result.SilverAsteroids);
            if (result.RedAsteroids > 0)
                InventoryManager.Instance.AddResource(ResourceKind.Red, result.RedAsteroids);
        }

        SaveManager.ClearExitTime();
        AFKPopupUI.Show(result);
    }

    public void ContinueFromAfk()
    {
        BeginAfkCollectPending();

        float seconds = (float)SaveManager.GetAFKSeconds();
        int universe = SaveManager.GetSavedUniverse();
        int wave = SaveManager.GetSavedWave();

        var progress = AFKManager.SimulateWaveProgress(universe, wave, seconds, guaranteeMinimumWave: true);
        pendingAfkResult = AFKManager.Calculate(
            SaveManager.GetSavedLevel(),
            seconds,
            universe,
            wave,
            guaranteeMinimumWave: true);
        hasPendingAfkResult = true;

        SaveManager.ApplyAfkWaveProgress(progress);
        LoadUniverseFromMenu(progress.Universe, loadSave: true);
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

    public void BeginAfkCollectPending()
    {
        afkCollectPending = true;
        PauseGame();
    }

    public void CompleteAfkCollect()
    {
        afkCollectPending = false;
        ResumeGame();
    }

    public void LoadUniverse(int index)
    {
        CurrentUniverse = index;
        if (afkCollectPending)
            PauseGame();
        else
            ResumeGame();
        SceneManager.LoadScene("Universe" + index);
    }

    public void LoadUniverseFromMenu(int index, bool loadSave = false)
    {
        if (loadSave)
        {
            loadSaveOnNextScene = true;
            pendingContinueUniverse = index;
        }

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

    public void LoadAfkReturn() => ContinueFromAfk();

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

        var load = SceneManager.LoadSceneAsync("Universe1", LoadSceneMode.Single);
        while (!load.isDone)
            yield return null;

        yield return null;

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
        pendingContinueUniverse = index;
        LoadUniverse(index);
    }

    public bool ConsumeLoadSaveFlag()
    {
        if (!loadSaveOnNextScene) return false;
        if (!TryParseUniverse(SceneManager.GetActiveScene().name, out int universe))
            return false;
        if (universe != pendingContinueUniverse)
            return false;

        loadSaveOnNextScene = false;
        return true;
    }

    public void LoadMainMenu() => ReturnToMainMenu();

    public void ReturnToMainMenu()
    {
        afkCollectPending = false;
        ResumeGame();
        CurrentUniverse = 1;
        loadSaveOnNextScene = false;
        pendingContinueUniverse = 0;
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
