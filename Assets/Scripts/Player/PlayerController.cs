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
    bool inputLocked;
    Animator anim;
    #endregion

    private void Awake()
    {
        col = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 1) 이동 입력
        moveInput = 0f;
        if (!inputLocked)
        {
            if (kb.aKey.isPressed) moveInput -= 1f;
            if (kb.dKey.isPressed) moveInput += 1f;
        }
        if (moveInput != 0f) facing = moveInput;
        anim.SetBool("isMoving", moveInput != 0);
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * facing;
        transform.localScale = s;


        // 2) 대시 입력
        dashCooldownCounter -= Time.deltaTime;
        if (!inputLocked && kb.leftShiftKey.wasPressedThisFrame && dashCooldownCounter <= 0f && dashTimer <= 0f)
            dashRequested = true;

        // 3) 땅 판정
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded != isGround)
        {
            isGround = grounded;
            Debug.Log(isGround ? "땅에 닿음" : "공중");
        }

        // 4) 코요테 타이머
        jumpLockTimer -= Time.deltaTime;
        if (grounded && jumpLockTimer <= 0f) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;

        // 5) 점프 버퍼
        if (!inputLocked && kb.spaceKey.wasPressedThisFrame) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        // 6) 점프 판정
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

    public void SetInputLocked(bool locked)
    {
        inputLocked = locked;
        if (locked)
        {
            moveInput = 0f;
            dashRequested = false;
            jumpBufferCounter = 0f;
        }
    }

    public void Respawn(Vector2 position)
    {
        rb.position = position;
        rb.linearVelocity = Vector2.zero;
    }
}
