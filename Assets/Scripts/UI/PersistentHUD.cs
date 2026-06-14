using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PersistentHUD : MonoBehaviour
{
    static GameObject hudRoot;

    [SerializeField] GameObject eventSystem;

    void Awake()
    {
        if (hudRoot != null)
        {
            Destroy(gameObject);
            return;
        }

        hudRoot = gameObject;
        DontDestroyOnLoad(gameObject);

        if (eventSystem != null)
            DontDestroyOnLoad(eventSystem);
        else
        {
            var es = FindFirstObjectByType<EventSystem>();
            if (es != null)
                DontDestroyOnLoad(es.gameObject);
        }
    }

    void OnDestroy()
    {
        if (hudRoot == gameObject)
            hudRoot = null;
    }

    public static void DestroyIfExists()
    {
        if (hudRoot == null) return;
        Destroy(hudRoot);
        hudRoot = null;
    }
}
