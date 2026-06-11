using UnityEngine;

public class CombatController : MonoBehaviour
{
    [SerializeField] GameObject playerProjectilePrefab;
    [SerializeField] float attackRange = 5f;
    [SerializeField] float attackRate = 1f;

    float attackTimer;

    void Update()
    {
        if (GameManager.Instance.IsGamePaused) return;
        attackTimer += Time.deltaTime;
        if (attackTimer < 1f / attackRate) return;
        MonsterController nearest = FindNearestMonster();
        if (nearest == null) return;
        attackTimer = 0f;
        FireAt(nearest.transform.position);
    }

    MonsterController FindNearestMonster()
    {
        MonsterController nearest = null;
        float minDist = attackRange;
        foreach (var mc in FindObjectsByType<MonsterController>(FindObjectsSortMode.None))
        {
            float dist = Vector2.Distance(transform.position, mc.transform.position);
            if (dist < minDist) { minDist = dist; nearest = mc; }
        }
        return nearest;
    }

    void FireAt(Vector3 target)
    {
        int atk = PlayerStats.Instance.BaseATK;
        GameObject proj = Instantiate(playerProjectilePrefab, transform.position, Quaternion.identity);
        proj.GetComponent<ProjectileController>().InitPlayer(transform.position, target, atk);
    }
}
