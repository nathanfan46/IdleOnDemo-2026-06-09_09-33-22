using UnityEngine;

public class PersistentHUD : MonoBehaviour
{
    static GameObject hudRoot;

    void Awake()
    {
        if (!Application.isPlaying)
            return;

        if (!gameObject.scene.name.StartsWith("Universe"))
            return;

        if (hudRoot != null)
        {
            Destroy(gameObject);
            return;
        }

        hudRoot = gameObject;
        DontDestroyOnLoad(gameObject);

        if (GetComponent<AFKPopupUI>() == null)
            gameObject.AddComponent<AFKPopupUI>();
        if (GetComponent<LeaveConfirmPopupUI>() == null)
            gameObject.AddComponent<LeaveConfirmPopupUI>();
    }

    void OnDestroy()
    {
        if (hudRoot == gameObject)
            hudRoot = null;
    }

    public static void DestroyIfExists(bool immediate = false)
    {
        if (hudRoot == null) return;
        if (immediate || !Application.isPlaying)
            Object.DestroyImmediate(hudRoot);
        else
            Object.Destroy(hudRoot);
        hudRoot = null;
    }
}
