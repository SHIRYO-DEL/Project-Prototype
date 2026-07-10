using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Wall Jump")]
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private Vector2 wallJumpForce = new Vector2(8f, 12f);
    [SerializeField] private float wallJumpLockTime = 0.2f;

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;

    // Character faces LEFT by default
    private bool facingRight = false;
    private bool wallJumping;
    private float wallJumpTimer;

    // Stores horizontal input for movement and attacking
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Flip
        if (horizontalInput > 0 && !facingRight)
            Flip();
        else if (horizontalInput < 0 && facingRight)
            Flip();

        // Wall Slide
        if (IsOnWall() && !IsGrounded() && horizontalInput != 0)
        {
            body.gravityScale = 0f;
            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                Mathf.Max(body.linearVelocity.y, -wallSlideSpeed)
            );
        }
        else
        {
            body.gravityScale = 2.5f;
        }

        // Normal Movement
        if (!wallJumping)
        {
            body.linearVelocity = new Vector2(
                horizontalInput * moveSpeed,
                body.linearVelocity.y
            );
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (IsGrounded())
            {
                body.linearVelocity = new Vector2(
                    body.linearVelocity.x,
                    jumpForce
                );

                anim.SetTrigger("jump");
            }
            else if (IsOnWall())
            {
                WallJump();
            }
        }

        // Wall jump timer
        if (wallJumping)
        {
            wallJumpTimer -= Time.deltaTime;

            if (wallJumpTimer <= 0)
                wallJumping = false;
        }

        // Animations
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", IsGrounded());
    }

    private void WallJump()
    {
        wallJumping = true;
        wallJumpTimer = wallJumpLockTime;

        float direction = facingRight ? -1f : 1f;

        body.gravityScale = 2.5f;
        body.linearVelocity = new Vector2(
            direction * wallJumpForce.x,
            wallJumpForce.y
        );

        Flip();
    }

    private void Flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            Vector2.down,
            0.1f,
            groundLayer
        ).collider != null;
    }

    private bool IsOnWall()
    {
        float direction = facingRight ? 1f : -1f;

        return Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            new Vector2(direction, 0f),
            0.1f,
            wallLayer
        ).collider != null;
    }

    // Used by PlayerAttack.cs
    public bool canAttack()
    {
        return Mathf.Abs(horizontalInput) < 0.01f
               && IsGrounded()
               && !IsOnWall();
    }

    public bool IsFacingRight()
    {
        return facingRight;
    }
}