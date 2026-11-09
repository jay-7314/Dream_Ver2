using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float detectRange = 8f;
    [SerializeField] float stopRange = 1.2f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float ledgeOffset = 0.2f;
    [SerializeField] float ledgeRayLength = 0.5f;
    [SerializeField] float patrolRange = 4f;
    [SerializeField] float spriteFacing = 1f;   // 원본 스프라이트가 오른쪽을 보면 1, 왼쪽이면 -1

    float startX;
    float patroDir = 1f;
    Rigidbody2D rb;
    Collider2D col;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        startX = col.bounds.center.x;
    }

    private void FixedUpdate()
    {
        float dx = player.position.x - col.bounds.center.x;
        float dist = Mathf.Abs(dx);

        float dir = 0f;
        float face;

        if (dist <= detectRange)
        {
            // 추격: 멈춰 있어도 플레이어를 바라본다
            face = Mathf.Sign(dx);
            if (dist > stopRange) dir = face;
            if (dir != 0f && !HasGroundAgead(dir)) dir = 0f;
        }
        else
        {
            // 순찰: 정찰 범위 끝이나 절벽에서 유턴
            float fromStart = col.bounds.center.x - startX;
            if (fromStart >= patrolRange) patroDir = -1f;
            else if (fromStart <= -patrolRange) patroDir = 1f;

            if (!HasGroundAgead(patroDir)) patroDir = -patroDir;
            dir = patroDir;
            face = patroDir;
        }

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
}