using System.Collections.Generic;
using UnityEngine;

public class FlowPlatform : MonoBehaviour
{
    static readonly List<FlowPlatform> all = new List<FlowPlatform>();

    [SerializeField] float speed = 2f;
    [SerializeField] float destroyX = -14f;
    [SerializeField] bool monsterPlatform;
    [SerializeField] float slowMultiplier = 0.5f;

    readonly List<GameObject> riders = new List<GameObject>();
    Collider2D col;
    bool slowing;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void OnEnable()
    {
        all.Add(this);
    }

    void OnDisable()
    {
        all.Remove(this);

        if (slowing)
        {
            slowing = false;
            StageFlow.Multiplier = 1f;
        }
    }

    void OnDestroy()
    {
        foreach (GameObject r in riders)
        {
            if (r != null) Destroy(r);
        }
    }

    public void AddRider(GameObject enemy)
    {
        riders.Add(enemy);
    }

    bool HasLivingRider()
    {
        foreach (GameObject r in riders)
        {
            if (r == null) continue;

            Health h = r.GetComponent<Health>();
            if (h != null && !h.IsDead) return true;
        }
        return false;
    }

    public static bool TryGetRespawn(out Vector3 pos)
    {
        pos = Vector3.zero;

        Camera cam = Camera.main;
        if (cam == null) return false;

        float halfWidth = cam.orthographicSize * cam.aspect;
        float leftEdge = cam.transform.position.x - halfWidth;
        float rightEdge = cam.transform.position.x + halfWidth;
        FlowPlatform best = null;

        foreach (FlowPlatform p in all)
        {
            if (p == null || p.col == null) continue;

            float x = p.transform.position.x;
            if (x < leftEdge + 1f) continue;
            if (x > rightEdge) continue;
            if (best == null || x < best.transform.position.x) best = p;
        }

        if (best == null) return false;

        pos = new Vector3(best.transform.position.x, best.col.bounds.max.y + 0.5f, 0f);
        return true;
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * StageFlow.Current * Time.deltaTime);

        if (slowing && !HasLivingRider())
        {
            slowing = false;
            StageFlow.Multiplier = 1f;
        }

        if (transform.position.x < destroyX) Destroy(gameObject);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (!slowing) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        slowing = false;
        StageFlow.Multiplier = 1f;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.position.y <= transform.position.y) return;

        bool isPlayer = collision.gameObject.CompareTag("Player");
        bool isEnemy = collision.gameObject.GetComponent<EnemyRegistry>() != null;
        if (!isPlayer && !isEnemy) return;

        if (isPlayer)
        {
            if (StartPlatform.Instance != null) StartPlatform.Instance.SetVisible(false);

            if (monsterPlatform && !slowing && HasLivingRider())
            {
                slowing = true;
                StageFlow.Multiplier = slowMultiplier;
            }
        }

        Vector3 move = Vector3.left * speed * StageFlow.Current * Time.fixedDeltaTime;
        collision.transform.Translate(move, Space.World);

        EnemyChase chase = collision.gameObject.GetComponent<EnemyChase>();
        if (chase != null) chase.Carry(move.x);
    }
}