using UnityEngine;

public enum ItemType
{
    Potion,
    Equipment,
    Material
}

public enum EquipSlot
{
    Weapon,
    Helmet,
    Armor,
    Pants,
    Boots,
    Ring,
    Necklace
}

public enum WeaponKind
{
    None,
    Sword,
    Axe
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Dream/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemId;
    public string displayName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public ItemType type;
    public int maxStack = 1;
    public int price;

    [Header("물약")]
    [Range(0f, 1f)] public float healRatio;

    [Header("장비")]
    public EquipSlot equipSlot;
    public int grade = 1;
    public int attackBonus;
    public int defenseBonus;
    public WeaponKind weaponKind;
}