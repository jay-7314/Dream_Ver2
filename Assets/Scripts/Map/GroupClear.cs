using UnityEngine;

public class GroupClear : MonoBehaviour
{
    [SerializeField] int need = 2;
    [SerializeField] StageProgress progress;
    int count;

    public void OnOneDied()
    {
        count++;
        Debug.Log($"그룹 처치{count} / {need}");
        if(count == need) progress.Advance();
    }
}
