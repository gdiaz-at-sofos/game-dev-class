using UnityEngine;

// TODO: Reeeally not a fan of this whole logic
public class ColliderController : MonoBehaviour
{
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private LayerMask collisionLayer;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & collisionLayer) != 0)
        {
            enemyController.CollisionDetected();
        }
    }
}
