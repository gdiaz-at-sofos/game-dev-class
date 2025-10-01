using UnityEngine;

public class PlayerHPController : HealthController
{
    public static event System.Action<int, int> OnHPChanged;

    void Start()
    {
        OnHPChanged?.Invoke(entityHP, maxHP);
    }

    public override void Heal(int hitPoints)
    {
        base.Heal(hitPoints);
        OnHPChanged?.Invoke(entityHP, maxHP);
    }

    public override void Damage(int hitPoints)
    {
        base.Damage(hitPoints);
        OnHPChanged?.Invoke(entityHP, maxHP);
    }

    public override void Die()
    {
        GameManager.Instance.LoseLevel();
    }
}
