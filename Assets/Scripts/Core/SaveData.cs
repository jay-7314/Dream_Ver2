using System;
using UnityEngine;
using System.Collections.Generic;

public enum StatType { Health, Attack, Defense }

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
    const string Npc3Key = "Npc3Talked";
    const string StageSelectKey = "StageSelectSeen";
    const string LevelKey = "Level";
    const string ExpKey = "Exp";
    const string StatPointKey = "StatPoints";
    const string StatHealthKey = "StatHealth";
    const string StatAttackKey = "StatAttack";
    const string StatDefenseKey = "StatDefense";
    const string SpentScoreKey = "SpentScore";
    const string SkillOwnKey = "SkillOwn_";
    const string EquipKey = "EquipSkill_";
    const string SavedAtKey = "CloudSavedAt";
    const string SkipTalkKey = "SkipTalk";

    public const int SkillSlotCount = 3;
    public const int MaxLevel = 30;
    public const int PointsPerLevel = 3;
    public static event Action LeveledUp;
    public static bool IsLoadedGame { get; private set; }

    // 스탯 포인트 1개가 올려 주는 양
    public const int HealthPerPoint = 1;
    public const int AttackPerPoint = 1;
    public const int DefensePerPoint = 1;


    static readonly string[] allKeys =
    {
        ExistsKey, ClearKey, GoldKey, ScoreKey, CharacterKey,
        RewardDayKey,
        RewardCountKey + "1", RewardCountKey + "2", RewardCountKey + "3",
        RewardCountKey + "4", RewardCountKey + "5",
        IntroKey, Npc1Key, Npc2Key, Npc3Key,StageSelectKey,
        LevelKey, ExpKey, StatPointKey,
        StatHealthKey, StatAttackKey, StatDefenseKey,SkipTalkKey,
        SpentScoreKey,
        SkillOwnKey + "rage", SkillOwnKey + "fury", SkillOwnKey + "guard",
        SkillOwnKey + "bulwark", SkillOwnKey + "swift", SkillOwnKey + "gale",
        SkillOwnKey + "heal", EquipKey + "0", EquipKey + "1", EquipKey + "2"
    };

    public static int CurrentSlot { get; private set; }
    public static bool HasActiveSlot { get; private set; }
    public static bool IsTemporary => CurrentSlot == TempSlot;

    static readonly string[] SkillIds = { "rage", "fury", "guard", "bulwark", "swift", "gale", "heal" };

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
        HasActiveSlot = true;
        IsLoadedGame = true;
        Inventory.Reset();
    }

    public static void StartNewGame(int slot, int characterIndex)
    {
        DeleteSlot(slot);
        SelectSlot(slot);
        GameSettings.SkipStage1Talk = false;
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
        PlayerPrefs.SetInt(Key(slot, CharacterKey), characterIndex);
        PlayerPrefs.Save();
    }

    public static void StartTemporaryGame(int characterIndex)
    {
        DeleteSlot(TempSlot);
        CurrentSlot = TempSlot;
        GameSettings.SkipStage1Talk = false;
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

    // 저장된 진행을 다른 슬롯에 복사한다. 현재 슬롯은 그대로 둔다.
    public static void SaveCurrentToSlot(int slot)
    {
        if (IsTemporary) return;
        slot = Mathf.Clamp(slot, 0, SlotCount - 1);
        if (slot == CurrentSlot) return;

        DeleteSlot(slot);
        foreach (string name in allKeys)
        {
            if (PlayerPrefs.HasKey(Key(CurrentSlot, name)))
            {
                PlayerPrefs.SetInt(Key(slot, name), PlayerPrefs.GetInt(Key(CurrentSlot, name)));
            }
        }
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
        InventorySave.Copy(CurrentSlot, slot);
        PlayerPrefs.Save();
    }


    public static void DeleteSlot(int slot)
    {
        foreach (string name in allKeys)
        {
            PlayerPrefs.DeleteKey(Key(slot, name));
        }
        InventorySave.Delete(slot);
        PlayerPrefs.DeleteKey(Key(slot, SavedAtKey));
        PlayerPrefs.Save();
    }

    public static Dictionary<string, int> ExportSlot(int slot)
    {
        Dictionary<string, int> result = new Dictionary<string, int>();
        foreach(string name in allKeys)
        {
            string key = Key(slot, name);
            if (PlayerPrefs.HasKey(key))
            {
                result[name] = PlayerPrefs.GetInt(key);
            }
        }
        return result;
    }

    public static void ImportSlot(int slot, Dictionary<string,int> values)
    {
        DeleteSlot(slot);

        foreach(KeyValuePair<string, int> pair in values)
        {
            if (Array.IndexOf(allKeys, pair.Key) < 0) continue;
            PlayerPrefs.SetInt(Key(slot, pair.Key), pair.Value);
        }
        PlayerPrefs.SetInt(Key(slot, ExistsKey), 1);
        PlayerPrefs.Save();
        Inventory.Reset();
    }

    // 서버와 마지막으로 맞춘 시각 (0이면 맞춘 적 없음)
    public static long GetSavedAt(int slot)
    {
        string text = PlayerPrefs.GetString(Key(slot, SavedAtKey), "0");
        return long.TryParse(text, out long value) ? value : 0;
    }

    public static void SetSavedAt(int slot, long ms)
    {
        PlayerPrefs.SetString(Key(slot, SavedAtKey), ms.ToString());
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

    static string NpcKey(int npc)
    {
        switch (npc)
        {
            case 1: return Npc1Key;
            case 2: return Npc2Key;
            default: return Npc3Key;
        }
    }

    public static int GetNpcStage(int npc)
    {
        return PlayerPrefs.GetInt(Key(NpcKey(npc)), 0);
    }

    public static void SetNpcStage(int npc, int stage)
    {
        PlayerPrefs.SetInt(Key(NpcKey(npc)), stage);
        PlayerPrefs.Save();
    }

    public static bool StageSelectSeen
    {
        get { return PlayerPrefs.GetInt(Key(StageSelectKey), 0) == 1; }
    }

    public static void SetStageSelectSeen()
    {
        PlayerPrefs.SetInt(Key(StageSelectKey), 1);
        PlayerPrefs.Save();
    }

    // ---------- 레벨, 경험치 ----------
    public static int Level
    {
        get { return PlayerPrefs.GetInt(Key(LevelKey), 1); }
    }

    public static int Exp
    {
        get { return PlayerPrefs.GetInt(Key(ExpKey), 0); }
    }

    public static int StatPoints
    {
        get { return PlayerPrefs.GetInt(Key(StatPointKey), 0); }
    }

    // 대사 건너뛰기 (슬롯별로 저장)
    public static bool SkipTalk
    {
        get { return PlayerPrefs.GetInt(Key(SkipTalkKey), 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(Key(SkipTalkKey), value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // 다음 레벨로 가는 데 필요한 경험치 (50, 75, 100 ...)
    public static int ExpToNext(int level)
    {
        return 50 + 25 * (level - 1);
    }

    // 경험치를 더하고, 오른 레벨 수를 돌려준다.
    public static int AddExp(int amount)
    {
        if (Level >= MaxLevel) return 0;

        int level = Level;
        int exp = Exp + amount;
        int gained = 0;

        while (level < MaxLevel && exp >= ExpToNext(level))
        {
            exp -= ExpToNext(level);
            level++;
            gained++;
        }
        if (level >= MaxLevel) exp = 0;

        PlayerPrefs.SetInt(Key(LevelKey), level);
        PlayerPrefs.SetInt(Key(ExpKey), exp);
        PlayerPrefs.SetInt(Key(StatPointKey), StatPoints + gained * PointsPerLevel);
        PlayerPrefs.Save();
        if (gained > 0) LeveledUp?.Invoke();
        return gained;
    }

    // ---------- 스탯 포인트 사용 ----------
    static string StatKey(StatType type)
    {
        switch (type)
        {
            case StatType.Health: return StatHealthKey;
            case StatType.Attack: return StatAttackKey;
            default: return StatDefenseKey;
        }
    }

    // 이 스탯에 포인트를 몇 개 썼는지
    public static int GetStat(StatType type)
    {
        return PlayerPrefs.GetInt(Key(StatKey(type)), 0);
    }

    // 포인트 1개를 써서 스탯을 올린다. 포인트가 없으면 false.
    public static bool SpendStatPoint(StatType type)
    {
        if (StatPoints <= 0) return false;

        PlayerPrefs.SetInt(Key(StatKey(type)), GetStat(type) + 1);
        PlayerPrefs.SetInt(Key(StatPointKey), StatPoints - 1);
        PlayerPrefs.Save();
        return true;
    }

    // 포인트로 올라간 실제 수치
    public static int BonusHealth => GetStat(StatType.Health) * HealthPerPoint;
    public static int BonusAttack => GetStat(StatType.Attack) * AttackPerPoint;
    public static int BonusDefense => GetStat(StatType.Defense) * DefensePerPoint;

    // ---------- 스킬 구매 ----------
    public static int SpentScore
    {
        get { return PlayerPrefs.GetInt(Key(SpentScoreKey), 0); }
    }

    public static int AvailableScore
    {
        get { return TotalScore - SpentScore; }
    }

    public static bool HasSkill(string skillId)
    {
        return PlayerPrefs.GetInt(Key(SkillOwnKey + skillId), 0) == 1;
    }

    // 점수가 충분하고 아직 안 샀을 때만 구매한다.
    public static bool BuySkill(string skillId, int price)
    {
        if (HasSkill(skillId)) return false;
        if (AvailableScore < price) return false;

        PlayerPrefs.SetInt(Key(SpentScoreKey), SpentScore + price);
        PlayerPrefs.SetInt(Key(SkillOwnKey + skillId), 1);
        PlayerPrefs.Save();
        return true;
    }

    // ---------- 스킬 장착 ----------
    // 이 칸에 장착된 스킬 id. 비어 있으면 "" 를 돌려준다.
    public static string GetEquippedSkill(int slot)
    {
        int code = PlayerPrefs.GetInt(Key(EquipKey + slot), 0);
        if (code <= 0 || code > SkillIds.Length) return "";
        return SkillIds[code - 1];
    }

    // 산 스킬만 장착할 수 있다. 같은 스킬이 다른 칸에 있으면 그 칸은 비운다.
    public static bool EquipSkill(int slot, string skillId)
    {
        if (slot < 0 || slot >= SkillSlotCount) return false;
        int index = Array.IndexOf(SkillIds, skillId);
        if (index < 0 || !HasSkill(skillId)) return false;

        for (int i = 0; i < SkillSlotCount; i++)
        {
            if (GetEquippedSkill(i) == skillId)
            {
                PlayerPrefs.SetInt(Key(EquipKey + i), 0);
            }
        }
        PlayerPrefs.SetInt(Key(EquipKey + slot), index + 1);
        PlayerPrefs.Save();
        return true;
    }

    public static void UnequipSkill(int slot)
    {
        if (slot < 0 || slot >= SkillSlotCount) return;
        PlayerPrefs.SetInt(Key(EquipKey + slot), 0);
        PlayerPrefs.Save();
    }
}