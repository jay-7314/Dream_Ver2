using System.Collections.Generic;
using UnityEngine;

public class PlayerEquipStats : MonoBehaviour
{
    class Buff
    {
        public int attack;
        public int defense;
        public float endTime;
    }

    [SerializeField] ItemDatabase database;
    [SerializeField] float defenseScale = 5f;

    List<Buff> buffs = new List<Buff>();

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

            return total + BuffAttack + SaveData.BonusAttack;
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
            return baseDefense + Defense + BuffDefense + SaveData.BonusDefense;
        }
    }

    int BuffAttack
    {
        get
        {
            int total = 0;
            foreach (Buff b in buffs)
            {
                if (Time.time < b.endTime) total += b.attack;
            }
            return total;
        }
    }

    int BuffDefense
    {
        get
        {
            int total = 0;
            foreach (Buff b in buffs)
            {
                if (Time.time < b.endTime) total += b.defense;
            }
            return total;
        }
    }

    public void AddBuff(int attack, int defense, float seconds)
    {
        buffs.RemoveAll(b => Time.time >= b.endTime);

        Buff buff = new Buff();
        buff.attack = attack;
        buff.defense = defense;
        buff.endTime = Time.time + seconds;
        buffs.Add(buff);
    }

    public void ClearBuffs()
    {
        buffs.Clear();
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

    [ContextMenu("Test Buff")]
    void TestBuff()
    {
        AddBuff(100, 10, 10f);
        Debug.Log("테스트 버프: 공격 +100, 방어 +10, 10초");
    }
}