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

    public static void DestroyIfExists()
    {
        if (playerRoot == null) return;
        Destroy(playerRoot);
        playerRoot = null;
    }
}
