using UnityEngine;

public class AppearTrigger : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;
    [SerializeField] private GameObject[] hideTargets;
    [SerializeField] private Transform respawnPoints;
    [SerializeField] DialogueUI dialogue;

    private bool used;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        if(respawnPoints != null)
        {
            GameSession.respawnPosition = respawnPoints.position;
            GameSession.hasRespawn = true;
        }

        Debug.Log("구역에 들어옴");
        foreach(GameObject t in targets)
        {
            t.SetActive(true);
        }
        foreach(GameObject h in hideTargets)
        {
            h.SetActive(false);
        }
        if (dialogue != null) dialogue.Play();
    }
}
