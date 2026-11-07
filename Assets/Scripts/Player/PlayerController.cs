using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpPower = 14f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    [SerializeField] private PhysicsMaterial2D moveMaterial;
    [SerializeField] private PhysicsMaterial2D idleMaterial;

    private CapsuleCollider2D col;
    private float jumpBufferCounter;
    private float coyoteCounter;
    private bool jumpRequested;
    private Rigidbody2D rb;
    private float moveInput;
    private bool isGround;

    private void Awake()
    {
        col = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        moveInput = 0f;
        if (kb.aKey.isPressed) moveInput -= 1f;
        if (kb.dKey.isPressed) moveInput += 1f;

        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded != isGround)
        {
            isGround = grounded;
            Debug.Log(isGround ? "¶¥¿¡ ´êÀ½" : "°øÁß");
        }

        if (grounded && rb.linearVelocity.y <= 0.1f) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;

        if (kb.spaceKey.wasPressedThisFrame) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        if (coyoteCounter > 0f && jumpBufferCounter > 0f)
        {
            jumpRequested = true;
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
        }
    }

    private void FixedUpdate()
    {
        bool idleOnGround = isGround && moveInput == 0f;
        col.sharedMaterial = idleOnGround ? idleMaterial : moveMaterial;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpRequested = false;
            coyoteCounter = 0f;
        }
    }



}
