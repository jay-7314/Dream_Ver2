using UnityEngine;

public class EnemyAnimEvents : MonoBehaviour
{
    EnemyChase owner;
    private void Awake()
    {
        owner = GetComponentInParent<EnemyChase>();
    }

    public void AttackHit()
    {
        owner.OnAttackHit();
    }
}
