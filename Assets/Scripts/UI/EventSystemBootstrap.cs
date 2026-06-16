using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// One EventSystem for the whole game. Creates one if the loaded scene has none.
/// </summary>
public static class EventSystemBootstrap
{
    static GameObject root;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Ensure();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Ensure();

    static void Ensure()
    {
        if (root == null)
        {
            var existing = Object.FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include);
            if (existing != null)
            {
                root = existing.gameObject;
                Object.DontDestroyOnLoad(root);
            }
            else
            {
                root = new GameObject("EventSystem");
                root.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                root.AddComponent<InputSystemUIInputModule>();
#else
                root.AddComponent<StandaloneInputModule>();
#endif
                Object.DontDestroyOnLoad(root);
            }
        }

        var all = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
        foreach (var es in all)
        {
            if (es.gameObject == root) continue;
            Object.Destroy(es.gameObject);
        }
    }
}
