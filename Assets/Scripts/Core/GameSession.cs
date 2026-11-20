using UnityEngine;

public class GameSession
{
    public static Vector3 respawnPosition;
    public static bool hasRespawn;
    public static int deathCount;

    static readonly int[] baseGold = { 1000, 2000, 3000, 4000, 5000 };
    const int goldPerDeath = 100;
    const float decayPerClear = 0.2f;
    const float minRate = 0.3f;

    public static int CalcClearGold(int stage)
    {
        int index = Mathf.Clamp(stage, 1, baseGold.Length) - 1;
        int gold = Mathf.Max(0, baseGold[index] - goldPerDeath * deathCount);

        int count = SaveData.GetTodayClearCount(stage);
        float rate = Mathf.Max(minRate, 1f - decayPerClear * count);

        return Mathf.RoundToInt(gold * rate);
    }

    public static void ResetRun()
    {
        deathCount = 0;
        hasRespawn = false;
        respawnPosition = Vector3.zero;
    }
}