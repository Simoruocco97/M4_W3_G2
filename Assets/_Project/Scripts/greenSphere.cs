using UnityEngine;

public class greenSphere : MonoBehaviour
{
    [SerializeField] private int hp = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LifeController playerLife = other.gameObject.GetComponentInParent<LifeController>();

            if (playerLife != null) playerLife.AddHp(hp);
            Debug.Log($"{other.gameObject.name} si e' curato di {hp} vita!");
        }
    }
}
