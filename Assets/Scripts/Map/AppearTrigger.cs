using System.Collections;
using UnityEngine;

public class AppearTrigger : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;
    [SerializeField] DialogueUI dialogue;
    [SerializeField] string dialogueId;
    [SerializeField] ZoneTitleUI titleUI;
    [SerializeField] string title;

    private bool used;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        foreach (GameObject t in targets)
        {
            t.SetActive(true);
        }
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (titleUI != null && !string.IsNullOrEmpty(title))
        {
            yield return titleUI.Show(title);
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