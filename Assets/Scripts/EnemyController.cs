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

    private enum State { Patrolling, Chasing, Attacking };
    private State currentState = State.Patrolling;
    private Vector3 targetPosition;

    public bool IsFacingRight => isFacingRight;

    private void OnEnable()
    {
        detector.OnPlayerDetected += TargetPositionRecieved;
    }

    private void OnDisable()
    {
        detector.OnPlayerDetected -= TargetPositionRecieved;
    }

    void Update()
    {
        // State machine
        if (currentState == State.Patrolling)
        {
            isMoving = true;
            isAiming = false;
            isShooting = false;
            Patrol();
        }
        else if (currentState == State.Chasing)
        {
            if (IsTargetInRange(targetPosition))
            {
                currentState = State.Attacking;
            }
            else
            {
                isMoving = true;
                isAiming = false;
                isShooting = false;
                MoveToTarget(targetPosition);
            }
        }
        else if (currentState == State.Attacking)
        {
            if (!IsTargetInRange(targetPosition))
            {
                currentState = State.Chasing;
            }
            else
            {
                moveHorizontal = Vector2.zero;
                isMoving = false;
                isAiming = true;
                isShooting = true;
                AttackTarget(targetPosition);
            }
        }

        // Update animator parameters
        animator.SetBool(IsMovingId, isMoving);

        animator.SetBool(IsAimingId, isAiming);

        animator.SetBool(IsShootingId, isShooting);

        // Flip the sprite based on movement and aiming direction
        if (moveHorizontal.x > 0f && !isFacingRight)
        {
            Flip();
        }
        else if (moveHorizontal.x < 0f && isFacingRight)
        {
            Flip();
        }

    }

    void FixedUpdate()
    {
        // Movement only on x-axis
        if (moveHorizontal != Vector2.zero && Mathf.Abs(rb.velocity.x) <= maxSpeed)
        {
            rb.AddForce(moveHorizontal, ForceMode2D.Impulse);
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

    public void CollisionDetected()
    {
        Flip();
    }

    void Patrol()
    {
        moveHorizontal = speedForce * Time.fixedDeltaTime * (isFacingRight ? Vector2.right : Vector2.left);
    }

    void TargetPositionRecieved(GameObject target)
    {
        targetPosition = target.transform.position;
        if (currentState != State.Attacking)
        {
            currentState = State.Chasing;
        }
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

    void AttackTarget(Vector3 targetPosition)
    {
        gun.Shoot();
    }
}
