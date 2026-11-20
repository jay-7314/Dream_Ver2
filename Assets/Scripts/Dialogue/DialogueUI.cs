using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum Side { Left, Right, None }

[System.Serializable]
public class DialogueLine
{
    public Side side;
    public string speaker;
    [TextArea] public string text;
}
public class DialogueUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Image portraitLeft;
    [SerializeField] Image portraitRight;
    [SerializeField] DialogueLine[] lines;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] string leftName = "아렌";
    [SerializeField] string rightName = "해골전사";
    [SerializeField] PlayerController player;
    [SerializeField] DialogueTable table;
    [SerializeField] bool skippable;

    public UnityEvent onFinished;

    static readonly Color dim = new Color(0.35f, 0.35f, 0.35f, 1f);

    int index;
    bool playing;
    int startFrame;
    public bool IsPlaying => playing;

    private void Awake()
    {
        panel.SetActive(false);
    }

    public void Play()
    {
        if(skippable && GameSettings.SkipStage1Talk)
        {
            onFinished.Invoke();
            return;
        }
        index = 0;
        playing = true;
        startFrame = Time.frameCount;
        Time.timeScale = 0f;
        panel.SetActive(true);
        if (player != null) player.SetInputLocked(true);
        ShowLine();
    }

    public bool PlayById(string dialogueId, string npcName = "")
    {
        if (table == null || table.entries == null) return false;

        string playerKey = CharacterApplier.Current != null ? CharacterApplier.Current.name : "";
        string playerName = CharacterApplier.Current != null ? CharacterApplier.Current.displayName : leftName;

        List<DialogueLine> list = new List<DialogueLine>();
        foreach (DialogueEntry e in table.entries)
        {
            if (e.dialogueId != dialogueId) continue;
            if (e.character != "" && e.character != "all" && e.character != playerKey) continue;

            DialogueLine line = new DialogueLine();
            line.side = e.side;
            line.speaker = e.speaker.Replace("{player}", playerName).Replace("{npc}", npcName);
            line.text = e.text.Replace("{player}", playerName);
            list.Add(line);
        }

        if (list.Count == 0) return false;
        lines = list.ToArray();
        Play();
        return true;
    }

    private void Update()
    {
        if (!playing) return;
        if (Time.frameCount == startFrame) return;
        bool next = (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame) || (Pointer.current != null && Pointer.current.press.wasPressedThisFrame);
        if (!next) return;

        index++;
        if (index >= lines.Length)
        {
            playing = false;
            panel.SetActive(false);
            Time.timeScale = 1f;
            if (player != null) player.SetInputLocked(false);
            onFinished.Invoke();
            return;
        }
        ShowLine();
    }

    private void OnDisable()
    {
        if (playing) Time.timeScale = 1f;
    }

    void ShowLine()
    {
        DialogueLine line = lines[index];
        text.text = line.text;
        portraitLeft.color = line.side == Side.Left ? Color.white : dim;
        portraitRight.color = line.side == Side.Right ? Color.white : dim;

        string defaultName = line.side == Side.Left ? leftName : rightName;
        nameText.text = string.IsNullOrEmpty(line.speaker) ? defaultName : line.speaker;
    }
}