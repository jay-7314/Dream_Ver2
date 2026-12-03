
public static class GameSettings
{
    public static bool SkipStage1Talk
    {
        get { return SaveData.SkipTalk; }
        set { SaveData.SkipTalk = value; }
    }
}
