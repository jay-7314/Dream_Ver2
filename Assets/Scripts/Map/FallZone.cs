using UnityEngine;

public class FallZone : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    [SerializeField] float penaltyRatio = 0.1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            EnemyFallRecover enemy = other.GetComponentInParent<EnemyFallRecover>();
            if (enemy != null) enemy.Recover();
            return;
        }

        Health hp = other.GetComponent<Health>();
        if (hp != null) hp.FallPenalty(penaltyRatio);

        Vector3 pos;
        if (FlowPlatform.TryGetRespawn(out pos))
        {
            Debug.Log("[FallZone] " + name + " FlowPlatform 위치 사용: " + pos);
        }
        else
        {
            if (GameSession.hasRespawn)
            {
                pos = GameSession.respawnPosition;
                Debug.Log("[FallZone] " + name + " GameSession 저장 위치 사용: " + pos);
            }
            else
            {
                pos = respawnPoint.position;
                Debug.Log("[FallZone] " + name + " 기본 사용: " + respawnPoint.name + " " + pos);
            }
            if (StartPlatform.Instance != null) StartPlatform.Instance.SetVisible(true);
        }

        other.GetComponent<PlayerController>().Respawn(pos);
    }

    public void SetRespawn(Transform point)
    {
        respawnPoint = point;
        Debug.Log("[FallZone] " + name + " 리스폰 변경 -> " + point.name + " " + point.position);
    }
}