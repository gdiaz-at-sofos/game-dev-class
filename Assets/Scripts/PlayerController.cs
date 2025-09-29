using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private static readonly int IsMovingId = Animator.StringToHash("isMoving");
    private static readonly int IsAimingId = Animator.StringToHash("isAiming");
    private static readonly int IsShootingId = Animator.StringToHash("isShooting");

    [Header("Parameters")]
    [SerializeField] private float speedForce = 80f;
    [SerializeField] private float maxSpeed = 35f;
    [SerializeField] private float dampingFactor = 0.2f;


    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private GunController gun;
    [SerializeField] private Camera playerCamera;

    private Vector2 moveHorizontal;
    private bool isFacingRight = true;
    private bool isMoving = false;
    private bool isAiming = false;
    private bool isShooting = false;

    public bool IsFacingRight => isFacingRight;

    void Update()
    {
        // Flip the player based on movement and aiming direction
        if (!isAiming)
        {

            if (moveHorizontal.x > 0f && !isFacingRight)
            {
                Flip();
            }
            else if (moveHorizontal.x < 0f && isFacingRight)
            {
                Flip();
            }
        }
        else
        {
            Vector3 cursorPosition = playerCamera.ScreenToWorldPoint(Input.mousePosition);
            if (cursorPosition.x > transform.position.x && !isFacingRight)
            {
                Flip();
                // NOTE: Don't think this is the actual answer
                OffsetXPos();
            }
            else if (cursorPosition.x < transform.position.x && isFacingRight)
            {
                Flip();
                OffsetXPos();
            }
        }

        // Update animator parameters
        isMoving = Mathf.Abs(rb.velocity.x) >= 1f;
        animator.SetBool(IsMovingId, isMoving);

        // Keep shooting while the button is pressed and the player is aiming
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

        // Add opposing force to slow down the player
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

    void OffsetXPos()
    {
        Vector3 position = transform.position;
        position.x += isFacingRight ? 0.5f : -0.5f;
        transform.position = position;
    }

    /**
     * Events tied to Update
     */

    void OnMove(InputValue value)
    {
        Vector2 inputVector = value.Get<Vector2>();
        moveHorizontal = speedForce * Time.fixedDeltaTime * new Vector2(inputVector.x, 0f);
    }

    void OnAim(InputValue value)
    {
        isAiming = value.isPressed;

        // Update cursor state
        CursorManager.Instance.SetCursorToAim(isAiming);

        // Update animator parameters
        animator.SetBool(IsAimingId, isAiming);

    }

    void OnShoot(InputValue value)
    {
        isShooting = value.isPressed;

        // Update animator parameters
        animator.SetBool(IsShootingId, isShooting);
    }
}
