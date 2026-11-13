using UnityEngine;

public class ShieldGuard : MonoBehaviour
{
    EnemyChase chase;
    Animator anim;

    public bool ShieldUp => chase.enabled && !chase.IsAttacking;

    private void Awake()
    {
        chase = GetComponent<EnemyChase>();
        anim = GetComponentInChildren<Animator>();
    }


    public bool Blocks(Vector2 attackerPos)
    {
        if (!ShieldUp) return false;
        float side = Mathf.Sign(attackerPos.x - transform.position.x);
        return side == chase.Facing;
    }

    public void OnBlocked()
    {
        Debug.Log("막힘");
        anim.SetTrigger("block");
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        Gizmos.color = ShieldUp ? Color.cyan : Color.gray;
        Vector3 front = transform.position + Vector3.right * chase.Facing * 0.7f;
        Gizmos.DrawLine(front + Vector3.up * 0.7f, front + Vector3.down * 0.7f);
    }
}
