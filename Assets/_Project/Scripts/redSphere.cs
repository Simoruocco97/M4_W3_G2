using UnityEngine;

public class redSphere : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LifeController playerLife = other.gameObject.GetComponentInParent<LifeController>();

            if (playerLife != null) playerLife.TakeDamage(damage);
            Debug.Log($"{other.gameObject.name} ha preso {damage} danni!");
        }
    }
}
