using UnityEngine;

public class PersistentPlayer : MonoBehaviour
{
    static GameObject playerRoot;

    void Awake()
    {
        if (playerRoot != null)
        {
            Destroy(gameObject);
            return;
        }

        playerRoot = gameObject;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (playerRoot == gameObject)
            playerRoot = null;
    }

    public static void DestroyIfExists(bool immediate = false)
    {
        if (playerRoot == null) return;
        if (immediate || !Application.isPlaying)
            Object.DestroyImmediate(playerRoot);
        else
            Object.Destroy(playerRoot);
        playerRoot = null;
    }
}
