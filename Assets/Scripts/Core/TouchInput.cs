public static class TouchInput
{
    public static bool left, right;
    static bool jump, attack, dash, interact;

    public static void PressJump() { jump = true; }
    public static void PressAttack() { attack = true; }
    public static void PressDash() { dash = true; }
    public static void PressInteract() { interact = true; }

    public static bool ConsumeJump() { bool v = jump; jump = false; return v; }
    public static bool ConsumeAttack() { bool v = attack; attack = false; return v; }
    public static bool ConsumeDash() { bool v = dash; dash = false; return v; }
    public static bool ConsumeInteract() { bool v = interact; interact = false; return v; }

    public static void Reset()
    {
        left = false;
        right = false;
        jump = false;
        attack = false;
        dash = false;
        interact = false;
    }
}