using System.Collections;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField]
    MonoBehaviour[] disasbleOnDeath;
    [SerializeField] string[] resetTriggersOnDeath;
    [SerializeField] bool fallOnDeath = false;
    [SerializeField] float fallGravity = 3f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float maxFallTime = 5f;
    [SerializeField] float disappearDelay = 1.5f;
    [SerializeField] int expReward = 5;

    Animator anim;


    public void OnDied()
    {
        if (expReward > 0) SaveData.AddExp(expReward);

        foreach (MonoBehaviour b in disasbleOnDeath) b.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        if (fallOnDeath) rb.gravityScale = fallGravity;

        anim = GetComponentInChildren<Animator>();
        foreach (string s in resetTriggersOnDeath) anim.ResetTrigger(s);
        anim.SetTrigger("die");
        StartCoroutine(DeathRoutine());
    }
    IEnumerator DeathRoutine()
    {
        if (fallOnDeath)
        {
            Collider2D col = GetComponent<Collider2D>();
            float t = 0f;
            while (!col.IsTouchingLayers(groundLayer) && t < maxFallTime)
            {
                t += Time.deltaTime;
                yield return null;
            }
            anim.SetBool("landed", true);
        }
        yield return CoroutineData.GetWaitForSeconds(disappearDelay);
        gameObject.SetActive(false);
    }
}