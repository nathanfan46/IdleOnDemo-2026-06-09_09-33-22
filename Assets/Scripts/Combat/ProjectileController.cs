using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    float atkOrDamage;
    Vector2 direction;
    float speed = 8f;
    bool isEnemyProjectile;

    public bool IsEnemyProjectile => isEnemyProjectile;

    public void InitPlayer(Vector3 from, Vector3 to, int totalAtk)
    {
        atkOrDamage = totalAtk;
        direction = (to - from).normalized;
        isEnemyProjectile = false;
        Destroy(gameObject, 3f);
    }

    public void InitEnemy(Vector3 from, Vector3 to, float damage)
    {
        atkOrDamage = damage;
        direction = (to - from).normalized;
        speed = 4f;
        isEnemyProjectile = true;
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isEnemyProjectile && other.CompareTag("Player"))
        {
            PlayerStats.Instance.TakeDamage(Mathf.RoundToInt(atkOrDamage));
            Destroy(gameObject);
        }
        else if (!isEnemyProjectile && other.CompareTag("Monster"))
        {
            var mc = other.GetComponent<MonsterController>();
            if (mc != null)
            {
                int dmg = CombatFormulas.CalcPlayerProjectileDamage(Mathf.RoundToInt(atkOrDamage), mc.Defense);
                mc.TakeDamage(dmg);
            }
            Destroy(gameObject);
        }
    }
}
