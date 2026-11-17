using UnityEngine;

public static class SaveData
{
    const string ClearKey = "ClearCount";
    const string GoldKey = "Gold";
    const string ScoreKey = "TotalScore";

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
