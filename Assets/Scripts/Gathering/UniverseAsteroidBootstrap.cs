using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class UniverseAsteroidBootstrap : MonoBehaviour
{
    [SerializeField] GameObject silverAsteroidPrefab;
    [SerializeField] GameObject redAsteroidPrefab;

    void Awake()
    {
        silverAsteroidPrefab ??= LoadPrefab("SilverAsteroidNode");
        redAsteroidPrefab ??= LoadPrefab("RedAsteroidNode");
    }

    void Start()
    {
        if (silverAsteroidPrefab == null || redAsteroidPrefab == null) return;

        switch (SceneManager.GetActiveScene().name)
        {
            case "Universe1":
                Spawn(silverAsteroidPrefab, new Vector2(1.6f, 2.5f), new Vector2(-1.6f, -2.5f));
                break;
            case "Universe2":
                Spawn(redAsteroidPrefab, new Vector2(-1.6f, 2.5f), new Vector2(1.6f, -2.5f));
                break;
            case "Universe3":
                Spawn(silverAsteroidPrefab, new Vector2(1.6f, 2.5f), new Vector2(-1.6f, -2.5f));
                Spawn(redAsteroidPrefab, new Vector2(-1.6f, 2.5f), new Vector2(1.6f, -2.5f));
                break;
        }
    }

    static void Spawn(GameObject prefab, params Vector2[] positions)
    {
        foreach (var pos in positions)
            Instantiate(prefab, pos, Quaternion.identity);
    }

    static GameObject LoadPrefab(string name)
    {
#if UNITY_EDITOR
        var editorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{name}.prefab");
        if (editorPrefab != null) return editorPrefab;
#endif
        return Resources.Load<GameObject>($"Asteroids/{name}");
    }
}
