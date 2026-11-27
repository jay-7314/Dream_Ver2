using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    [SerializeField] float respawnDelay = 1f;
    [SerializeField] float respawnInvincible = 1f;
    [SerializeField] AudioClip hitSound;
    [SerializeField] AudioClip deathSound;

    PlayerController pc;
    Health health;
    Animator anim;

    private void Awake()
    {
        pc = GetComponent<PlayerController>();
        health = GetComponent<Health>();
        anim = GetComponent<Animator>();
    }

    public void SetRespawn(Transform point)
    {
        respawnPoint = point;
    }

    public void OnDamage()
    {
        if (health.IsDead) return;
        SoundManager.Play(hitSound);
    }

    public void OnDied()
    {
        SoundManager.Play(deathSound);
        GameSession.deathCount++;
        Debug.Log($"죽은 횟수 {GameSession.deathCount}");
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        pc.SetInputLocked(true);
        anim.SetBool("isDead", true);
        yield return CoroutineData.GetWaitForSeconds(respawnDelay);

        Vector3 pos;
        if (!FlowPlatform.TryGetRespawn(out pos))
        {
            pos = GameSession.hasRespawn ? GameSession.respawnPosition : respawnPoint.position;
            if (StartPlatform.Instance != null) StartPlatform.Instance.SetVisible(true);
        }
        pc.Respawn(pos);
        health.ResetHealth();
        health.GiveInvincible(respawnInvincible);
        anim.SetBool("isDead", false);
        pc.SetInputLocked(false);
    }
}