using UnityEngine;

public class StageMapIntro : MonoBehaviour
{
    [SerializeField] DialogueUI dialogue;

    private void Start()
    {
        if (dialogue == null) return;

        if (!SaveData.StageSelectSeen)
        {
            if (dialogue.PlayById("stage_select_intro"))
            {
                SaveData.SetStageSelectSeen();
            }
        }
        else
        {
            dialogue.PlayById("stage_select_repeat");
        }
    }
}
