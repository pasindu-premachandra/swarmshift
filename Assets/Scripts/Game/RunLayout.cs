// Everything one hive of a run is built from. Plain data, so the same seed can be compared across platforms.
public class RunLayout
{
    public struct GatePlace
    {
        public float x;
        public float z;
        public int value;
        public float halfWidth;
        public float slide;
        public float slidePeriod;
        public int growEvery;
        public int growCap;
    }

    public struct RingPlace
    {
        public float x;
        public float z;
        public UnitColour colour;
    }

    public int hive; // hit points
    public int championDamage;
    public float firstWave;
    public float waveInterval;
    public int mitesPerWave;
    public float miteSpeed;
    public int waveSeed;
    public UnitColour[] colours;
    public float colourTime;
    public float previewTime;
    public int offColourCost;
    public GatePlace[] gates;
    public RingPlace[] rings;

    public string Describe()
    {
        var text = new System.Text.StringBuilder();
        text.Append($"hive {hive} champion {championDamage} waves {mitesPerWave} every {Hundredths(waveInterval)} at {Hundredths(miteSpeed)} seed {waveSeed} {colours[0]}/{colours[1]} held {Hundredths(colourTime)} shown {Hundredths(previewTime)} cost {offColourCost} |");
        foreach (GatePlace gate in gates)
        {
            text.Append($" gate {gate.value} at {Hundredths(gate.x)},{Hundredths(gate.z)} half {Hundredths(gate.halfWidth)} slide {Hundredths(gate.slide)}/{Hundredths(gate.slidePeriod)} grow {gate.growEvery}/{gate.growCap};");
        }
        foreach (RingPlace ring in rings)
        {
            text.Append($" ring {ring.colour} at {Hundredths(ring.x)},{Hundredths(ring.z)};");
        }
        return text.ToString();
    }

    static int Hundredths(float value)
    {
        return UnityEngine.Mathf.RoundToInt(value * 100f);
    }
}
