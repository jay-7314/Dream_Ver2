using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] int damage = 1;
    [SerializeField] float lifeTime = 4f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float knockbackPower = 5f;
    [SerializeField] float knockbackUp = 3f;
    [SerializeField] float knockbackTime = 0.15f;

    Vector2 dir;
    Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        damage = StageDifficulty.ScaleDamage(damage);
    }

    public void MultiplyDamage(float multiplier)
    {
        damage = Mathf.RoundToInt(damage * multiplier);
    }

    public void Launch(Vector2 direction)
    {
        dir = direction.normalized;

        // 그림은 오른쪽을 보고 있다. 왼쪽으로 쏘면 뒤집고, 위아래로 기울인 만큼 돌린다.
        float sign = dir.x >= 0f ? 1f : -1f;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * sign;
        transform.localScale = s;

        float angle = Mathf.Atan2(dir.y, Mathf.Abs(dir.x)) * Mathf.Rad2Deg * sign;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(dir * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health hp = other.GetComponent<Health>();
            if (hp != null && hp.TakeDamage(damage))
            {
                PlayerController pc = other.GetComponent<PlayerController>();
                if (pc != null)
                    pc.KnockBack(new Vector2(Mathf.Sign(dir.x) * knockbackPower, knockbackUp), knockbackTime);
            }
            Destroy(gameObject);
            return;
        }

        if (col.IsTouchingLayers(groundLayer))
            Destroy(gameObject);
    }
}