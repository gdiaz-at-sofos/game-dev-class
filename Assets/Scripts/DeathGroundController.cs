using UnityEngine;

public class DeathGroundController : MonoBehaviour
{
    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        IDamageable damageable = collider.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            if (isTriggered) return;
            isTriggered = true;

            damageable.Damage(damageable.GetMaxHP());

            Destroy(gameObject);
        }
    }
}
