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
}
