using UnityEngine;

public class FallZone : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        // TODO: 체력 시스템을 만들면 여기에서 최대 체력의 10%를 깎는다
        other.GetComponent<PlayerController>().Respawn(respawnPoint.position);
    }
}
