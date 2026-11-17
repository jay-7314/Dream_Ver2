using UnityEngine;
using UnityEngine.InputSystem;

public class NpcInteractZone : MonoBehaviour
{
    [SerializeField] NPCWander npc;
    [SerializeField] GameObject interactButton;
    [SerializeField] DialogueUI dialogue;
    bool inRange;

    void Update()
    {
        if (!inRange) return;

        var kb = Keyboard.current;
        bool pressed = TouchInput.ConsumeInteract() || (kb != null && kb.eKey.wasPressedThisFrame);
        if(pressed && !dialogue.IsPlaying) dialogue.Play();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = true;
        TouchInput.ConsumeInteract();
        npc.Stop();
        interactButton.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        inRange = false;
        if (interactButton != null) interactButton.SetActive(false);
        if (npc != null) npc.Resume();
    }
}