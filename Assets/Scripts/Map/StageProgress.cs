using UnityEngine;

[System.Serializable]
public class StepTarget
{
    public int appearStep;
    public GameObject target;
}

public class StageProgress : MonoBehaviour
{
    [SerializeField] StepTarget[] targets;
    int step;

    public void Advance()
    {
        step++;
        Debug.Log($"진행 단계 : {step}");

        foreach (StepTarget t in targets)
        {
            if (t.appearStep != step) continue;

            if (t.target == null)
            {
                Debug.LogWarning($"단계 {step}의 Target이 비어 있습니다");
                continue;
            }

            t.target.SetActive(true);
        }
    }
}