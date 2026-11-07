using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector2 direction = Vector2.up;
    [SerializeField] private float distance = 4f;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = rb.position;
    }

    private void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * speed / distance, 1f);
        float eased = Mathf.SmoothStep(0f, distance, t);
        rb.MovePosition(startPos + direction.normalized * eased);
    }
}
