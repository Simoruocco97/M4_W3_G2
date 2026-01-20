using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private int bulletDamage = 20;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            var enemyLife = collision.gameObject.GetComponent<LifeController>();
            if (enemyLife != null) enemyLife.TakeDamage(bulletDamage);
            Destroy(gameObject);
        }
    }
}
