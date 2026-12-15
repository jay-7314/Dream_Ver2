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
    [SerializeField] bool neverSkip;

    public UnityEvent onFinished;

    static readonly Color dim = new Color(0.35f, 0.35f, 0.35f, 1f);

    int index;
    bool playing;
    int startFrame;
    public bool IsPlaying => playing;

    void Awake()
    {
        panel.SetActive(false);
    }

    public void Play()
    {
        if (!neverSkip && GameSettings.SkipStage1Talk)
        {
            onFinished.Invoke();
            return;
        }

        if (lines == null || lines.Length == 0)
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

        // 이 대화에서 한 번도 말하지 않는 쪽의 초상화는 숨긴다.
        bool hasLeft = false;
        bool hasRight = false;
        foreach (DialogueLine l in lines)
        {
            if (l.side == Side.Left) hasLeft = true;
            if (l.side == Side.Right) hasRight = true;
        }
        portraitLeft.gameObject.SetActive(hasLeft);
        portraitRight.gameObject.SetActive(hasRight);

        // 왼쪽 초상화는 선택한 캐릭터의 그림으로 바꾼다.
        if (CharacterApplier.Current != null && CharacterApplier.Current.portrait != null)
        {
            portraitLeft.sprite = CharacterApplier.Current.portrait;
        }

        ShowLine();
    }

    public void SetRightPortrait(Sprite sprite)
    {
        if (sprite != null) portraitRight.sprite = sprite;
    }

    public bool PlayById(string dialogueId, string npcName = "")
    {
        if (table == null || table.entries == null)
        {
            Debug.Log("[PlayById] Table 칸이 비어 있습니다.");
            return false;
        }

        string playerKey = CharacterApplier.Current != null ? CharacterApplier.Current.name : "Aren";
        string playerName = LocTr.Of(CharacterApplier.Current != null ? CharacterApplier.Current.displayName : leftName);
        string npcDisplay = LocTr.Of(npcName);

        List<DialogueLine> list = new List<DialogueLine>();
        int number = 0;
        foreach (DialogueEntry e in table.entries)
        {
            if (e.dialogueId != dialogueId) continue;

            // 번역 열쇠용 번호 : 캐릭터 걸러내기 전에 센다
            number++;
            if (e.character != "" && e.character != "all" && e.character != playerKey) continue;

            DialogueLine line = new DialogueLine();
            line.side = e.side;
            string speaker = LocTr.Of(e.speaker);
            string body = LocTr.Of(e.text, "dlg." + dialogueId + "." + number);
            line.speaker = speaker.Replace("{player}", playerName).Replace("{npc}", npcDisplay);
            line.text = body.Replace("{player}", playerName).Replace("{npc}", npcDisplay);
            list.Add(line);
        }

        if (list.Count == 0) return false;
        lines = list.ToArray();
        Play();
        return true;
    }

    void Update()
    {
        if (!playing) return;
        if (Time.frameCount == startFrame) return;
        bool next = (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
                 || (Pointer.current != null && Pointer.current.press.wasPressedThisFrame);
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

    void OnDisable()
    {
        if (playing) Time.timeScale = 1f;
    }

    void ShowLine()
    {
        DialogueLine line = lines[index];
        text.text = line.text;
        portraitLeft.color = line.side == Side.Left ? Color.white : dim;
        portraitRight.color = line.side == Side.Right ? Color.white : dim;

        string defaultName = LocTr.Of(line.side == Side.Left ? leftName : rightName);
        nameText.text = string.IsNullOrEmpty(line.speaker) ? defaultName : line.speaker;
    }
}