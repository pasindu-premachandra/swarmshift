// Stars are for speed: one for the win, two and three for winning inside these times (seconds).
public static class StarRule
{
    public const int Most = 3;

    static readonly int[] Three = { 13, 30, 29, 33, 39, 28, 36, 32, 41, 58, 45, 50, 63, 54, 73 };
    static readonly int[] Two = { 20, 42, 40, 46, 54, 40, 50, 45, 57, 80, 63, 70, 85, 74, 98 };

    // Seconds a win must stay inside for this many stars.
    public static int Limit(int level, int stars)
    {
        return stars == Most ? Three[level - 1] : Two[level - 1];
    }

    public static int For(int level, float time)
    {
        return time <= Three[level - 1] ? 3 : time <= Two[level - 1] ? 2 : 1;
    }
}
