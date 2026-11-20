using UnityEngine;

[System.Serializable]
public class DialogueEntry
{
    public string dialogueId;
    public int order;
    public Side side;
    public string speaker;
    public string character;
    [TextArea] public string text;
}

[CreateAssetMenu(menuName ="Dream/Dialouge Table")]
public class DialogueTable : ScriptableObject
{
    public DialogueEntry[] entries;
}