using UnityEngine;

public class BadFishController : MonoBehaviour
{
    [SerializeField] private int damageHP = 1;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        IDamageable damageable = collider.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            if (isCollected) return;
            isCollected = true;

            damageable.Damage(damageHP);

            Destroy(gameObject);
        }
    }
}
