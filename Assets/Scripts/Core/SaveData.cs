using UnityEngine;
using UnityEngine.InputSystem;

public static class SaveData
{
    public const int SlotCount = 5;
    public const int TempSlot = SlotCount;
    public const int StageCount = 5;

    const string ExistsKey = "Exists";
    const string ClearKey = "ClearCount";
    const string GoldKey = "Gold";
    const string ScoreKey = "TotalScore";
    const string PotionKey = "PotionCount";
    const string CharacterKey = "SelectedCharacter";
    const string StageClearKey = "StageCleared_";

    static readonly string[] allKeys =
    {
        ExistsKey, ClearKey, GoldKey, ScoreKey, PotionKey, CharacterKey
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
        PlayerPrefs.SetInt(Key(TempSlot, CharacterKey), characterIndex);
        PlayerPrefs.Save();
    }

    public static void SaveTemporaryToSlot(int slot)
    {
        if (!IsTemporary) return;
        slot = Mathf.Clamp(slot, 0, SlotCount - 1);

        DeleteSlot(slot);
        foreach(string name in allKeys)
        {
            if (PlayerPrefs.HasKey(Key(TempSlot, name)))
            {
                PlayerPrefs.SetInt(Key(slot, name), PlayerPrefs.GetInt(Key(TempSlot, name)));
            }
        }
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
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
        for (int stage = 1; stage <= StageCount; stage++)
        {
            PlayerPrefs.DeleteKey(Key(slot, StageClearKey + stage));
        }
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

    public static int Potion => PlayerPrefs.GetInt(Key(PotionKey), 0);

    public static int SelectedCharacter => PlayerPrefs.GetInt(Key(CharacterKey), 0);

    public static bool IsStageCleared(int stage)
    {
        return PlayerPrefs.GetInt(Key(StageClearKey + stage), 0) == 1;
    }

    public static void SetStageCleared(int stage)
    {
        PlayerPrefs.SetInt(Key(StageClearKey + stage), 1);
        PlayerPrefs.Save();
    }

    public static bool SpendGold(int price)
    {
        if (Gold < price) return false;
        PlayerPrefs.SetInt(Key(GoldKey), Gold - price);
        PlayerPrefs.Save();
        return true;
    }

    public static void AddPotion(int count)
    {
        PlayerPrefs.SetInt(Key(PotionKey), Potion + count);
        PlayerPrefs.Save();
    }

    public static bool UsePotion()
    {
        if (Potion <= 0) return false;
        PlayerPrefs.SetInt(Key(PotionKey), Potion - 1);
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