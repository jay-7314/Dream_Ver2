using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RushTimerUI : MonoBehaviour
{
    [SerializeField] RushSpawner spawner;
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] string introText = "시작합니다.";
    [SerializeField] string goText = "시작!";
    [SerializeField] string bossText = "보스가 등장합니다!";
    [SerializeField] float introTime = 1.5f;
    [SerializeField] float goTime = 0.8f;
    [SerializeField] float bossDelay = 2f;
    [SerializeField] float bossTextTime = 3f;

    [Header("대사")]
    [SerializeField] DialogueUI introDialogue;
    [SerializeField] string introDialogueId = "stage5_intro";

    public UnityEvent onBossAppear;

    void Start()
    {
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        label.text = "";

        if (introDialogue != null && !string.IsNullOrEmpty(introDialogueId))
        {
            if (introDialogue.PlayById(introDialogueId))
            {
                yield return new WaitUntil(() => !introDialogue.IsPlaying);
            }
            else
            {
                Debug.Log($"[RushTimer] 대사 '{introDialogueId}' 없음 → 건너뜀");
            }
        }

        label.text = introText;
        yield return CoroutineData.GetWaitForSeconds(introTime);

        for (int i = 3; i >= 1; i--)
        {
            label.text = i.ToString();
            yield return CoroutineData.GetWaitForSeconds(1f);
        }

        label.text = goText;
        spawner.StartRush();
        yield return CoroutineData.GetWaitForSeconds(goTime);

        while (spawner.IsRunning)
        {
            label.text = Format(spawner.Remaining);
            yield return null;
        }

        label.text = "0:00";
        yield return CoroutineData.GetWaitForSeconds(1f);

        label.text = bossText;
        yield return CoroutineData.GetWaitForSeconds(bossDelay);

        onBossAppear.Invoke();
        yield return CoroutineData.GetWaitForSeconds(bossTextTime);

        label.text = "";
    }

    string Format(float seconds)
    {
        int t = Mathf.CeilToInt(seconds);
        if (t < 0) t = 0;
        return $"{(t / 60)}:{(t % 60).ToString("00")}";
    }
}