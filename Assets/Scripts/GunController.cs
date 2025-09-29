using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform muzzle;

    [Header("Parameters")]
    // [SerializeField] private float forceMultiplier = 1f;
    [SerializeField] private float shootCooldown = 0.55f;

    // NOTE: Thinking about this initial value. Don't want to set it to a constant like infinity
    private float lastShootTime = -0.55f;

    public void Shoot()
    {
        // Don't shoot if the gun is still in cooldown and the aiming animation is still playing
        if (Time.time - lastShootTime < shootCooldown)
        {
            return;
        }


        Vector2 direction = GetComponentInParent<PlayerController>().IsFacingRight ? Vector2.right : Vector2.left;
        Bullet bullet = BulletManager.Instance.Get();
        bullet.Fire(muzzle.position, direction);

        lastShootTime = Time.time;
    }
}
