
public static class TouchInput
{
    public static bool left;
    public static bool right;

    static bool jump;
    static bool attack;
    static bool dash;

    public static void PressJump() { jump = true; }
    public static void PressAttack() { attack = true; }
    public static void PressDash() { dash = true; }

    public static bool ConsumeJump()
    {
        bool value = jump;
        jump = false;
        return value;
    }

    public static bool ConsumeAttack()
    {
        bool value = attack;
        attack = false;
        return value;
    }

    public static bool ConsumeDash()
    {
        bool value = dash;
        dash = false;
        return value;
    }

    public static void Reset()
    {
        left = false;
        right = false;
        jump = false;
        attack = false;
        dash = false;
    }
        
}
