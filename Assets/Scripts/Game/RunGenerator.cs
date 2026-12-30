// Lays out hive number n of a run from its seed. Whole numbers only (hundredths), so every platform gets the same layout.
public static class RunGenerator
{
    enum Pattern
    {
        Single, // a good gate beside a cut
        TwoRows,
        Slider,
        Grower,
        CutBehind,
        BothHelp
    }

    const int Patterns = 6;
    const int RingZ = 600;
    const int Half = 250;

    // Drones a second a good player brings to the hive through each pattern, measured in the simulator
    static readonly int[] Power = { 0, 74, 58, 62, 0, 74 };

    public static RunLayout Make(int seed, int hive, Loadout gear)
    {
        var random = new RunRandom(seed, hive, 0);
        Pattern pattern = PatternFor(seed, hive);
        int side = random.Range(0, 1) == 0 ? -1 : 1; // the side of the good gate
        int gateZ = random.Range(12, 13) * 100;
        int power = Power[(int)pattern];
        var layout = new RunLayout();

        switch (pattern)
        {
            case Pattern.Single:
                int copies = hive == 1 ? 3 : random.Range(3, 4);
                power = copies * 19;
                layout.gates = new[] { Gate(side * Half, gateZ, copies), Gate(-side * Half, gateZ, -5 * random.Range(2, 4)) };
                break;
            case Pattern.TwoRows:
                layout.gates = new[]
                {
                    Gate(side * Half, 1100, 2), Gate(-side * Half, 1100, -2 * random.Range(3, 5)),
                    Gate(side * Half, 1800, 2), Gate(-side * Half, 1800, -2 * random.Range(4, 7))
                };
                break;
            case Pattern.Slider:
                layout.gates = new[] { Slider(side * 120, 1300, 4, 180, 260, 600) };
                break;
            case Pattern.Grower:
                RunLayout.GatePlace grower = Gate(side * Half, gateZ, 2);
                grower.growEvery = random.Range(6, 8) * 10;
                grower.growCap = 4;
                layout.gates = random.Range(0, 1) == 0 ? new[] { grower } : new[] { grower, Gate(-side * Half, gateZ, -12) };
                break;
            case Pattern.CutBehind:
                int first = random.Range(3, 4);
                power = first * 14;
                layout.gates = new[] { Gate(side * Half, 1200, first), Gate(-side * Half, 1200, -10), Slider(side * Half, 1900, -12, 120, 120, 500) };
                break;
            default:
                layout.gates = new[] { Gate(side * Half, gateZ, 4), Gate(-side * Half, gateZ, 2) };
                break;
        }

        AddGateBonus(layout.gates, gear.gateBonus);
        PlaceRings(layout, random, pattern == Pattern.Slider, side);
        SetDifficulty(layout, random, hive, power, gear);
        return layout;
    }

    // Every pattern comes once in each block of six, the plain one first of all, and never the same one twice in a row.
    static Pattern PatternFor(int seed, int hive)
    {
        int block = (hive - 1) / Patterns;
        int[] order = Block(seed, block);
        if (block > 0 && Block(seed, block - 1)[Patterns - 1] == order[0])
        {
            (order[0], order[1]) = (order[1], order[0]);
        }
        return (Pattern)order[(hive - 1) % Patterns];
    }

    static int[] Block(int seed, int block)
    {
        int[] order = new RunRandom(seed, block, 2).Shuffled(Patterns);
        if (block == 0)
        {
            int plain = System.Array.IndexOf(order, (int)Pattern.Single);
            (order[0], order[plain]) = (order[plain], order[0]);
        }
        return order;
    }

    // Both wave colours have a ring in front of the good gate, so the right ring never costs the right gate.
    static void PlaceRings(RunLayout layout, RunRandom random, bool wide, int side)
    {
        int[] colours = random.Shuffled(3);
        int outer = wide ? 240 : 360;
        int inner = wide ? 0 : 120;
        int far = wide ? 300 : 250;
        layout.colours = new[] { (UnitColour)(colours[0] + 1), (UnitColour)(colours[1] + 1) };
        layout.rings = new[]
        {
            Ring(side * outer, layout.colours[0]), Ring(side * inner, layout.colours[1]), Ring(-side * far, (UnitColour)(colours[2] + 1))
        };
    }

    static void SetDifficulty(RunLayout layout, RunRandom random, int hive, int power, Loadout gear)
    {
        int step = hive - 1;
        int tenths = 160; // seconds of a good player's fire the hive takes
        for (int i = 0; i < step; i++)
        {
            tenths += tenths * 17 / 100;
        }
        int full = power * tenths / 10;
        int speed = System.Math.Min(560, 250 + 19 * step);

        layout.hive = System.Math.Max(1, full * gear.shellPercent / 100 / 10 * 10);
        layout.championDamage = power * (10 + step) / 10; // grows slower than the hive, so champions alone never keep up
        layout.firstWave = 2f;
        layout.waveInterval = System.Math.Max(35, 120 - 9 * step) / 100f;
        layout.mitesPerWave = System.Math.Min(13, 5 + step / 2);
        layout.miteSpeed = speed * gear.mitePercent / 100 / 100f;
        layout.waveSeed = random.Range(1, 9999);
        layout.colourTime = random.Range(100, 125) / 10f;
        layout.previewTime = 5.8f;
        layout.offColourCost = 4 - gear.offColourSaving;
    }

    // Only the nearest row of good gates grows, so two rows do not both multiply the bonus.
    static void AddGateBonus(RunLayout.GatePlace[] gates, int bonus)
    {
        for (int i = 0; i < gates.Length; i++)
        {
            if (gates[i].value > 0 && gates[i].z <= gates[0].z)
            {
                gates[i].value += bonus;
                gates[i].growCap += bonus;
            }
        }
    }

    static RunLayout.GatePlace Gate(int x, int z, int value)
    {
        return Slider(x, z, value, Half, 0, 500);
    }

    static RunLayout.GatePlace Slider(int x, int z, int value, int halfWidth, int slide, int period)
    {
        return new RunLayout.GatePlace
        {
            x = x / 100f,
            z = z / 100f,
            value = value,
            halfWidth = halfWidth / 100f,
            slide = slide / 100f,
            slidePeriod = period / 100f
        };
    }

    static RunLayout.RingPlace Ring(int x, UnitColour colour)
    {
        return new RunLayout.RingPlace { x = x / 100f, z = RingZ / 100f, colour = colour };
    }
}
