using UnityEngine;
using UnityEngine.UI;

public class DialogueButtonLock : MonoBehaviour
{
    [SerializeField] Button[] buttons;

    DialogueUI[] dialogues;
    bool locked;

    void Start()
    {
        dialogues = FindObjectsByType<DialogueUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    void Update()
    {
        bool anyPlaying = false;
        foreach (DialogueUI d in dialogues)
        {
            if (d.IsPlaying)
            {
                anyPlaying = true;
                break;
            }
        }

        if (anyPlaying == locked) return;
        locked = anyPlaying;

        foreach (Button b in buttons)
        {
            if (b != null) b.interactable = !locked;
        }
    }
}