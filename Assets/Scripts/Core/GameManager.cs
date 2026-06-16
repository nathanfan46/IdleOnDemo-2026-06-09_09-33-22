using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGamePaused { get; private set; }
    public int CurrentUniverse { get; private set; } = 1;

    bool loadSaveOnNextScene;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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

        if (HUDController.Instance != null && AutoController.Instance != null)
            HUDController.Instance.SetAutoMode(AutoController.Instance.IsAutoOn);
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
        CleanupPersistentObjects(immediate: true);
        DestroyMainMenuUi();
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
