using UnityEngine;
using UnityEngine.Rendering;

public class EnemyChase : MonoBehaviour, IAttacker, IKnockbackable
{
    #region 초기 매개변수
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float detectRange = 8f;
    [SerializeField] float stopRange = 1.2f;
    [SerializeField] float ledgeOffset = 0.2f;
    [SerializeField] float ledgeRayLength = 0.5f;
    [SerializeField] float patrolRange = 4f;
    [SerializeField] float spriteFacing = 1f;   // 원본 스프라이트가 오른쪽을 보면 1, 왼쪽이면 -1
    [SerializeField] float walkTimeMin = 3f;
    [SerializeField] float walkTimeMax = 5f;
    [SerializeField] float idleTimeMin = 1f;
    [SerializeField] float idleTimeMax = 2f;
    [SerializeField] float attackTime = 0.8f;
    [SerializeField] float attackCooldown = 1.5f;
    [SerializeField] float knockbackPower = 6f;
    [SerializeField] float knockbackUp = 4f;
    [SerializeField] float knockbackTime = 0.2f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform player;
    [SerializeField] Transform castle;
    [SerializeField] Transform attackPoint;
    [SerializeField] Vector2 attackSize = new Vector2(1.2f, 1f);
    [SerializeField] LayerMask playerLayer;
    [SerializeField] int attackDamage = 1;
    [SerializeField] AudioClip attackSound;

    float attackTimer;
    float cooldownTimer;
    float startX;
    float patroDir = 1f;
    float knockbackTimer;
    Rigidbody2D rb;
    Collider2D col;
    Animator anim;
    float patrolTimer;
    bool patrolPausing;
    float facing = 1f;
    Collider2D castleCol;
    #endregion

    public float Facing => facing;
    public bool IsAttacking => attackTimer > 0f;

    public void Carry(float dx)
    {
        startX += dx;
    }

    public void SetCastle(Transform c)
    {
        castle = c;
        castleCol = c != null ? c.GetComponent<Collider2D>() : null;
    }

    private void Awake()
    {
        if (player == null) player = GameObject.FindWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        startX = col.bounds.center.x;
        anim = GetComponentInChildren<Animator>();
        if (castle != null) castleCol = castle.GetComponent<Collider2D>();
        patrolTimer = Random.Range(walkTimeMin, walkTimeMax);
        attackCooldown /= StageDifficulty.AttackSpeedMultiplier;
        attackDamage = StageDifficulty.ScaleDamage(attackDamage);
    }

    private void FixedUpdate()
    {
        cooldownTimer -= Time.fixedDeltaTime;
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            anim.SetBool("isMoving", false);
            return;
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.fixedDeltaTime;
            anim.SetBool("isMoving", false);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float dx = player.position.x - col.bounds.center.x;
        float dist = Mathf.Abs(dx);

        float dir = 0f;
        float face;

        if (dist <= detectRange)
        {
            // 추적: 쉬지 않는다
            patrolPausing = false;
            patrolTimer = Random.Range(walkTimeMin, walkTimeMax);

            face = Mathf.Sign(dx);
            if (dist > stopRange) dir = face;
            if (dist <= stopRange && cooldownTimer <= 0f)
            {
                attackTimer = attackTime;
                cooldownTimer = attackCooldown;
                anim.SetTrigger("attack");
            }
            if (dir != 0f && !HasGroundAgead(dir)) dir = 0f;
        }
        else if (castleCol != null)
        {
            // 성으로 행진
            patrolPausing = false;

            float cdx = castleCol.bounds.center.x - col.bounds.center.x;
            float cdist = Mathf.Max(0f, Mathf.Abs(cdx) - castleCol.bounds.extents.x);

            face = Mathf.Sign(cdx);
            if (cdist > stopRange) dir = face;
            else if (cooldownTimer <= 0f)
            {
                attackTimer = attackTime;
                cooldownTimer = attackCooldown;
                anim.SetTrigger("attack");
            }
            if (dir != 0f && !HasGroundAgead(dir)) dir = 0f;
        }
        else
        {
            // 순찰: 걷기 <-> 쉬기 전환
            patrolTimer -= Time.fixedDeltaTime;
            if (patrolTimer <= 0f)
            {
                patrolPausing = !patrolPausing;
                patrolTimer = patrolPausing
                    ? Random.Range(idleTimeMin, idleTimeMax)
                    : Random.Range(walkTimeMin, walkTimeMax);
            }

            // 정찰 범위 끝이나 절벽에서 유턴
            float fromStart = col.bounds.center.x - startX;
            if (fromStart >= patrolRange) patroDir = -1f;
            else if (fromStart <= -patrolRange) patroDir = 1f;

            if (!HasGroundAgead(patroDir)) patroDir = -patroDir;

            dir = patrolPausing ? 0f : patroDir;
            face = patroDir;
        }
        facing = face;
        anim.SetBool("isMoving", dir != 0f);

        // 바라보는 방향으로 뒤집기
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * face * spriteFacing;
        transform.localScale = s;

        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
    }

    bool HasGroundAgead(float dir)
    {
        Bounds b = col.bounds;
        Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + ledgeOffset), b.min.y + 0.1f);
        Debug.DrawRay(origin, Vector2.down * ledgeRayLength, Color.red);
        return Physics2D.Raycast(origin, Vector2.down, ledgeRayLength, groundLayer);
    }

    public void OnAttackHit()
    {
        SoundManager.Play(attackSound);
        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f, playerLayer);
        foreach (Collider2D h in hits)
        {
            if (!h.CompareTag("Player")) continue;

            Health hp = h.GetComponent<Health>();
            if (hp == null || !hp.TakeDamage(attackDamage)) continue;

            PlayerController pc = h.GetComponent<PlayerController>();
            if (pc != null)
            {
                float dirX = Mathf.Sign(h.transform.position.x - transform.position.x);
                pc.KnockBack(new Vector2(dirX * knockbackPower, knockbackUp), knockbackTime);
            }
        }

        if (castleCol != null)
        {
            foreach (Collider2D h in Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0f))
            {
                if (h != castleCol) continue;
                Health castleHp = castle.GetComponent<Health>();
                if (castleHp != null) castleHp.TakeDamage(attackDamage);
                break;
            }
        }
    }

    public void KnockBack(Vector2 velocity, float time)
    {
        if (attackTimer > 0f) return;
        knockbackTimer = time;
        rb.linearVelocity = velocity;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }

}