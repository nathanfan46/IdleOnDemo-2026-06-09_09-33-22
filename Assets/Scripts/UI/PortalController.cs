using UnityEngine;

public class PortalController : MonoBehaviour
{
    [SerializeField] float gracePeriod = 1.5f;
    [Tooltip("Fraction of portal visual radius — fly into the center, not just the glow edge.")]
    [SerializeField, Range(0.25f, 0.9f)] float activationFraction = 0.55f;

    SpriteRenderer spriteRenderer;
    float spawnTime;
    bool triggered;

    void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

    void Start() => spawnTime = Time.time;

    void Update()
    {
        if (triggered) return;
        if (Time.time - spawnTime < gracePeriod) return;
        if (GameResultUI.Instance != null && GameResultUI.Instance.IsGameEnded) return;
        if (GameManager.Instance != null
            && (GameManager.Instance.IsGamePaused || GameManager.Instance.IsAfkCollectPending))
            return;

        Transform player = FindPlayerTransform();
        if (player == null) return;
        if (!IsPlayerInActivationZone(player.position)) return;

        Activate();
    }

    static Transform FindPlayerTransform()
    {
        if (PlayerStats.Instance != null)
            return PlayerStats.Instance.transform;

        var player = GameObject.FindGameObjectWithTag("Player");
        return player != null ? player.transform : null;
    }

    bool IsPlayerInActivationZone(Vector3 playerPos)
    {
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            Bounds bounds = spriteRenderer.bounds;
            float radius = Mathf.Min(bounds.extents.x, bounds.extents.y) * activationFraction;
            return Vector2.Distance(bounds.center, playerPos) <= radius;
        }

        float scale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
        float radiusFallback = 0.35f * scale * activationFraction;
        return Vector2.Distance(transform.position, playerPos) <= radiusFallback;
    }

    void Activate()
    {
        if (GameManager.Instance == null) return;

        triggered = true;

        int next = GameManager.Instance.CurrentUniverse + 1;
        if (next > 3)
        {
            GameResultUI.Instance?.ShowVictory();
            return;
        }

        SaveManager.Save(PlayerStats.Instance, InventoryManager.Instance, next, 0);
        GameManager.Instance.LoadUniverse(next);
    }
}
