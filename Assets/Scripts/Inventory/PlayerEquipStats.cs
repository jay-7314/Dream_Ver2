using UnityEngine;

public class PlayerEquipStats : MonoBehaviour
{
    [SerializeField] ItemDatabase database;
    [SerializeField] float defenseScale = 5f;

    public int AttackBonus
    {
        get
        {
            int total = 0;

            foreach (ItemSlot slot in Inventory.Bag.equipped)
            {
                ItemData item = Find(slot);
                if (item != null) total += item.attackBonus;
            }

            return total;
        }
    }

    public int Defense
    {
        get
        {
            int total = 0;

            foreach (ItemSlot slot in Inventory.Bag.equipped)
            {
                ItemData item = Find(slot);
                if (item != null) total += item.defenseBonus;
            }

            return total;
        }
    }

    public int TotalDefense
    {
        get
        {
            int baseDefense = CharacterApplier.Current != null ? CharacterApplier.Current.defense : 0;
            return baseDefense + Defense;
        }
    }

    public int ReduceDamage(int amount)
    {
        float reduced = amount * 100f / (100f + TotalDefense * defenseScale);
        return Mathf.Max(1, Mathf.RoundToInt(reduced));
    }

    ItemData Find(ItemSlot slot)
    {
        if (slot == null || slot.IsEmpty) return null;
        return database.Get(slot.itemId);
    }
}