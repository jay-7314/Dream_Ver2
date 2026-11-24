using UnityEngine;
using UnityEngine.SceneManagement;

public class StageDifficulty : MonoBehaviour
{
    public const int MaxStage = 5;

    const float healthPerStage = 0.25f;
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

    public static float AttackSpeedMultiplier
    {
        get
        {
            return 1f + AttackSpeedPerStage * (Stage - 1);
        }
    }
}
