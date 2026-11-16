using UnityEngine;

public class GameSession
{
    public static Vector3 respawnPosition;
    public static bool hasRespawn;
    public static int deathCount;

    const int baseGold = 1000;
    const int goldPerDeath = 100;

    public static int CalcClearGold()
    {
        return Mathf.Max(0, baseGold - goldPerDeath * deathCount);
    }

    public static void ResetRun()
    {
        deathCount = 0;
        hasRespawn = false;
        respawnPosition = Vector3.zero;
    }
}
