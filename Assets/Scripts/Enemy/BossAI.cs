using UnityEngine;

public class BossAI : MonoBehaviour, IAttacker
{
    [Header("이동")]
    [SerializeField] Transform player;
    [SerializeField] float moveSpeed = 1.5f;
    [SerializeField] float stopRange = 1.5f;
    [SerializeField] float spriteFacing = 1f;

    [Header("공격 선택")]
    [SerializeField] float meleeRange = 2f;
    [SerializeField] float rangedRange = 5f;
    [SerializeField] float attack1Time = 0.6f;
    [SerializeField] float attack2Time = 0.6f;
    [SerializeField] float attackCooldown = 2f;

    [Header("근접 공격")]
    [SerializeField] Transform attackPoint;
    [SerializeField] Vector2 attackSize = new Vector2(1.6f, 1.4f);
    [SerializeField] LayerMask playerLayer;
    [SerializeField] int attackDamage = 1;
    [SerializeField] float knockbackPower = 6f;
    [SerializeField] float knockbackUp = 4f;
    [SerializeField] float knockbackTime = 0.2f;

    [Header("원거리 공격")]
    [SerializeField] BossProjectile projectilePrefab;
    [SerializeField] Transform firePoint;

    [Header("소리")]
    [SerializeField] AudioClip meleeSound;
    [SerializeField] AudioClip magicSound;

    float facing; 
    Rigidbody2D rb;
    Animator anim;
    float attackTimer;
    float cooldownTimer;
    Collider2D playerCol;

    void Awake()
    {
        if (player == null) player = GameObject.FindWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        playerCol = player.GetComponent<Collider2D>();
        attackCooldown /= StageDifficulty.AttackSpeedMultiplier;
    }

    void FixedUpdate()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.fixedDeltaTime;

        if (attackTimer > 0f)
        {
            attackTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            anim.SetBool("isMoving", false);
            return;
        }

        float dx = player.position.x - transform.position.x;
        float dist = Mathf.Abs(dx);
        float dir = Mathf.Sign(dx);
        facing = dir;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir * spriteFacing;
        transform.localScale = s;

        if (cooldownTimer <= 0f)
        {
            if (dist <= meleeRange) { StartAttack("attack1", attack1Time); return; }
            if (dist >= rangedRange) { StartAttack("attack2", attack2Time); return; }
        }

        bool move = dist > stopRange;
        rb.linearVelocity = new Vector2(move ? dir * moveSpeed : 0f, rb.linearVelocity.y);
        anim.SetBool("isMoving", move);
    }

    void StartAttack(string trigger, float time)
    {
        anim.SetTrigger(trigger);
        attackTimer = time;
        cooldownTimer = attackCooldown;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        anim.SetBool("isMoving", false);
    }

    public void OnAttackHit()
    {
        SoundManager.Play(meleeSound);
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, playerLayer);
        foreach (Collider2D h in hits)
        {
            if (!h.CompareTag("Player")) continue;

            Health hp = h.GetComponent<Health>();
            if (hp == null || !hp.TakeDamage(attackDamage)) continue;

            PlayerController pc = h.GetComponent<PlayerController>();
            if (pc == null) continue;

            float dirX = Mathf.Sign(h.transform.position.x - transform.position.x);
            pc.KnockBack(new Vector2(dirX * knockbackPower, knockbackUp), knockbackTime);
        }
    }

    public void OnShoot()
    {
        SoundManager.Play(magicSound);
        BossProjectile p = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Vector2 target = playerCol != null ? (Vector2)playerCol.bounds.center : (Vector2)player.position;
        Vector2 dir = target - (Vector2)firePoint.position;
        if (dir.x * facing <= 0f) dir = new Vector2(facing, 0f);
        p.Launch(dir);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint != null ? attackPoint.position : transform.position, attackSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position + Vector3.left * meleeRange, transform.position + Vector3.right * meleeRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position + Vector3.up * 0.2f + Vector3.left * rangedRange,
                        transform.position + Vector3.up * 0.2f + Vector3.right * rangedRange);
    }
}