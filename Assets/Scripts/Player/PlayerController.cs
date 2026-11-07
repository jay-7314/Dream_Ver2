using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    #region 초기 변수 설정
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpPower = 14f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    [SerializeField] private PhysicsMaterial2D moveMaterial;
    [SerializeField] private PhysicsMaterial2D idleMaterial;
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashTime = 0.15f;
    [SerializeField] private float dashCooldown = 0.5f;
    [SerializeField] private float jumpLockTime = 0.15f;

    private float jumpLockTimer;
    private float dashTimer;
    private float dashCooldownCounter;
    private bool dashRequested;
    private float facing = 1f;
    private float defaultGravity;
    private CapsuleCollider2D col;
    private float jumpBufferCounter;
    private float coyoteCounter;
    private bool jumpRequested;
    private Rigidbody2D rb;
    private float moveInput;
    private bool isGround;
    #endregion

    private void Awake()
    {
        col = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.aKey.isPressed) moveInput -= 1f;
        if (kb.dKey.isPressed) moveInput += 1f;

        if (moveInput != 0f) facing = moveInput;

        dashCooldownCounter -= Time.deltaTime;
        if (kb.leftShiftKey.wasPressedThisFrame && dashCooldownCounter <= 0f && dashTimer <= 0f)
        {
            dashRequested = true;
        }

        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded != isGround)
        {
            isGround = grounded;
            Debug.Log(isGround ? "땅에 닿음" : "공중");
        }

        jumpLockTime -= Time.deltaTime;
        if (grounded && jumpLockTimer <= 0.1f) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;

        if (kb.spaceKey.wasPressedThisFrame) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        if (coyoteCounter > 0f && jumpBufferCounter > 0f)
        {
            jumpRequested = true;
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
            jumpLockTimer = jumpLockTime;
        }
    }

    private void FixedUpdate()
    {
        if (dashRequested)
        {
            dashRequested = false;
            dashTimer = dashTime;
            dashCooldownCounter = dashCooldown;
            rb.gravityScale = 0f;
        }

        bool idleOnGround = isGround && moveInput == 0f && dashTimer <= 0f;
        col.sharedMaterial = idleOnGround ? idleMaterial : moveMaterial;

        if (dashTimer > 0f)
        {
            dashTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(facing * dashSpeed, 0f);
            if (dashTimer <= 0f) rb.gravityScale = defaultGravity;
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpRequested = false;
            coyoteCounter = 0f;
        }
    }

}
