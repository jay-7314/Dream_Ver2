using UnityEngine;

public class EnemyAnimEvents : MonoBehaviour
{
    IAttacker owner;
    private void Awake()
    {
        owner = GetComponentInParent<IAttacker>();
    }

    public void AttackHit()
    {
        owner.OnAttackHit();
    }

    public void Shoot()
    {
        BossAI boss = GetComponentInParent<BossAI>();
        if(boss!= null) boss.OnShoot();
    }
}
