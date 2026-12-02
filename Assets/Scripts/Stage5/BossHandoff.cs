using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossHandoff : MonoBehaviour
{
    [SerializeField] Transform from;
    [SerializeField] GameObject nextBoss;
    [SerializeField] DialogueUI dialogue;
    [SerializeField] string dialogueId = "stage5_boss_phase2";
    [SerializeField] float delay = 1.2f;

    public UnityEvent onNextBossAppear;

    public void Begin()
    {
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        Vector3 pos = from != null ? from.position : nextBoss.transform.position;
        yield return CoroutineData.GetWaitForSeconds(delay);
        if(dialogue != null && !string.IsNullOrEmpty(dialogueId))
        {
            if (dialogue.PlayById(dialogueId))
            {
                yield return new WaitUntil(() => !dialogue.IsPlaying);
            }
            else
            {
                Debug.Log($"[BossHandoff]대사 ' {dialogueId}' 없음 -> 건너뜀");
            }
        }

        if(nextBoss == null) yield break;
        nextBoss.transform.position = pos;
        nextBoss.SetActive(true);
        onNextBossAppear.Invoke();
    }

}
