public static class StageFlow
{
    public static float Multiplier = 1f;
    public static bool Stopped;

    public static float Current
    {
        get { return Stopped ? 0f : Multiplier; }
    }
}