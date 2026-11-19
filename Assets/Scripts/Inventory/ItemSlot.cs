using System;

[Serializable]
public class ItemSlot
{
    public string itemId;
    public int count;
    public int level;

    public bool IsEmpty => string.IsNullOrEmpty(itemId) || count <= 0;

    public void Clear()
    {
        itemId = "";
        count = 0;
        level = 0;
    }
}