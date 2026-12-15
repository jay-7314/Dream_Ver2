using System;

[Serializable]
public class Bag
{
    public const int SlotCount = 16;
    public const int BeltCount = 4;

    public static int EquipCount => Enum.GetValues(typeof(EquipSlot)).Length;

    public ItemSlot[] slots = new ItemSlot[SlotCount];
    public string[] belt = new string[BeltCount];
    public ItemSlot[] equipped = new ItemSlot[EquipCount];

    public Bag()
    {
        EnsureValid();
    }

    // 옛 저장본이나 새로 만든 가방에서 비어 있는 칸을 채운다
    public void EnsureValid()
    {
        slots = FixSlots(slots, SlotCount);
        equipped = FixSlots(equipped, EquipCount);
        belt = FixBelt(belt, BeltCount);
    }

    static ItemSlot[] FixSlots(ItemSlot[] source, int count)
    {
        ItemSlot[] result = new ItemSlot[count];

        for (int i = 0; i < count; i++)
        {
            bool has = source != null && i < source.Length && source[i] != null;
            result[i] = has ? source[i] : new ItemSlot();
        }

        return result;
    }

    static string[] FixBelt(string[] source, int count)
    {
        string[] result = new string[count];

        for (int i = 0; i < count; i++)
        {
            bool has = source != null && i < source.Length && source[i] != null;
            result[i] = has ? source[i] : "";
        }

        return result;
    }

    public bool CanAdd(ItemData item, int amount)
    {
        int room = 0;

        foreach (ItemSlot slot in slots)
        {
            if (slot.IsEmpty)
                room += item.maxStack;
            else if (slot.itemId == item.itemId)
                room += item.maxStack - slot.count;
        }

        return room >= amount;
    }

    public bool Add(ItemData item, int amount)
    {
        if (!CanAdd(item, amount)) return false;

        foreach (ItemSlot slot in slots)
        {
            if (amount <= 0) break;
            if (slot.IsEmpty || slot.itemId != item.itemId) continue;

            int put = Math.Min(amount, item.maxStack - slot.count);
            slot.count += put;
            amount -= put;
        }

        foreach (ItemSlot slot in slots)
        {
            if (amount <= 0) break;
            if (!slot.IsEmpty) continue;

            int put = Math.Min(amount, item.maxStack);
            slot.itemId = item.itemId;
            slot.count = put;
            slot.level = 0;
            amount -= put;
        }

        if (item.type == ItemType.Potion && !IsInBelt(item.itemId))
        {
            for (int i = 0; i < BeltCount; i++)
            {
                if (string.IsNullOrEmpty(belt[i]))
                {
                    belt[i] = item.itemId;
                    break;
                }
            }
        }

        return true;
    }

    public int CountOf(string itemId)
    {
        int total = 0;

        foreach (ItemSlot slot in slots)
        {
            if (!slot.IsEmpty && slot.itemId == itemId)
                total += slot.count;
        }

        return total;
    }

    public bool Remove(string itemId, int amount)
    {
        if (CountOf(itemId) < amount) return false;

        foreach (ItemSlot slot in slots)
        {
            if (amount <= 0) break;
            if (slot.IsEmpty || slot.itemId != itemId) continue;

            int take = Math.Min(amount, slot.count);
            slot.count -= take;
            amount -= take;

            if (slot.count <= 0) slot.Clear();
        }

        return true;
    }

    public ItemSlot GetEquipped(EquipSlot slot)
    {
        return equipped[(int)slot];
    }

    // 가방 칸의 장비를 장비칸에 끼운다. 이미 낀 장비는 그 가방 칸으로 돌아온다.
    public bool Equip(int bagIndex, ItemData item, WeaponKind allowedWeapon, out string message)
    {
        message = "";

        if (bagIndex < 0 || bagIndex >= SlotCount || item == null)
        {
            message = Loc.Get("bag.cannotequip");
            return false;
        }

        ItemSlot bagSlot = slots[bagIndex];

        if (bagSlot.IsEmpty || bagSlot.itemId != item.itemId)
        {
            message = Loc.Get("bag.cannotequip");
            return false;
        }

        if (item.type != ItemType.Equipment)
        {
            message = Loc.Get("bag.notequip");
            return false;
        }

        if (item.equipSlot == EquipSlot.Weapon && item.weaponKind != allowedWeapon)
        {
            message = Loc.Get("bag.wrongweapon");
            return false;
        }

        ItemSlot equipSlot = equipped[(int)item.equipSlot];

        string oldId = equipSlot.itemId;
        int oldCount = equipSlot.count;
        int oldLevel = equipSlot.level;
        bool hadOld = !equipSlot.IsEmpty;

        equipSlot.itemId = bagSlot.itemId;
        equipSlot.count = 1;
        equipSlot.level = bagSlot.level;

        if (hadOld)
        {
            bagSlot.itemId = oldId;
            bagSlot.count = oldCount;
            bagSlot.level = oldLevel;
        }
        else
        {
            bagSlot.Clear();
        }

        message = Loc.Get("bag.equipped");
        return true;
    }

    // 장비칸의 장비를 가방의 빈 칸으로 옮긴다.
    public bool Unequip(EquipSlot slot, out string message)
    {
        message = "";

        ItemSlot equipSlot = equipped[(int)slot];

        if (equipSlot.IsEmpty)
        {
            message = Loc.Get("bag.noequip");
            return false;
        }

        foreach (ItemSlot bagSlot in slots)
        {
            if (!bagSlot.IsEmpty) continue;

            bagSlot.itemId = equipSlot.itemId;
            bagSlot.count = equipSlot.count;
            bagSlot.level = equipSlot.level;
            equipSlot.Clear();

            message = Loc.Get("bag.unequipped");
            return true;
        }

        message = Loc.Get("shop.bagfull");
        return false;
    }

    public string GetBelt(int index)
    {
        return belt[index];
    }

    public void SetBelt(int index, string itemId)
    {
        belt[index] = itemId;
    }

    bool IsInBelt(string itemId)
    {
        foreach (string id in belt)
        {
            if (id == itemId) return true;
        }
        return false;
    }
}