using UnityEngine;
using UnityEngine.SceneManagement;

public class StageDifficulty : MonoBehaviour
{
    public const int MaxStage = 5;

    const float healthPerStage = 0.5f;
    const float attackPerStage = 0.3f;
    const float AttackSpeedPerStage = 0.1f;

    public static int Stage
    {
        get
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName.StartsWith("Stage") && int.TryParse(sceneName.Substring(5), out int n))
            {
                return Mathf.Clamp(n, 1, MaxStage);
            }
            return 1;
        }
    }

    public static float HealthMultiplier
    {
        get { return 1f + healthPerStage * (Stage - 1); }
    }

    public static float AttackMultiplier
    {
        get { return 1f + attackPerStage * (Stage - 1); }
    }

    public static float AttackSpeedMultiplier
    {
        get
        {
            return 1f + AttackSpeedPerStage * (Stage - 1);
        }
    }

    public static int ScaleDamage(int baseDamage)
    {
        return Mathf.Max(1, Mathf.RoundToInt(baseDamage * AttackMultiplier));
    }
}