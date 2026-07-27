using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input References")]
    [SerializeField]
    private InputAction jumpAction;

    [Header("Movement")]
    public float moveSpeed = 8f;
    public float acceleration = 12f;
    public float deceleration = 10f;

    [Header("Jumping")]
    public float jumpingPower = 16f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Dashing")]
    private bool isDashing;
    private float dashSpeed = 24f;
    private float dashDuration = 0.2f;
    private float dashCooldown = 1f;

    [Header("WallJumping")]
    private bool isWallSliding;
    private float wallSlidingSpeed = 2f;
    public float wallJumpForce = 16f;
    public float wallJumpHorizontalForce = 12f;
    private bool isWallJumping;
    private float wallJumpDuration = 0.2f;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private LayerMask wallLayer;


    [Header("Slamming")]
    public float slamSpeed = 25f;
    private bool isSlamming = false;

    [SerializeField] private TrailRenderer tr;
    private Coroutine dashRoutine;

    private float moveInput;
    private float currentVelocityX;
    private bool isGrounded;
    private float horizontal;
    private float speed = 8f;
    private bool isFacingRight = true;

    [SerializeField] private Rigidbody2D rb;


    void OnDrawGizmos()
    {
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(wallCheck.position, 0.3f);
    }



    void Update()
    {
    
        isGrounded = IsGrounded();
        Debug.Log("Walled: " + isWalled());
        moveInput = Input.GetAxisRaw("Horizontal");

        if(isDashing)
        {
            return;
        }

        horizontal = Input.GetAxisRaw("Horizontal");


        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }

        if (isWalled() && !IsGrounded() && Input.GetButtonDown("Jump"))
        {
            WallJump();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            dashRoutine = StartCoroutine(Dash());
        }
        WallSlide();
        Flip();

        if (!isGrounded && Input.GetKeyDown(KeyCode.Q) && !isSlamming)
        {
            StartSlam();
        }

        if (isGrounded && isSlamming)
        {}
            LandSlam();


        wallCheck.localPosition = new Vector3(isFacingRight ? 0.5f : -0.5f, 0f, 0f);
    
    }

    private void HandleJumpInput(InputAction.CallbackContext ctx)
    {
        var actualGravity = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;
        float jumpVelocity = Mathf.Sqrt(2 * jumpingPower * actualGravity);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);
    }

    private void OnEnable()
    {
        jumpAction.performed += HandleJumpInput;
    }

    private void OnDisable()
    {
        jumpAction.performed -= HandleJumpInput;
    }

    private void FixedUpdate()
    {
        if (isWallSliding || isDashing || isSlamming)
        return;


        float targetSpeed = moveInput * moveSpeed;


        if (Mathf.Abs(moveInput) > 0.1f)
        {  
            currentVelocityX = Mathf.Lerp(rb.linearVelocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        }
        else
        { 
            currentVelocityX = Mathf.Lerp(rb.linearVelocity.x, 0, deceleration * Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector2(currentVelocityX, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.5f, groundLayer);
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private bool isWalled()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.3f, wallLayer);  
    }

    private void WallSlide()
    {
        if (isWalled() && !IsGrounded() && Mathf.Abs(horizontal) > 0.1f)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }

    }

    private void WallJump()
    {
        isWallJumping = true;

        float jumpDirection = isFacingRight ? -1f : 1f;

        rb.linearVelocity = new Vector2(jumpDirection *wallJumpHorizontalForce, wallJumpForce);

        if (isFacingRight && jumpDirection < 0 || !isFacingRight && jumpDirection > 0)
        {
            isFacingRight = !isFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }

        isWallSliding = false;
        StartCoroutine(StopWallJump());
    }

    private IEnumerator StopWallJump()
    {
        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }



    private IEnumerator Dash()
    {
        isDashing = true;
        float originalGravity = rb.gravityScale;

        tr.emitting = true;
        rb.gravityScale = 0f;   

        float direction = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        if (!isSlamming) {
            rb.gravityScale = originalGravity;
        }
        tr.emitting = false;
        isDashing = false;
        dashRoutine = null;

    }



     void StartSlam()
    {
        if (dashRoutine != null)
        {
            StopCoroutine(dashRoutine);
            dashRoutine = null;

            isDashing = false;
            tr.emitting = false;
            
            rb.gravityScale = 1f;
        }

        isSlamming = true;
        rb.linearVelocity = new Vector2(0f, -slamSpeed);
    }

    void LandSlam()
    {
        isSlamming = false;
        //add like camera SHAKE STUFF
    }
}