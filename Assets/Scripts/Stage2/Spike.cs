using Unity.VisualScripting;
using UnityEngine;

public class Spike : MonoBehaviour
{
    [SerializeField] int damage = 5;
    [SerializeField] float knockbackPower = 6f;
    [SerializeField] float knockbackUp = 5f;
    [SerializeField] float knockbackTime = 0.2f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Health hp = other.GetComponent<Health>();
        if (hp == null || !hp.TakeDamage(damage)) return;

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null) return;

        float dirX = Mathf.Sign(other.transform.position.x - transform.position.x);
        pc.KnockBack(new Vector2(dirX * knockbackPower, knockbackUp), knockbackTime);
    }
}
