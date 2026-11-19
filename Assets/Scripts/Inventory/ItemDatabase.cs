using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Dream/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public ItemData[] items;

    Dictionary<string, ItemData> lookup;

    public ItemData Get(string itemId)
    {
        if (lookup == null) BuildLookup();
        if (string.IsNullOrEmpty(itemId)) return null;
        lookup.TryGetValue(itemId, out ItemData data);
        return data;
    }

    void BuildLookup()
    {
        lookup = new Dictionary<string, ItemData>();

        foreach (ItemData item in items)
        {
            if(item == null) continue;
            lookup[item.itemId] = item;
        }
    }
}