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
        int baseValue = baseGold[index];

        // 죽은 횟수만큼 깎은 골드
        int afterDeath = Mathf.Max(0, baseValue - goldPerDeath * deathCount);

        // 오늘 같은 스테이지를 깬 횟수만큼 깎은 비율
        int count = SaveData.GetTodayClearCount(stage);
        float rate = Mathf.Max(minRate, 1f - decayPerClear * count);

        int gold = Mathf.RoundToInt(afterDeath * rate);

        // 어떤 경우에도 기본 골드의 30% 밑으로는 내려가지 않게 한다
        int floor = Mathf.RoundToInt(baseValue * minRate);
        return Mathf.Max(floor, gold);
    }

    public static void ResetRun()
    {
        deathCount = 0;
        hasRespawn = false;
        respawnPosition = Vector3.zero;
    }
}