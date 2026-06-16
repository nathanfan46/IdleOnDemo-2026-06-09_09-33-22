using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [SerializeField] WaveDefinition[] waves;
    [SerializeField] GameObject monsterPrefab;
    [SerializeField] GameObject lootPrefab;
    [SerializeField] GameObject xpOrbPrefab;
    [SerializeField] GameObject enemyProjectilePrefab;
    [SerializeField] GameObject portalPrefab;
    [SerializeField] ConsumableDefinition defaultHpPotion;

    int currentWaveIndex = 0;
    List<MonsterController> activeMonsters = new();
    bool waveInProgress = false;
    GameObject activePortal;

    public bool PortalIsOpen => activePortal != null;
    public Transform PortalTransform => activePortal != null ? activePortal.transform : null;
    public ConsumableDefinition DefaultHpPotion => defaultHpPotion;

    void Awake() { Instance = this; }

    void Start() => StartCoroutine(StartWave(0));

    IEnumerator StartWave(int index)
    {
        if (waves == null || waves.Length == 0) yield break;
        if (index >= waves.Length)
        {
            HUDController.Instance?.SetWaveText(waves.Length, waves.Length);
            SpawnPortal();
            yield break;
        }
        HUDController.Instance?.SetWaveText(index + 1, waves.Length);
        yield return new WaitForSeconds(2f);
        waveInProgress = true;
        WaveDefinition wave = waves[index];
        if (wave.enemies == null) yield break;
        foreach (WaveEntry entry in wave.enemies)
        {
            if (entry.monster == null) continue;
            for (int i = 0; i < entry.count; i++)
            {
                SpawnMonster(entry.monster, wave.statMultiplier);
                yield return new WaitForSeconds(wave.spawnInterval);
            }
        }
    }

    void SpawnMonster(MonsterDefinition def, float mult)
    {
        Vector2 spawnPos = GetRandomSpawnPoint();
        GameObject obj = Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
        var mc = obj.GetComponent<MonsterController>();
        mc.Init(def, mult);
        activeMonsters.Add(mc);
    }

    Vector2 GetRandomSpawnPoint()
    {
        Vector2 bounds = GetPlayAreaHalfExtents();
        int edge = Random.Range(0, 4);
        return edge switch
        {
            0 => new Vector2(Random.Range(-bounds.x, bounds.x), bounds.y + 1f),
            1 => new Vector2(-bounds.x - 1f, Random.Range(-bounds.y, bounds.y)),
            2 => new Vector2(bounds.x + 1f, Random.Range(-bounds.y, bounds.y)),
            _ => new Vector2(Random.Range(-bounds.x, bounds.x), -bounds.y - 1f),
        };
    }

    static Vector2 GetPlayAreaHalfExtents()
    {
        if (PlayAreaController.Instance != null)
            return PlayAreaController.Instance.HalfExtents;

        Camera cam = Camera.main;
        if (cam == null)
            cam = Object.FindAnyObjectByType<Camera>();

        if (cam != null)
        {
            float depth = -cam.transform.position.z;
            Vector3 bl = cam.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
            Vector3 tr = cam.ViewportToWorldPoint(new Vector3(1f, 1f, depth));
            return new Vector2(
                Mathf.Max(Mathf.Abs(bl.x), Mathf.Abs(tr.x)),
                Mathf.Max(Mathf.Abs(bl.y), Mathf.Abs(tr.y)));
        }

        // Portrait play area fallback (ortho size 5, dock inset ~22%)
        return new Vector2(2.2f, 3.5f);
    }

    public void OnMonsterDied(MonsterController mc)
    {
        activeMonsters.Remove(mc);
        if (activeMonsters.Count == 0 && waveInProgress)
        {
            waveInProgress = false;
            currentWaveIndex++;
            StartCoroutine(StartWave(currentWaveIndex));
        }
    }

    public void SpawnLoot(Vector3 pos, LootEntry entry)
    {
        if (lootPrefab == null) return;
        GameObject obj = Instantiate(lootPrefab, pos, Quaternion.identity);
        obj.GetComponent<LootController>().Init(entry);
    }

    public void SpawnXPOrb(Vector3 pos, int xp)
    {
        if (xpOrbPrefab == null) return;
        GameObject obj = Instantiate(xpOrbPrefab, pos, Quaternion.identity);
        obj.GetComponent<LootController>().InitXP(xp);
    }

    public void SpawnEnemyProjectile(Vector3 from, Vector3 to, float damage)
    {
        if (enemyProjectilePrefab == null) return;
        GameObject obj = Instantiate(enemyProjectilePrefab, from, Quaternion.identity);
        obj.GetComponent<ProjectileController>().InitEnemy(from, to, damage);
    }

    void SpawnPortal()
    {
        if (portalPrefab == null) return;
        activePortal = Instantiate(portalPrefab, Vector3.zero, Quaternion.identity);
    }
}
