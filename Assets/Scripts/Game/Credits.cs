// What a win pays. Nothing else gives credits.
public static class Credits
{
    public static int ForLevel(int level, bool firstWin)
    {
        int first = 90 + 10 * level;
        return firstWin ? first : first / 4;
    }

    // Each hive of a run pays a little more than the last.
    public static int ForHive(int hive)
    {
        return 10 + 4 * hive;
    }
}
