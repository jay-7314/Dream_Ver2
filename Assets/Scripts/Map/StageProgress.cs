using UnityEngine;
//using UnityEngine.InputSystem;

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

        foreach(StepTarget  t in targets)
        {
            if(t.appearStep == step) t.target.SetActive(true);
        }
    }

    //해골 처리 대신 k키
    private void Update()
    {
        //if(Keyboard.current.kKey.wasPressedThisFrame) Advance();
    }
}
