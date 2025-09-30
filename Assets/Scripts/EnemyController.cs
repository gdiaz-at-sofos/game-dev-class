using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private static readonly int IsMovingId = Animator.StringToHash("isMoving");
    private static readonly int IsAimingId = Animator.StringToHash("isAiming");
    private static readonly int IsShootingId = Animator.StringToHash("isShooting");

    [Header("Parameters")]
    [SerializeField] private float speedForce = 80f;
    [SerializeField] private float maxSpeed = 35f;
    [SerializeField] private float dampingFactor = 0.2f;
    [SerializeField] private float attackRange = 5f;


    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private GunController gun;
    [SerializeField] private DetectorController detector;

    private Vector2 moveHorizontal;
    private bool isFacingRight = true;
    private bool isMoving = false;
    private bool isAiming = false;
    private bool isShooting = false;

    public bool IsFacingRight => isFacingRight;

    private void OnEnable()
    {
        detector.OnPlayerDetected += AttackTarget;
    }

    private void OnDisable()
    {
        detector.OnPlayerDetected -= AttackTarget;
    }

    void Update()
    {
        // Flip the sprite based on movement and aiming direction
        if (moveHorizontal.x > 0f && !isFacingRight)
        {
            Flip();
        }
        else if (moveHorizontal.x < 0f && isFacingRight)
        {
            Flip();
        }


        // Update animator parameters
        isMoving = Mathf.Abs(rb.velocity.x) >= 1f;
        animator.SetBool(IsMovingId, isMoving);

        // Keep shooting while the button is pressed and the entity is aiming
        if (isShooting && isAiming)
        {
            gun.Shoot();
        }
    }

    void FixedUpdate()
    {
        if (!isAiming)
        {
            // Movement only on x-axis
            if (moveHorizontal != Vector2.zero && Mathf.Abs(rb.velocity.x) <= maxSpeed)
            {
                rb.AddForce(moveHorizontal, ForceMode2D.Impulse);
            }
        }

        // Add opposing force to slow down the entity
        if (Mathf.Abs(rb.velocity.x) > 0)
        {
            rb.AddForce(new Vector2(-rb.velocity.x * dampingFactor, 0f), ForceMode2D.Impulse);
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;

        transform.localScale = scale;
    }

    bool IsTargetInRange(Vector3 targetPosition)
    {
        return Vector3.Distance(transform.position, targetPosition) <= attackRange;
    }

    void MoveToTarget(Vector3 targetPosition)
    {
        Vector2 direction = (targetPosition - transform.position).normalized;
        moveHorizontal = speedForce * Time.fixedDeltaTime * new Vector2(direction.x, 0f);
    }

    void AttackTarget(GameObject target)
    {
        Vector3 targetPosition = target.transform.position;
        bool isTargetInRange = IsTargetInRange(targetPosition);

        // If the target is out of range
        if (!isTargetInRange)
        {
            // Move towards the target
            MoveToTarget(targetPosition);
        }

        // Aim at the target
        isAiming = isTargetInRange;
        animator.SetBool(IsAimingId, isAiming);

        // Shoot at the target
        isShooting = isTargetInRange;
        animator.SetBool(IsShootingId, isShooting);


    }
}
