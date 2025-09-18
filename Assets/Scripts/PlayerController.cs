using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private static readonly int IsJumpingId = Animator.StringToHash("isJumping");
    private static readonly int IsMovingId = Animator.StringToHash("isMoving");

    [Header("Parameters")]
    [SerializeField] private float speedForce = 80f;
    [SerializeField] private float maxSpeed = 35f;
    [SerializeField] private float jumpForce = 500f;
    [SerializeField] private float jumpTime = 0.5f;
    [SerializeField] private float jumpRate = 0.2f;
    [SerializeField] private float dampingFactor = 0.2f;
    [SerializeField] private float coyoteTime = 0.2f;


    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D feet;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Animator animator;

    private Vector2 moveHorizontal;
    private Vector2 moveVertical;
    private bool isOnGround = false;
    private bool isFacingRight = true;
    private float coyoteTimeCounter = 0f;
    private bool isJumpPressed = false;
    private float jumpTimeCounter = 0f;

    void Update()
    {
        // Check if the player is on a valid ground platform
        isOnGround = Physics2D.BoxCast(
            new Vector2(feet.bounds.center.x, feet.bounds.center.y - feet.bounds.extents.y),
            feet.size,
            0f,
            Vector2.down,
            0.1f,
            groundLayer
        );

        // Handle coyote time
        if (isOnGround)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Flip the player based on movement direction
        if (moveHorizontal.x > 0f && !isFacingRight)
        {
            Flip();
        }
        else if (moveHorizontal.x < 0f && isFacingRight)
        {
            Flip();
        }

        // Keep track of button pressed
        if (isJumpPressed)
        {
            jumpTimeCounter -= Time.deltaTime;
        }
        else
        {
            jumpTimeCounter = jumpTime;
        }

        // Update animator parameters
        animator.SetBool(IsMovingId, Mathf.Abs(rb.velocity.x) >= 1f);
        animator.SetBool(IsJumpingId, !isOnGround || isJumpPressed);

    }

    void FixedUpdate()
    {
        // Movement only on x-axis
        if (moveHorizontal != Vector2.zero && Mathf.Abs(rb.velocity.x) <= maxSpeed)
        {
            rb.AddForce(moveHorizontal, ForceMode2D.Impulse);
        }

        // Add opposing force to slow down the player
        if (Mathf.Abs(rb.velocity.x) > 0)
        {
            rb.AddForce(new Vector2(-rb.velocity.x * dampingFactor, 0f), ForceMode2D.Impulse);
        }

        // Jump only on y-axis
        if (moveVertical.y > 0f && isJumpPressed && jumpTimeCounter > 0f)
        {
            rb.AddForce(moveVertical * jumpRate, ForceMode2D.Impulse);
            moveVertical -= moveVertical * jumpRate;
            coyoteTimeCounter = 0f;
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;

        transform.localScale = scale;
    }

    /**
     * Events tied to Update
     */

    void OnMove(InputValue value)
    {
        Vector2 inputVector = value.Get<Vector2>();
        moveHorizontal = speedForce * Time.fixedDeltaTime * new Vector2(inputVector.x, 0f);
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && coyoteTimeCounter > 0f)
        {
            moveVertical = jumpForce * Time.fixedDeltaTime * new Vector2(0f, 1f);
            isJumpPressed = true;
        }
        else
        {
            isJumpPressed = false;
        }
    }
}
