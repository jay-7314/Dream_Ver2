using UnityEngine;

public class TouchPanelHider : MonoBehaviour
{
    [SerializeField] GameObject touchPanel;
    [SerializeField] bool showInEditor;

    DialogueUI[] dialogues;

    void Start()
    {
        // 휴대폰이 아니면(PC) 터치 패널을 건드리지 않는다
        if (!Application.isMobilePlatform && !showInEditor)
        {
            enabled = false;
            return;
        }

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