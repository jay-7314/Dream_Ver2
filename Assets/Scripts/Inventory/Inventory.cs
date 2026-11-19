public static class Inventory
{
    static Bag bag;
    static int loadedSlot = -1;

    public static Bag Bag
    {
        get
        {
            if (bag == null || loadedSlot != SaveData.CurrentSlot)
            {
                bag = InventorySave.Load(SaveData.CurrentSlot);
                loadedSlot = SaveData.CurrentSlot;
            }
            return bag;
        }
    }

    public static void Reset()
    {
        bag = null;
        loadedSlot = -1;
    }

    public static bool CanAdd(ItemData item, int amount)
    {
        return Bag.CanAdd(item, amount);
    }

    public static bool Add(ItemData item, int amount)
    {
        if (!Bag.Add(item, amount)) return false;

        Save();
        return true;
    }

    public static int CountOf(string itemId)
    {
        return Bag.CountOf(itemId);
    }

    public static bool Remove(string itemId, int amount)
    {
        if (!Bag.Remove(itemId, amount)) return false;

        Save();
        return true;
    }

    public static bool Equip(int bagIndex, ItemData item, WeaponKind allowedWeapon, out string message)
    {
        if (!Bag.Equip(bagIndex, item, allowedWeapon, out message)) return false;

        Save();
        return true;
    }

    public static bool Unequip(EquipSlot slot, out string message)
    {
        if (!Bag.Unequip(slot, out message)) return false;

        Save();
        return true;
    }

    public static void Save()
    {
        InventorySave.Save(SaveData.CurrentSlot, Bag);
    }
}