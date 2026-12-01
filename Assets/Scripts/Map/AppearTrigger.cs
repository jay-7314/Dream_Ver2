using System.Collections;
using UnityEngine;

public class AppearTrigger : MonoBehaviour
{
    [SerializeField] GameObject[] targets;
    [SerializeField] GameObject[] hideTargets;
    [SerializeField] DialogueUI dialogue;
    [SerializeField] string dialogueId;
    [SerializeField] ZoneTitleUI titleUI;
    [SerializeField] string title;
    [SerializeField] FallZone fallZone;
    [SerializeField] Transform newRespawnPoint;
    [SerializeField] PlayerDeath playerDeath;

    bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        if (newRespawnPoint != null)
        {
            if (fallZone != null) fallZone.SetRespawn(newRespawnPoint);
            if (playerDeath != null) playerDeath.SetRespawn(newRespawnPoint);
        }

        foreach (GameObject t in targets)
        {
            if (t != null) t.SetActive(true);
        }

        foreach (GameObject h in hideTargets)
        {
            if (h != null) h.SetActive(false);
        }

        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (titleUI != null && !string.IsNullOrEmpty(title))
        {
            StartCoroutine(titleUI.Show(title));
        }

        if (dialogue == null) yield break;

        if (!string.IsNullOrEmpty(dialogueId))
        {
            if (!dialogue.PlayById(dialogueId)) dialogue.Play();
        }
        else
        {
            dialogue.Play();
        }
    }
}