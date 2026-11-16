using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    [SerializeField] float respawnDelay = 1f;
    [SerializeField] float respawnInvincible = 1f;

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
        GameSession.deathCount++;
        Debug.Log($"Á×Àº È½¼ö {GameSession.deathCount}");
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        pc.SetInputLocked(true);
        anim.SetBool("isDead", true);
        yield return CoroutineData.GetWaitForSeconds(respawnDelay);

        Vector3 pos = GameSession.hasRespawn ? GameSession.respawnPosition : respawnPoint.position;
        pc.Respawn(pos);
        health.ResetHealth();
        health.GiveInvincible(respawnInvincible);
        anim.SetBool("isDead", false);
        pc.SetInputLocked(false);
    }
}