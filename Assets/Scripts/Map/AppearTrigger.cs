using System.Collections;
using UnityEngine;

public class AppearTrigger : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;
    [SerializeField] DialogueUI dialogue;
    [SerializeField] string dialogueId;
    [SerializeField] ZoneTitleUI titleUI;
    [SerializeField] string title;
    [SerializeField] FallZone fallZone;
    [SerializeField] Transform newRespawnPoint;
    [SerializeField] PlayerDeath playerDeath;

    private bool used;

    private void OnTriggerEnter2D(Collider2D other)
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
            t.SetActive(true);
            Debug.Log($"[Appear] {name} → {t.name} 켜짐: {t.activeSelf}, 씬 오브젝트: {t.scene.IsValid()}");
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