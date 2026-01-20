using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [Header("HP Settings")]
    [SerializeField] private int maxHp = 100;
    [SerializeField] private int minHp = 0;
    [SerializeField] private int currentHp;
    [SerializeField] private bool fullHpOnStart = false;

    [Header("Unity Events")]
    [SerializeField] private UnityEvent<int, int> onHpChange;
    [SerializeField] private UnityEvent onDefeat;

    private void Awake()
    {
        if (fullHpOnStart) SetHp(maxHp);
        else SetHp(currentHp);

        if (currentHp <= 0) DestroyIfDead();
    }

    public int GetMaxHp()
    {
        return maxHp;
    }

    public int GetMinHp()
    {
        return minHp;
    }

    public int GetHp()
    {
        return currentHp;
    }

    public void SetHp(int hp)
    {
        currentHp = Mathf.Clamp(hp, minHp, maxHp);
        onHpChange.Invoke(currentHp, maxHp);
        Debug.Log($"{gameObject.name} ha {GetHp()} Hp");
    }

    public void AddHp(int heal)
    {
        if (heal < 0) heal = 0;
        SetHp(currentHp + heal);
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0) damage = 0;
        SetHp(currentHp - damage);
        DestroyIfDead();
    }

    private void DestroyIfDead()
    {
        if (GetHp() <= 0)
        {
            Destroy(gameObject);
            onDefeat.Invoke();
        }
    }
}