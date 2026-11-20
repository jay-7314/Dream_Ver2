using System;
using UnityEngine;

public static class SaveData
{
    public const int SlotCount = 5;
    public const int TempSlot = SlotCount;
    public const int StageCount = 5;

    const string ExistsKey = "Exists";
    const string ClearKey = "ClearCount";
    const string GoldKey = "Gold";
    const string ScoreKey = "TotalScore";
    const string CharacterKey = "SelectedCharacter";
    const string RewardDayKey = "RewardDay";
    const string RewardCountKey = "RewardCount";
    const string IntroKey = "IntroSeen";
    const string Npc1Key = "Npc1Talked";
    const string Npc2Key = "Npc2Talked";
    const string StageSelectKey = "StageSelectSeen";

    static readonly string[] allKeys =
    {
        ExistsKey, ClearKey, GoldKey, ScoreKey, CharacterKey,
        RewardDayKey,
        RewardCountKey + "1", RewardCountKey + "2", RewardCountKey + "3",
        RewardCountKey + "4", RewardCountKey + "5",
        IntroKey, Npc1Key, Npc2Key, StageSelectKey,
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

    // ---------- 오늘 클리어 횟수 (0시에 초기화) ----------
    static int TodayNumber()
    {
        DateTime now = DateTime.Now;
        return now.Year * 10000 + now.Month * 100 + now.Day;
    }

    static void ResetRewardIfNewDay()
    {
        int today = TodayNumber();
        if (PlayerPrefs.GetInt(Key(RewardDayKey), 0) == today) return;

        for (int stage = 1; stage <= StageCount; stage++)
        {
            PlayerPrefs.DeleteKey(Key(RewardCountKey + stage));
        }
        PlayerPrefs.SetInt(Key(RewardDayKey), today);
        PlayerPrefs.Save();
    }

    public static int GetTodayClearCount(int stage)
    {
        stage = Mathf.Clamp(stage, 1, StageCount);
        ResetRewardIfNewDay();
        return PlayerPrefs.GetInt(Key(RewardCountKey + stage), 0);
    }

    public static void AddTodayClearCount(int stage)
    {
        stage = Mathf.Clamp(stage, 1, StageCount);
        ResetRewardIfNewDay();
        PlayerPrefs.SetInt(Key(RewardCountKey + stage), GetTodayClearCount(stage) + 1);
        PlayerPrefs.Save();
    }

    // ---------- 한 번만 보여 주기 표시(플래그) ----------
    public static bool IntroSeen
    {
        get { return PlayerPrefs.GetInt(Key(IntroKey), 0) == 1; }
    }

    public static void SetIntroSeen()
    {
        PlayerPrefs.SetInt(Key(IntroKey), 1);
        PlayerPrefs.Save();
    }

    public static int GetNpcStage(int npc)
    {
        return PlayerPrefs.GetInt(Key(npc == 1 ? Npc1Key : Npc2Key), 0);
    }

    public static void SetNpcStage(int npc, int stage)
    {
        PlayerPrefs.SetInt(Key(npc == 1 ? Npc1Key : Npc2Key), stage);
        PlayerPrefs.Save();
    }

    public static bool StageSelectSeen
    {
        get
        {
            return PlayerPrefs.GetInt(Key(StageSelectKey), 0) == 1;
        }
    }

    public static void SetStageSelectSeen()
    {
        PlayerPrefs.SetInt(Key(StageSelectKey), 1);
        PlayerPrefs.Save();
    }
}