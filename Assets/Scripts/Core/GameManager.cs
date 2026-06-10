using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGamePaused { get; private set; }
    public int CurrentUniverse { get; private set; } = 1;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PauseGame() { IsGamePaused = true; Time.timeScale = 0f; }
    public void ResumeGame() { IsGamePaused = false; Time.timeScale = 1f; }

    public void LoadUniverse(int index)
    {
        CurrentUniverse = index;
        ResumeGame();
        SceneManager.LoadScene("Universe" + index);
    }

    public void LoadMainMenu()
    {
        ResumeGame();
        SceneManager.LoadScene("MainMenu");
    }
}
