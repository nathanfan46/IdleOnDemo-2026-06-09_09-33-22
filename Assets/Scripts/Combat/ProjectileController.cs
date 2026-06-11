using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    float damage;
    Vector2 direction;
    float speed = 8f;
    bool isEnemyProjectile;

    public void InitPlayer(Vector3 from, Vector3 to, int damage)
    {
        this.damage = damage;
        direction = (to - from).normalized;
        isEnemyProjectile = false;
        Destroy(gameObject, 3f);
    }

    public void InitEnemy(Vector3 from, Vector3 to, float damage)
    {
        this.damage = damage;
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
            PlayerStats.Instance.TakeDamage(Mathf.RoundToInt(damage));
            Destroy(gameObject);
        }
        else if (!isEnemyProjectile && other.CompareTag("Monster"))
        {
            other.GetComponent<MonsterController>()?.TakeDamage(Mathf.RoundToInt(damage));
            Destroy(gameObject);
        }
    }
}
