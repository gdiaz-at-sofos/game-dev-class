using UnityEngine;

public class HealthController : MonoBehaviour, IHealable, IDamageable
{
    [SerializeField] private int entityHP = 100;
    [SerializeField] private int maxHP = 100;

    public static event System.Action<int> OnHPChanged;

    void Start()
    {
        OnHPChanged?.Invoke(entityHP);
    }

    public void Heal(int hitPoints)
    {
        entityHP = Mathf.Min(entityHP + hitPoints, maxHP);
        OnHPChanged?.Invoke(entityHP);
    }

    public void Damage(int hitPoints)
    {
        entityHP -= hitPoints;
        OnHPChanged?.Invoke(entityHP);

        if (entityHP <= 0)
        {
            Die();
        }
    }

    public int GetMaxHP()
    {
        return maxHP;
    }

    private void Die()
    {
        Destroy(gameObject);
        Debug.Log($"{gameObject.name} has died.");
    }
}
