using UnityEngine;

public class TouchPanelHider : MonoBehaviour
{
    [SerializeField] GameObject touchPanel;

    DialogueUI[] dialogues;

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

        if (touchPanel.activeSelf == anyPlaying)
        {
            touchPanel.SetActive(!anyPlaying);
        }
    }
}