using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    [SerializeField] float respawnDelay = 1f;

    PlayerController pc;
    Health health;
    Animator anim;

    private void Awake()
    {
        pc = GetComponent<PlayerController>();
        health = GetComponent<Health>();
        anim = GetComponent<Animator>();
    }

    public void OnDied()
    {
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        pc.SetInputLocked(true);
        anim.SetBool("isDead", true);
        yield return CoroutineData.GetWaitForSeconds(respawnDelay);

        pc.Respawn(respawnPoint.position);
        health.ResetHealth();
        anim.SetBool("isDead", false);
        pc.SetInputLocked(false);
    }
}
