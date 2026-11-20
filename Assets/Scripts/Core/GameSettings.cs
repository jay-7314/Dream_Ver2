using UnityEngine;

public class GameSettings : MonoBehaviour
{
    const string SkipKey = "SkipStage1Talk";

    public static bool SkipStage1Talk
    {
        get { return PlayerPrefs.GetInt(SkipKey, 0)==1; }
        set
        {
            PlayerPrefs.SetInt(SkipKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
