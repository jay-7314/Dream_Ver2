using UnityEngine;

public class BatAI : MonoBehaviour, IAttacker, IKnockbackable
{
    enum State { Hover, Approach, Attack, Retreat, Knockback }

    #region 초기 매개변수
    // 떠다니기
    [SerializeField] Transform player;
    [SerializeField] float hoverDistanceX = 2.2f;
    [SerializeField] float hoverHeight = 1f;
    [SerializeField] float followGain = 3f;
    [SerializeField] float maxSpeed = 7f;
    [SerializeField] float bobAmount = 0.3f;
    [SerializeField] float bobSpeed = 3f;
    [SerializeField] float driftAmount = 1.2f;
    [SerializeField] float driftSpeed = 1.2f;
    [SerializeField] float spriteFacing = 1f;

    // 공격
    [SerializeField] float attackIntervalMin = 3f;
    [SerializeField] float attackIntervalMax = 5f;
    [SerializeField] Vector2 standOffset = new Vector2(0.8f, 0.3f);
    [SerializeField] float approachSpeed = 9f;
    [SerializeField] float approachTimeout = 3f;
    [SerializeField] float attackRange = 1.1f;
    [SerializeField] float attackTime = 0.6f;
    [SerializeField] float retreatTime = 1.2f;
    [SerializeField] Vector2 retreatOffset = new Vector2(1.5f, 1.5f);

    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRadius = 0.6f;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] int attackDamage = 1;
    [SerializeField] float knockbackPower = 5f;
    [SerializeField] float knockbackUp = 3f;
    [SerializeField] float knockbackTime = 0.2f;
    [SerializeField] float loneFallbackTime = 8f;
    [SerializeField] float busyRange = 4f;
    [SerializeField] AudioClip attackSound;

    State state = State.Hover;
    float stateTimer;
    Rigidbody2D rb;
    Animator anim;
    float side = 1f;
    PlayerController playerCtrl;
    #endregion

    void Awake()
    {
        if (player == null) player = GameObject.FindWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        attackIntervalMin /= StageDifficulty.AttackSpeedMultiplier;
        attackIntervalMax /= StageDifficulty.AttackSpeedMultiplier;
        attackDamage = StageDifficulty.ScaleDamage(attackDamage);
    }

    void Start()
    {
        side = rb.position.x >= player.position.x ? 1f : -1f;
        stateTimer = Random.Range(attackIntervalMin, attackIntervalMax);
        playerCtrl = player.GetComponent<PlayerController>();
    }

    void FixedUpdate()
    {
        stateTimer -= Time.fixedDeltaTime;

        switch (state)
        {
            case State.Hover:
                MoveTo(GoalPoint(), maxSpeed);
                if (stateTimer <= 0 && ShouldAttack()) ChangeState(State.Approach, approachTimeout);
                break;

            case State.Approach:
                MoveTo(StandPoint(), approachSpeed);
                if (Vector2.Distance(rb.position, player.position) <= attackRange)
                {
                    rb.linearVelocity = Vector2.zero;
                    anim.SetTrigger("attack");
                    ChangeState(State.Attack, attackTime);
                }
                else if (stateTimer <= 0f)
                {
                    ChangeState(State.Retreat, retreatTime);
                }
                break;

            case State.Attack:
                rb.linearVelocity = Vector2.zero;
                if (stateTimer <= 0f) ChangeState(State.Retreat, retreatTime);
                break;

            case State.Retreat:
                MoveTo(GoalPoint() + new Vector2(side * retreatOffset.x, retreatOffset.y), maxSpeed);
                if (stateTimer <= 0f)
                    ChangeState(State.Hover, Random.Range(attackIntervalMin, attackIntervalMax));
                break;
            case State.Knockback:
                if (stateTimer <= 0f) ChangeState(State.Retreat, retreatTime);
                break;
        }

        Face();
    }

    void ChangeState(State next, float time)
    {
        state = next;
        stateTimer = time;
    }

    void MoveTo(Vector2 goal, float speed)
    {
        rb.linearVelocity = Vector2.ClampMagnitude((goal - rb.position) * followGain, speed);
    }

    void Face()
    {
        float face = Mathf.Sign(player.position.x - rb.position.x);
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * face * spriteFacing;
        transform.localScale = s;
    }

    Vector2 GoalPoint()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        float dist = hoverDistanceX + Mathf.Sin(Time.time * driftSpeed) * driftAmount;
        return new Vector2(player.position.x + side * dist,
                           player.position.y + hoverHeight + bob);
    }

    Vector2 StandPoint()
    {
        return new Vector2(player.position.x + side * standOffset.x,
                           player.position.y + standOffset.y);
    }

    public void KnockBack(Vector2 velocity, float time)
    {
        rb.linearVelocity = velocity;
        ChangeState(State.Knockback, time);
    }

    public void OnAttackHit()
    {
        SoundManager.Play(attackSound);
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);
        foreach(Collider2D h in hits)
        {
            if(!h.CompareTag("Player")) continue;
            
            Health hp = h.GetComponent<Health>();
            if(hp == null || !hp.TakeDamage(attackDamage)) continue;

            PlayerController pc = h.GetComponent<PlayerController>();
            if(pc != null)
            {
                float dirX = Mathf.Sign(h.transform.position.x - transform.position.x);
                pc.KnockBack(new Vector2(dirX * knockbackPower, knockbackUp), knockbackTime);
            }
        }
    }

    bool PlayerBusy()
    {
        foreach(EnemyRegistry e in EnemyRegistry.All)
        {
            if(e.isBat) continue;
            if (e.Health != null && e.Health.IsDead) continue;
            if(Vector2.Distance(e.transform.position, player.position)<= busyRange) return true;
        }
        return false;
    }

    bool AnyOtherEnemyAlive()
    {
        foreach(EnemyRegistry e in EnemyRegistry.All)
        {
            if (e.isBat) continue;
            if (e.Health != null && e.Health.IsDead) continue;
            return true;
        }
        return false;
    }

    bool ShouldAttack()
    {
        if (PlayerBusy()) return true;
        if (!AnyOtherEnemyAlive())
        {
            if (playerCtrl.IsFalling) return true;
            if (stateTimer <= -loneFallbackTime) return true;
        }
        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(GoalPoint(), 0.2f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(player.position, busyRange);

        if(attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}