using UnityEngine;

public class FallZone : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    [SerializeField] float penaltyRatio = 0.1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Health hp = other.GetComponent<Health>();
        if (hp != null) hp.FallPenalty(penaltyRatio);

        Vector3 pos;
        if (!FlowPlatform.TryGetRespawn(out pos))
        {
            pos = GameSession.hasRespawn ? GameSession.respawnPosition : respawnPoint.position;
            if (StartPlatform.Instance != null) StartPlatform.Instance.SetVisible(true);
        }

        other.GetComponent<PlayerController>().Respawn(pos);
    }

    public void SetRespawn(Transform point)
    {
        respawnPoint = point;
    }
}