using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class AsteroidNode : MonoBehaviour
{
    [SerializeField] ResourceKind resourceKind = ResourceKind.Silver;
    [SerializeField] float respawnCooldown = 8f;
    [SerializeField] int dropMin = 1;
    [SerializeField] int dropMax = 3;
    [SerializeField] float dropSpawnStagger = 0.12f;

    float cooldownTimer;
    bool onCooldown;
    bool isYielding;
    SpriteRenderer sr;
    Color baseColor;

    public bool IsMineable => !onCooldown && !isYielding;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr != null ? sr.color : Color.white;

        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused)
            return;

        if (!onCooldown) return;

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            onCooldown = false;
            if (sr != null) sr.color = baseColor;
        }
    }

    void OnTriggerEnter2D(Collider2D other) => TryMineFromPlayer(other);

    void OnTriggerStay2D(Collider2D other) => TryMineFromPlayer(other);

    void TryMineFromPlayer(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!IsMineable) return;
        StartCoroutine(YieldDrops());
    }

    IEnumerator YieldDrops()
    {
        isYielding = true;
        onCooldown = true;
        cooldownTimer = respawnCooldown;
        if (sr != null) sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0.3f);

        if (WaveManager.Instance != null)
        {
            int count = Random.Range(dropMin, dropMax + 1);
            for (int i = 0; i < count; i++)
            {
                SpawnDrop();
                if (dropSpawnStagger > 0f && i < count - 1)
                    yield return new WaitForSeconds(dropSpawnStagger);
            }
        }

        isYielding = false;
    }

    void SpawnDrop()
    {
        Vector2 nodePos = transform.position;
        Vector2 offset = Random.insideUnitCircle * Random.Range(0.45f, 0.85f);
        Vector3 spawnPos = nodePos + offset;
        WaveManager.Instance.SpawnResourceLoot(spawnPos, resourceKind);
    }
}
