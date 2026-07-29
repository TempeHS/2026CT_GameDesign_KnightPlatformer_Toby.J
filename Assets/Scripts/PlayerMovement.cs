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
    public float wallJumpForce = 20f;
    //public float wallJumpHorizontalForce = 12f; dont think i need this
    private bool isWallJumping;
    private float wallJumpDuration = 0.2f;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private LayerMask wallLayer;

    private bool hasWallJumped = false;
    private bool wasWalledLastFrame = false;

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

    private float originalGravity;


    [SerializeField] private Rigidbody2D rb;



    void Update()
    {
        Debug.Log($"WallSlide: sliding={isWallSliding} vel={rb.velocity}");

    
        isGrounded = IsGrounded();
        moveInput = Input.GetAxisRaw("Horizontal");

        if(isDashing)
        {
            return;
        }

        horizontal = Input.GetAxisRaw("Horizontal");

        bool currentlyWalled = isWalled();
        if (currentlyWalled && !wasWalledLastFrame)
        {
            hasWallJumped = false;
        }
        wasWalledLastFrame = currentlyWalled;


        if (Input.GetButtonDown("Jump") && IsGrounded())
        {         
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }

        if (isWalled() && !IsGrounded() && Input.GetButtonDown("Jump") && !hasWallJumped)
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
        {
            LandSlam();
            return;
        
        }
    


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
        if (isSlamming)
        {
            rb.linearVelocity = new Vector2(0f, -slamSpeed);
            return;
        }

        if (isDashing)
        {
            return;
        }

        float targetSpeed = moveInput * moveSpeed;

        if (isWallSliding)
        {
            float allowedX = Mathf.Lerp(rb.velocity.x, targetSpeed, 8f * Time.fixedDeltaTime);
            float clampedY = Mathf.Clamp(rb.velocity.y, -wallSlidingSpeed, float.MaxValue);
            rb.velocity = new Vector2(allowedX, clampedY);
            return;
        }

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
        if (isWalled() && !IsGrounded() && rb.linearVelocity.y < 0f)
        {
            isWallSliding = true;
            float clampedY = Mathf.Clamp(rb.velocity.y, -wallSlidingSpeed, float.MaxValue);
            rb.velocity = new Vector2(rb.velocity.x, clampedY);
        }
        else
        {
            isWallSliding = false;
        }

    }

    private void WallJump()
    {
        hasWallJumped = true;
        isWallJumping = true;

        float angleRad = 45f * Mathf.Deg2Rad;
        float angleDeg = 45f;
        float strength = wallJumpForce;
        float vx = Mathf.Cos(angleRad) * strength;
        float vy = Mathf.Sin(angleRad) * strength;

        float jumpDirection = isFacingRight ? -1f : 1f;
        rb.linearVelocity = new Vector2(jumpDirection * vx, vy);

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

        tr.emitting = true;
        rb.gravityScale = 0f;   

        float direction = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        if (!isSlamming) 
        {
            rb.gravityScale = originalGravity;
        }

        tr.emitting = false;
        isDashing = false;
        dashRoutine = null;

    }


    void StartSlam()
    {
        isSlamming = true;

        rb.linearVelocity = new Vector2(0f, -slamSpeed);
    }

    void LandSlam()
    {
        isSlamming = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        //add like camera SHAKE STUFF
    }
}