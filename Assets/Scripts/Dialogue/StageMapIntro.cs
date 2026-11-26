using UnityEngine;

public class StageMapIntro : MonoBehaviour
{
    [SerializeField] DialogueUI dialogue;
    [SerializeField] StageMapController controller;

    private void Start()
    {
        bool played = false;

        if (dialogue != null)
        {
            if (!SaveData.StageSelectSeen)
            {
                played = dialogue.PlayById("stage_select_intro");
                if (played) SaveData.SetStageSelectSeen();
            }
            else
            {
                played = dialogue.PlayById("stage_select_repeat");
            }
        }

        if (!played && controller != null) controller.ShowInfo();
    }
}