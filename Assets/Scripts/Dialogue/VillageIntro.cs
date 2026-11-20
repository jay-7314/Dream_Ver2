using UnityEngine;

public class VillageIntro : MonoBehaviour
{
    [SerializeField] DialogueUI dialogue;

    private void Start()
    {
        if (SaveData.IntroSeen) return;
        if (dialogue == null) return;

        if (dialogue.PlayById("Village_intro"))
        {
            SaveData.SetIntroSeen();
        }
    }
}
