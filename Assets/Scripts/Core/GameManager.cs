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

        if (AutoController.Instance != null && AutoController.Instance.IsAutoOn)
            Object.FindFirstObjectByType<HUDController>()?.SetAutoMode(true);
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
        SceneManager.sceneLoaded -= FinishReturnToMainMenu;
        SceneManager.sceneLoaded += FinishReturnToMainMenu;
        SceneManager.LoadScene("MainMenu");
    }

    public static void CleanupPersistentObjects()
    {
        PersistentPlayer.DestroyIfExists();
        PersistentHUD.DestroyIfExists();
    }

    static void FinishReturnToMainMenu(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu") return;
        SceneManager.sceneLoaded -= FinishReturnToMainMenu;
        CleanupPersistentObjects();
    }
}
