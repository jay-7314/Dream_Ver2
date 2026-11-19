using UnityEngine;

public static class SaveData
{
    public const int SlotCount = 5;
    public const int TempSlot = SlotCount;

    const string ExistsKey = "Exists";
    const string ClearKey = "ClearCount";
    const string GoldKey = "Gold";
    const string ScoreKey = "TotalScore";
    const string CharacterKey = "SelectedCharacter";

    static readonly string[] allKeys =
    {
        ExistsKey, ClearKey, GoldKey, ScoreKey, CharacterKey
    };

    public static int CurrentSlot { get; private set; }
    public static bool IsTemporary => CurrentSlot == TempSlot;

    static string Key(int slot, string name)
    {
        return "Slot" + slot + "_" + name;
    }

    static string Key(string name)
    {
        return Key(CurrentSlot, name);
    }

    // ---------- 슬롯 관리 ----------
    public static bool HasSlot(int slot)
    {
        return PlayerPrefs.GetInt(Key(slot, ExistsKey), 0) == 1;
    }

    public static void SelectSlot(int slot)
    {
        CurrentSlot = Mathf.Clamp(slot, 0, SlotCount - 1);
        Inventory.Reset();
    }

    public static void StartNewGame(int slot, int characterIndex)
    {
        DeleteSlot(slot);
        SelectSlot(slot);
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
        PlayerPrefs.SetInt(Key(slot, CharacterKey), characterIndex);
        PlayerPrefs.Save();
    }

    public static void StartTemporaryGame(int characterIndex)
    {
        DeleteSlot(TempSlot);
        CurrentSlot = TempSlot;
        Inventory.Reset();
        PlayerPrefs.SetInt(Key(TempSlot, CharacterKey), characterIndex);
        PlayerPrefs.Save();
    }

    public static void SaveTemporaryToSlot(int slot)
    {
        if (!IsTemporary) return;
        slot = Mathf.Clamp(slot, 0, SlotCount - 1);

        DeleteSlot(slot);
        foreach (string name in allKeys)
        {
            if (PlayerPrefs.HasKey(Key(TempSlot, name)))
            {
                PlayerPrefs.SetInt(Key(slot, name), PlayerPrefs.GetInt(Key(TempSlot, name)));
            }
        }
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
        InventorySave.Copy(TempSlot, slot);
        DeleteSlot(TempSlot);
        SelectSlot(slot);
        PlayerPrefs.Save();
    }

    public static void DeleteSlot(int slot)
    {
        foreach (string name in allKeys)
        {
            PlayerPrefs.DeleteKey(Key(slot, name));
        }
        InventorySave.Delete(slot);
        PlayerPrefs.Save();
    }

    // ---------- 슬롯 목록 화면에서 읽는 값 ----------
    public static int GetCharacter(int slot)
    {
        return PlayerPrefs.GetInt(Key(slot, CharacterKey), 0);
    }

    public static int GetClearCount(int slot)
    {
        return PlayerPrefs.GetInt(Key(slot, ClearKey), 0);
    }

    public static int GetGold(int slot)
    {
        return PlayerPrefs.GetInt(Key(slot, GoldKey), 0);
    }

    // ---------- 현재 슬롯의 값 ----------
    public static int ClearCount
    {
        get { return PlayerPrefs.GetInt(Key(ClearKey), 0); }
    }

    public static int Gold
    {
        get { return PlayerPrefs.GetInt(Key(GoldKey), 0); }
    }

    public static int TotalScore
    {
        get { return PlayerPrefs.GetInt(Key(ScoreKey), 0); }
    }

    public static int SelectedCharacter => PlayerPrefs.GetInt(Key(CharacterKey), 0);

    public static bool SpendGold(int price)
    {
        if (Gold < price) return false;
        PlayerPrefs.SetInt(Key(GoldKey), Gold - price);
        PlayerPrefs.Save();
        return true;
    }

    public static void SetSelectedCharacter(int index)
    {
        PlayerPrefs.SetInt(Key(CharacterKey), index);
        PlayerPrefs.Save();
    }

    public static void AddClearResult(int gold, int score)
    {
        PlayerPrefs.SetInt(Key(ClearKey), ClearCount + 1);
        PlayerPrefs.SetInt(Key(GoldKey), Gold + gold);
        PlayerPrefs.SetInt(Key(ScoreKey), TotalScore + score);
        PlayerPrefs.Save();
    }

    public static void AddGold(int gold)
    {
        PlayerPrefs.SetInt(Key(GoldKey), Gold + gold);
        PlayerPrefs.Save();
    }
}