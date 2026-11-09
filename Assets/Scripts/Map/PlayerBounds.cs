using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerBounds : MonoBehaviour
{
    [SerializeField] Collider2D area;

    Rigidbody2D rb;
    Collider2D body;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        body = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        Bounds b = area.bounds;
        float half = body.bounds.extents.x;
        float min = b.min.x +half;
        float max = b.max.x +half;

        Vector2 v = rb.linearVelocity;
        float next = rb.position.x + v.x * Time.fixedDeltaTime;

        if (next > max) v.x = (max - rb.position.x) / Time.fixedDeltaTime;
        else if (next < min) v.x = (min - rb.position.x) / Time.fixedDeltaTime;

        rb.linearVelocity = v;
        
    }
}
