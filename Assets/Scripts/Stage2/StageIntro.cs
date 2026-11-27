using System.Collections;
using UnityEngine;

public class StageIntro : MonoBehaviour
{
    [SerializeField] DialogueUI dialogue;
    [SerializeField] string dialogueId = "stage2_intro";
    [SerializeField] float delay = 2f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        if (dialogue != null) dialogue.PlayById(dialogueId);
    }
}