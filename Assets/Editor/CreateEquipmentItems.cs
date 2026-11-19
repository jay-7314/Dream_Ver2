using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CreateEquipmentItems
{
    const string OutputFolder = "Assets/Data/Item/Equipment";

    class Def
    {
        public string idPrefix;
        public string koreanName;
        public EquipSlot slot;
        public WeaponKind kind;

        public Def(string idPrefix, string koreanName, EquipSlot slot, WeaponKind kind)
        {
            this.idPrefix = idPrefix;
            this.koreanName = koreanName;
            this.slot = slot;
            this.kind = kind;
        }
    }

    static readonly Def[] MainRows =
    {
        new Def("sword", "검", EquipSlot.Weapon, WeaponKind.Sword),
        new Def("axe", "도끼", EquipSlot.Weapon, WeaponKind.Axe),
        new Def("helmet", "헬멧", EquipSlot.Helmet, WeaponKind.None),
        new Def("pants", "바지", EquipSlot.Pants, WeaponKind.None),
        new Def("boots", "부츠", EquipSlot.Boots, WeaponKind.None),
        new Def("ring", "반지", EquipSlot.Ring, WeaponKind.None),
        new Def("necklace", "목걸이", EquipSlot.Necklace, WeaponKind.None),
    };

    static readonly Def ArmorDef = new Def("armor", "갑옷", EquipSlot.Armor, WeaponKind.None);

    [MenuItem("Tools/Items/Create From Main Sheet")]
    static void CreateFromMainSheet()
    {
        Sprite[] sprites = LoadSelectedSprites();
        if (sprites == null) return;

        List<List<Sprite>> rows = SplitIntoRows(sprites, MainRows.Length);
        if (rows == null)
        {
            Debug.LogError("그림이 줄 수(7)보다 적습니다. 시트가 맞는지 확인해 주세요.");
            return;
        }

        int created = 0;
        int skipped = 0;

        for (int r = 0; r < rows.Count; r++)
        {
            List<Sprite> row = rows[r].OrderBy(s => s.rect.x).ToList();

            for (int i = 0; i < row.Count; i++)
            {
                if (CreateItem(MainRows[r], i + 1, row[i])) created++;
                else skipped++;
            }

            Debug.Log(MainRows[r].koreanName + " 줄: " + row.Count + "개");
        }

        Finish(created, skipped);
    }

    [MenuItem("Tools/Items/Create Armor From Sheet")]
    static void CreateArmorFromSheet()
    {
        Sprite[] sprites = LoadSelectedSprites();
        if (sprites == null) return;

        List<Sprite> ordered = sprites
            .OrderBy(s => TrailingNumber(s.name))
            .ThenBy(s => s.name)
            .ToList();

        int created = 0;
        int skipped = 0;

        for (int i = 0; i < ordered.Count; i++)
        {
            if (CreateItem(ArmorDef, i + 1, ordered[i])) created++;
            else skipped++;
        }

        Finish(created, skipped);
    }

    [MenuItem("Tools/Items/Rebuild ItemDatabase")]
    static void RebuildDatabase()
    {
        string[] dbGuids = AssetDatabase.FindAssets("t:ItemDatabase");
        if (dbGuids.Length == 0)
        {
            Debug.LogError("ItemDatabase 에셋을 찾지 못했습니다.");
            return;
        }

        ItemDatabase db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(AssetDatabase.GUIDToAssetPath(dbGuids[0]));

        ItemData[] all = AssetDatabase.FindAssets("t:ItemData")
            .Select(g => AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(item => item != null)
            .OrderBy(item => item.type)
            .ThenBy(item => item.equipSlot)
            .ThenBy(item => item.itemId)
            .ToArray();

        db.items = all;
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();

        Debug.Log("ItemDatabase 갱신: 아이템 " + all.Length + "개");
    }

    static void Finish(int created, int skipped)
    {
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        RebuildDatabase();
        Debug.Log("장비 생성 완료: 새로 " + created + "개, 건너뜀 " + skipped + "개");
    }

    static Sprite[] LoadSelectedSprites()
    {
        Object selected = Selection.activeObject;
        if (selected == null)
        {
            Debug.LogError("Project 창에서 시트 이미지를 먼저 선택해 주세요.");
            return null;
        }

        string path = AssetDatabase.GetAssetPath(selected);
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();

        if (sprites.Length == 0)
        {
            Debug.LogError("선택한 파일에 스프라이트가 없습니다: " + path);
            return null;
        }

        return sprites;
    }

    static List<List<Sprite>> SplitIntoRows(Sprite[] sprites, int rowCount)
    {
        if (sprites.Length < rowCount) return null;

        Sprite[] sorted = sprites.OrderByDescending(s => s.rect.center.y).ToArray();

        List<int> cuts = Enumerable.Range(0, sorted.Length - 1)
            .OrderByDescending(i => sorted[i].rect.center.y - sorted[i + 1].rect.center.y)
            .Take(rowCount - 1)
            .OrderBy(i => i)
            .ToList();

        List<List<Sprite>> rows = new List<List<Sprite>>();
        int start = 0;

        foreach (int cut in cuts)
        {
            rows.Add(sorted.Skip(start).Take(cut - start + 1).ToList());
            start = cut + 1;
        }

        rows.Add(sorted.Skip(start).ToList());
        return rows;
    }

    static int TrailingNumber(string name)
    {
        int index = name.LastIndexOf('_');

        if (index >= 0 && int.TryParse(name.Substring(index + 1), out int number))
            return number;

        return int.MaxValue;
    }

    static bool CreateItem(Def def, int grade, Sprite sprite)
    {
        EnsureFolder();

        string id = def.idPrefix + "_" + grade;
        string assetPath = OutputFolder + "/" + id + ".asset";

        if (AssetDatabase.LoadAssetAtPath<ItemData>(assetPath) != null) return false;

        GetStats(def.slot, grade, out int attack, out int defense, out int price);

        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.itemId = id;
        item.displayName = def.koreanName + " " + grade + "등급";
        item.description = MakeDescription(attack, defense);
        item.icon = sprite;
        item.type = ItemType.Equipment;
        item.maxStack = 1;
        item.price = price;
        item.equipSlot = def.slot;
        item.weaponKind = def.kind;
        item.grade = grade;
        item.attackBonus = attack;
        item.defenseBonus = defense;

        AssetDatabase.CreateAsset(item, assetPath);
        return true;
    }

    static void GetStats(EquipSlot slot, int grade, out int attack, out int defense, out int price)
    {
        attack = 0;
        defense = 0;
        price = 0;

        switch (slot)
        {
            case EquipSlot.Weapon:
                attack = grade;
                price = 300 * grade;
                break;
            case EquipSlot.Helmet:
                defense = grade;
                price = 150 * grade;
                break;
            case EquipSlot.Armor:
                defense = grade * 2;
                price = 300 * grade;
                break;
            case EquipSlot.Pants:
                defense = grade;
                price = 200 * grade;
                break;
            case EquipSlot.Boots:
                defense = grade;
                price = 150 * grade;
                break;
            case EquipSlot.Ring:
                attack = grade;
                price = 250 * grade;
                break;
            case EquipSlot.Necklace:
                defense = grade;
                price = 250 * grade;
                break;
        }
    }

    static string MakeDescription(int attack, int defense)
    {
        List<string> parts = new List<string>();

        if (attack > 0) parts.Add("공격력 +" + attack);
        if (defense > 0) parts.Add("방어력 +" + defense);

        return string.Join(", ", parts);
    }

    static void EnsureFolder()
    {
        if (AssetDatabase.IsValidFolder(OutputFolder)) return;

        Directory.CreateDirectory(OutputFolder);
        AssetDatabase.Refresh();
    }
}