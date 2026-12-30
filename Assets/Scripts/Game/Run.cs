using System;

// One endless or daily run, kept across the scene load that brings each new hive.
public class Run
{
    const int PointsPerHive = 100;

    public static Run Current { get; private set; }

    public readonly int seed;
    public readonly bool daily;
    public readonly int[] boosts = new int[Boosts.All.Length];
    public int hive = 1;
    public int plates;
    public int credits;
    public bool reviveUsed;
    public bool over;

    public int Cracked => hive - 1;

    public Run(int seed, bool daily)
    {
        this.seed = seed;
        this.daily = daily;
    }

    public static void Start(bool daily)
    {
        DateTime now = DateTime.UtcNow;
        Current = new Run(daily ? DailySeed(now) : (int)(now.Ticks / 10000), daily);
    }

    public static int DailySeed(DateTime date)
    {
        return date.Year * 10000 + date.Month * 100 + date.Day;
    }

    public void Take(Boost boost)
    {
        boosts[(int)boost]++;
        if (boost == Boost.HullPlate)
        {
            plates++;
        }
        hive++;
    }

    // The daily run leaves the upgrades out, so everyone plays the same one.
    public Loadout Gear(int[] upgrades)
    {
        Loadout gear = daily ? new Loadout() : Loadout.FromUpgrades(upgrades);
        gear.Add(boosts);
        return gear;
    }

    // 100 for each hive cracked, plus the percent knocked off the one that is left.
    public int Score(int hitPoints, int startHitPoints)
    {
        return PointsPerHive * Cracked + PointsPerHive * (startHitPoints - hitPoints) / startHitPoints;
    }
}
