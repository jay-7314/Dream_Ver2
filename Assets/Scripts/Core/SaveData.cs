using UnityEngine;

public static class SaveData
{
    const string ClearKey = "ClearCount";
    const string GoldKey = "Gold";
    const string ScoreKey = "TotalScore";
    const string PotionKey = "PotionCount";

    public static int ClearCount
    {
        get { return PlayerPrefs.GetInt(ClearKey, 0); }
    }

    public static int Gold
    {
        get { return PlayerPrefs.GetInt(GoldKey, 0); }
    }

    public static int TotalScore
    {
        get { return PlayerPrefs.GetInt(ScoreKey, 0); }
    }

    public static int Potion => PlayerPrefs.GetInt(PotionKey, 0);

    public static bool SpendGold(int price)
    {
        if (Gold < price) return false;
        PlayerPrefs.SetInt(GoldKey, Gold - price);
        PlayerPrefs.Save();
        return true;
    }

    public static void AddPotion(int count)
    {
        PlayerPrefs.SetInt(PotionKey, Potion+count);
        PlayerPrefs.Save();
    }

    public static bool UsePotion()
    {
        if(Potion <= 0) return false;
        PlayerPrefs.SetInt(PotionKey, Potion - 1);
        PlayerPrefs.Save();
        return true;
    }

    public static void AddClearResult(int gold, int score)
    {
        PlayerPrefs.SetInt(ClearKey, ClearCount + 1);
        PlayerPrefs.SetInt(GoldKey, Gold + gold);
        PlayerPrefs.SetInt(ScoreKey, TotalScore + score);
        PlayerPrefs.Save();
    }

    public static void AddGold(int gold)
    {
        PlayerPrefs.SetInt(GoldKey, Gold + gold);
        PlayerPrefs.Save();
    }
}
