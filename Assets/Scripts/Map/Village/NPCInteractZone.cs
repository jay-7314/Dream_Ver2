using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class NpcInteractZone : MonoBehaviour
{
    const int NpcCount = 3;

    [SerializeField] NPCWander npc;
    [SerializeField] GameObject interactButton;
    [SerializeField] DialogueUI dialogue;
    [SerializeField] int npcNumber = 1;
    [SerializeField] string npcName = "상인";
    [SerializeField] Sprite portrait;
    [SerializeField] UnityEvent onShopOpen;
    bool inRange;
    bool openShopAfter;

    void Awake()
    {
        if (interactButton != null) interactButton.SetActive(false);
    }

    void Update()
    {
        if (!inRange) return;

        var kb = Keyboard.current;
        bool pressed = TouchInput.ConsumeInteract() || (kb != null && kb.eKey.wasPressedThisFrame);
        if (pressed && !dialogue.IsPlaying) Talk();
    }

    int GetOtherStage()
    {
        int best = 0;
        for (int n = 1; n <= NpcCount; n++)
        {
            if (n == npcNumber) continue;
            best = Mathf.Max(best, SaveData.GetNpcStage(n));
        }
        return best;
    }

    void Talk()
    {
        bool cleared = SaveData.ClearCount > 0;
        int stage = SaveData.GetNpcStage(npcNumber);
        int otherStage = GetOtherStage();
        string suffix;
        int newStage = stage;

        if (!cleared)
        {
            if (stage == 0)
            {
                suffix = otherStage >= 1 ? "_first_met" : "_first";
                newStage = 1;
            }
            else
            {
                suffix = "_wait";
            }
            openShopAfter = false;
        }
        else
        {
            if (stage < 2) { suffix = "_after1"; newStage = 2; }
            else suffix = "_repeat";
            openShopAfter = true;
        }

        dialogue.onFinished.AddListener(OnDialogueFinished);
        dialogue.SetRightPortrait(portrait);

        if (dialogue.PlayById("npc" + npcNumber + suffix, npcName))
        {
            SaveData.SetNpcStage(npcNumber, newStage);
        }
        else
        {
            dialogue.Play();
        }
    }

    void OnDialogueFinished()
    {
        dialogue.onFinished.RemoveListener(OnDialogueFinished);
        if (openShopAfter) onShopOpen.Invoke();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = true;
        TouchInput.ConsumeInteract();
        if (npc != null) npc.Stop();
        if (interactButton != null) interactButton.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = false;
        if (interactButton != null) interactButton.SetActive(false);
        if (npc != null) npc.Resume();
    }
}