// Prices and gains of the three upgrades, ten levels each.
public static class Upgrades
{
    public const int Count = 3;
    public const int Levels = 10;

    static readonly int[] Prices = { 60, 100, 150, 220, 300, 400, 520, 660, 820, 1000 };
    static readonly int[] GainPerLevel = { 2, 10, 4 }; // percent, percent, drones
    public static readonly string[] Names = { "FIRE RATE", "CHAMPION", "STARTING DRONES" };
    static readonly string[] Lines = { "+{0}% drones each second", "+{0}% damage to the hive", "+{0} drones burst out first" };

    public static int Gain(Upgrade upgrade, int[] owned)
    {
        return GainPerLevel[(int)upgrade] * owned[(int)upgrade];
    }

    // 0 when the upgrade is at its last level.
    public static int Price(int level)
    {
        return level < Levels ? Prices[level] : 0;
    }

    public static string Line(Upgrade upgrade, int level)
    {
        return string.Format(Lines[(int)upgrade], GainPerLevel[(int)upgrade] * level);
    }
}
