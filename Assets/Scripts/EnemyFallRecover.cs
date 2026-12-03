using UnityEngine;

public class EnemyFallRecover : MonoBehaviour
{
    [SerializeField] float saveInterval = 0.3f;

    Rigidbody2D rb;
    Vector3 safePos;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        safePos = transform.position;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < saveInterval) return;
        timer = 0f;

        if (rb != null && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            safePos = transform.position;
        }
    }

    public void Recover()
    {
        transform.position = safePos;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}