// What upgrades and boosts add up to. The defaults change nothing.
public class Loadout
{
    public int launchPercent = 100;
    public int startDrones;
    public int championPercent = 100;
    public int chargeDrones = ChargeMeter.DronesToFill;
    public float championReach; // lane units added to the path it clears
    public int offColourSaving;
    public int mitePercent = 100;
    public int gateBonus;
    public int shellPercent = 100;

    public static Loadout FromUpgrades(int[] upgrades)
    {
        return new Loadout
        {
            launchPercent = 100 + Upgrades.Gain(Upgrade.FireRate, upgrades),
            championPercent = 100 + Upgrades.Gain(Upgrade.Champion, upgrades),
            startDrones = Upgrades.Gain(Upgrade.StartDrones, upgrades)
        };
    }

    public void Add(int[] boosts)
    {
        launchPercent += 15 * boosts[(int)Boost.RapidLaunch];
        startDrones += 60 * boosts[(int)Boost.FullBay];
        championPercent += 60 * boosts[(int)Boost.HeavyChampion];
        chargeDrones -= chargeDrones * 15 * boosts[(int)Boost.QuickCharge] / 100;
        championReach += 0.5f * boosts[(int)Boost.WideChampion];
        offColourSaving += boosts[(int)Boost.ToughDrones];
        mitePercent -= 8 * boosts[(int)Boost.SlowWaves];
        gateBonus += boosts[(int)Boost.BiggerGate];
        shellPercent -= 12 * boosts[(int)Boost.ThinShell];
    }

    public void Fit(Mothership mothership, Champion champion)
    {
        mothership.Fit(launchPercent / 100f, startDrones);
        mothership.Meter.SetNeeded(chargeDrones);
        champion.Fit(championPercent, championReach);
    }
}
