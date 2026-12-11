using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    #region 초기 변수 설정
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] float groundBoxHeight = 0.15f;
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
    [SerializeField] float attackTime = 0.35f;
    [SerializeField] Transform attackPoint;
    [SerializeField] Vector2 attackSize = new Vector2(1.2f, 1f);
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] int attackDamage = 1;
    [SerializeField] AudioClip attackSound;
    [SerializeField] float enemyKnockbackPower = 3f;
    [SerializeField] float enemyKnockbackUp = 2f;
    [SerializeField] float enemyKnockbackTime = 0.15f;
    [SerializeField] float blockBouncePower = 4f;
    [SerializeField] float blockBounceUp = 1.5f;
    [SerializeField] float blockBounceTime = 0.12f;

    private float jumpLockTimer;
    private float dashTimer;
    private float dashCooldownCounter;
    float speedBuffRatio = 1f;
    float speedBuffEnd;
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
    float attackTimer;
    float knockbackTimer;
    PlayerEquipStats equipStats;
    #endregion

    public bool IsFalling => !isGround && rb.linearVelocity.y < -0.5f;

    private void Awake()
    {
        equipStats = GetComponent<PlayerEquipStats>();
        col = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;
        anim = GetComponent<Animator>();
        TouchInput.Reset();
    }

    private void Update()
    {
        knockbackTimer -= Time.deltaTime;

        var kb = Keyboard.current;
        bool leftHeld = TouchInput.left || (kb != null && kb.aKey.isPressed);
        bool rightHeld = TouchInput.right || (kb != null && kb.dKey.isPressed);
        bool dashPressed = TouchInput.ConsumeDash() || (kb != null && kb.leftShiftKey.wasPressedThisFrame);
        bool jumpPressed = TouchInput.ConsumeJump() || (kb != null && kb.spaceKey.wasPressedThisFrame);
        bool attackPressed = TouchInput.ConsumeAttack() || (kb != null && kb.jKey.wasPressedThisFrame);

        if (knockbackTimer <= 0f)
        {
            // 1) 이동 입력
            moveInput = 0f;
            if (!inputLocked)
            {
                if (leftHeld) moveInput -= 1f;
                if (rightHeld) moveInput += 1f;
            }
            if (moveInput != 0f) facing = moveInput;
            anim.SetBool("isMoving", moveInput != 0);
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * facing;
            transform.localScale = s;

            // 2) 대시 입력
            dashCooldownCounter -= Time.deltaTime;
            if (!inputLocked && dashPressed && dashCooldownCounter <= 0f && dashTimer <= 0f)
                dashRequested = true;
        }

        // 3) 땅 판정
        bool grounded = CheckGround();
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
        if (!inputLocked && jumpPressed) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        // 6) 점프 판정
        if (coyoteCounter > 0f && jumpBufferCounter > 0f)
        {
            jumpRequested = true;
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
            jumpLockTimer = jumpLockTime;
        }
        anim.SetBool("isGround", isGround);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isDashing", dashTimer > 0f);

        attackTimer -= Time.deltaTime;
        if (!inputLocked && attackPressed && dashTimer <= 0f && attackTimer <= 0f)
        {
            anim.SetInteger("attackType", Random.Range(0, 2));
            anim.SetTrigger("attack");
            SoundManager.Play(attackSound);
            attackTimer = attackTime;
        }
        anim.SetBool("isAttacking", attackTimer > 0f);
    }

    private void FixedUpdate()
    {
        if (knockbackTimer > 0f) return;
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

        rb.linearVelocity = new Vector2(moveInput * moveSpeed * SpeedMultiplier, rb.linearVelocity.y);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpRequested = false;
            coyoteCounter = 0f;
        }
    }

    // 캐릭터 충돌영역의 맨 아래를 기준으로 땅을 검사한다. (캐릭터마다 충돌영역이 달라도 같은 기준으로 동작)
    bool CheckGround()
    {
        Bounds b = col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, groundBoxHeight);
        return Physics2D.OverlapBox(center, size, 0f, groundLayer);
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

    public void SetFacing(float dir)
    {
        facing = dir;
    }

    public void ApplyStats(CharacterData data)
    {
        moveSpeed = data.moveSpeed;
        jumpPower = data.jumpPower;
        dashSpeed = data.dashSpeed;
        dashCooldown = data.dashCooldown;
        attackDamage = data.attackDamage;
    }

    public void OnAttackHit()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, enemyLayer);
        foreach (Collider2D h in hits)
        {
            ShieldGuard guard = h.GetComponent<ShieldGuard>();
            if (guard != null && guard.Blocks(transform.position))
            {
                guard.OnBlocked();
                KnockBack(new Vector2(-facing * blockBouncePower, blockBounceUp), blockBounceTime);
                continue;
            }
            Health hp = h.GetComponent<Health>();
            if (hp == null || !hp.TakeDamage(attackDamage + (equipStats != null ? equipStats.AttackBonus : 0))) continue;

            IKnockbackable knockable = h.GetComponent<IKnockbackable>();
            if (knockable != null && !hp.IsDead)
            {
                knockable.KnockBack(new Vector2(facing * enemyKnockbackPower, enemyKnockbackUp), enemyKnockbackTime);
            }
        }
    }

    public void KnockBack(Vector2 velocity, float time)
    {
        knockbackTimer = time;
        dashTimer = 0f;
        dashRequested = false;
        rb.gravityScale = defaultGravity;
        moveInput = 0f;
        anim.SetBool("isMoving", false);
        rb.linearVelocity = velocity;
    }

    private void OnDrawGizmosSelected()
    {
        if (col != null)
        {
            Bounds b = col.bounds;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(new Vector3(b.center.x, b.min.y - 0.05f, 0f), new Vector3(b.size.x * 0.9f, groundBoxHeight, 0f));
        }
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }
    public void AddSpeedBuff(float ratio, float seconds)
    {
        speedBuffRatio = ratio;
        speedBuffEnd = Time.time + seconds;
    }

    float SpeedMultiplier
    {
        get { return Time.time < speedBuffEnd ? speedBuffRatio : 1f; }
    }

    [ContextMenu("Test Speed")]
    void TestSpeedBuff()
    {
        AddSpeedBuff(1.5f, 10f);
        Debug.Log("테스트 이동속도 버프 : 1.5배, 10초");
    }
}