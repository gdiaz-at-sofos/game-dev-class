using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{

    [Header("Parameters")]
    [SerializeField] private float speedForce = 20f;
    [SerializeField] private int damageHP = 1;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Fire(Vector3 position, Vector2 direction, int gunDamage)
    {
        // Apply force to the bullet in the specified direction
        Vector2 moveForce = speedForce * direction.normalized;
        rb.AddForce(moveForce, ForceMode2D.Impulse);

        // Set the bullet's position
        transform.position = position;

        // Set the damage
        damageHP = gunDamage;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        IDamageable damageable = collider.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            damageable.Damage(damageHP);
        }

        rb.velocity = Vector2.zero;
        BulletManager.Instance.Return(this);
    }
}
