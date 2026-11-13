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
    }

    public void Launch(float dirX)
    {
        dir = new Vector2(dirX, 0f);

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dirX;
        transform.localScale = s;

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
                    pc.KnockBack(new Vector2(dir.x * knockbackPower, knockbackUp), knockbackTime);
            }
            Destroy(gameObject);
            return;
        }

        if (col.IsTouchingLayers(groundLayer))
            Destroy(gameObject);
    }
}