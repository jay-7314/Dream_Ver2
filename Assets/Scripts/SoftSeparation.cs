using UnityEngine;

public class SoftSeparation : MonoBehaviour
{
    [SerializeField] float radius = 0.9f;
    [SerializeField] float strength = 3f;
    [SerializeField] float heightRange = 1f;

    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if(rb == null) return;

        float push = 0f;
        foreach(EnemyRegistry other in EnemyRegistry.All)
        {
            if (other == null || other.gameObject == gameObject) continue;

            float dx = transform.position.x - other.transform.position.x;
            float dy = Mathf.Abs(transform.position.y - other.transform.position.y);
            if (dy > heightRange) continue;

            float d = Mathf.Abs(dx);
            if (d > radius) continue;

            float dir = dx != 0f ? Mathf.Sign(dx) : (GetInstanceID() > other.GetInstanceID() ? 1f : -1f);
            push += dir * (1f - d / radius);
        }

        if(push!= 0f)
        {
            rb.position += Vector2.right * push * strength * Time.fixedDeltaTime;
        }
    }
}
