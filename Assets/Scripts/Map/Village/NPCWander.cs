using UnityEngine;

public class NPCWander : MonoBehaviour
{
    [SerializeField] Transform leftPoint;
    [SerializeField] Transform rightPoint;
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float waitTime = 2f;
    [SerializeField] int spriteFacing = 1;

    Animator animator;
    SpriteRenderer sr;
    int dir = 1;
    float waitTimer;
    bool waiting;
    bool stopped;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Face();
        animator.SetBool("Walking", true);
    }

    private void Update()
    {
        if(stopped) return;
        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                dir = -dir;
                Face();
                animator.SetBool("Walking", true);
            }
            return;
        }
        float target = dir>0?rightPoint.position.x : leftPoint.position.x;
        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, target, moveSpeed * Time.deltaTime);
        transform.position = pos;
        if(Mathf.Approximately(pos.x, target))
        {
            waiting = true;
            waitTimer = waitTime;
            animator.SetBool("Walking", false);
        }
    }

    void Face()
    {
        sr.flipX = dir * spriteFacing < 0;
    }

    public void Stop()
    {
        stopped = true;
        animator.SetBool("Walking", false);
    }

    public void Resume()
    {
        stopped = false;
        if (!waiting) animator.SetBool("Walking", true);
    }

}
