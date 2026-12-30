using UnityEngine;

// Waves keep one colour for a run of waves. Their places and colours come from the level's seed, so a level plays the same each time.
public class MiteWaves : MonoBehaviour
{
    public const int Capacity = 240;
    const float MiteSpacing = 0.5f;
    const float HitFlash = 0.06f;
    const float ScalePerHit = 0.14f;

    static readonly UnitColour[] AllColours = { UnitColour.Cyan, UnitColour.Yellow, UnitColour.Magenta };

    [SerializeField] Material material;
    [SerializeField] Material rimMaterial;
    [SerializeField] float firstWaveDelay = 2f;
    [SerializeField] float waveInterval = 2f;
    [SerializeField] int mitesPerWave = 5;
    [SerializeField] float speed = 2.5f;
    [SerializeField] float homingSpeed = 1.2f;
    [SerializeField] float flightHeight = 0.1f; // the body base rides 0.1 above the lane on its legs
    [SerializeField] int seed = 1;
    [SerializeField] UnitColour[] colours = { UnitColour.Cyan, UnitColour.Yellow, UnitColour.Magenta };
    [SerializeField] float colourTime = 8f; // the least time between two colour changes
    [SerializeField] float previewTime = 5f; // how long before its first wave the hive shows the next colour
    [SerializeField] int offColourCost = 3; // drones of another colour spent to clear one mite
    [SerializeField] float rampStart = 60f; // from here the waves grow until the run ends
    [SerializeField] float rampSecondsPerMite = 3f;
    [SerializeField] float rampSpeedPerSecond = 0.02f;

    readonly Mite[] mites = new Mite[Capacity];
    readonly InstanceBatch[] batches = new InstanceBatch[4];
    float waveTimer;
    float age;
    int wavesPerColour;
    int wavesLeft;
    uint random;

    public int Count { get; private set; }
    public Mite[] Mites => mites;
    public UnitColour Colour { get; private set; }
    public UnitColour NextColour { get; private set; }
    public bool ShowingNext => NextColour != Colour && waveTimer + wavesLeft * waveInterval <= previewTime;
    float Overtime => Mathf.Max(0f, age - rampStart);

    // Before Awake: a run sets its own waves.
    public void SetUp(RunLayout layout)
    {
        firstWaveDelay = layout.firstWave;
        waveInterval = layout.waveInterval;
        mitesPerWave = layout.mitesPerWave;
        speed = layout.miteSpeed;
        seed = layout.waveSeed;
        colours = layout.colours;
        colourTime = layout.colourTime;
        previewTime = layout.previewTime;
        offColourCost = layout.offColourCost;
    }

    // One spec mesh per wave colour: submesh 0 (body, two-sided legs) uses material, submesh 1 (the ink rim, an inverted hull) uses rimMaterial
    void Awake()
    {
        foreach (UnitColour colour in AllColours)
        {
            batches[(int)colour] = new InstanceBatch(SpecMeshData.Mites[(int)colour].ToMesh(), new[] { material, rimMaterial }, Capacity);
        }
        waveTimer = firstWaveDelay;
        wavesPerColour = Mathf.Max(1, Mathf.CeilToInt(colourTime / waveInterval));
        wavesLeft = wavesPerColour;
        random = (uint)seed * 2654435761u + 1u;
        Colour = colours[(int)(Random01() * colours.Length)];
        NextColour = PickNext(Colour);
    }

    public void Tick(float deltaTime, float spawnZ, float targetX)
    {
        age += deltaTime;
        waveTimer -= deltaTime;
        if (waveTimer <= 0f)
        {
            SpawnWave(spawnZ);
            waveTimer += waveInterval;
        }

        float limit = Lane.HalfWidth - 0.35f;
        float step = speed * (1f + rampSpeedPerSecond * Overtime) * deltaTime;
        for (int i = 0; i < Count; i++)
        {
            mites[i].z -= step;
            mites[i].flash -= deltaTime;
            float goal = Mathf.Clamp(targetX + mites[i].offsetX, -limit, limit);
            mites[i].x = Mathf.MoveTowards(mites[i].x, goal, homingSpeed * deltaTime);
        }
    }

    // Index of the first mite at or past the line, or -1.
    public int FirstReached(float lineZ)
    {
        for (int i = 0; i < Count; i++)
        {
            if (mites[i].z <= lineZ)
            {
                return i;
            }
        }
        return -1;
    }

    // A drone of another colour was spent on this mite; true when that was the last one it takes.
    public bool Wear(int index)
    {
        mites[index].hits++;
        mites[index].flash = HitFlash;
        return mites[index].hits >= offColourCost;
    }

    public void RemoveAt(int index)
    {
        Count--;
        mites[index] = mites[Count];
    }

    public void Clear()
    {
        Count = 0;
    }

    // A worn mite is smaller and darker, and lights up for a moment on each hit.
    public void Draw(Bounds worldBounds)
    {
        foreach (UnitColour colour in AllColours)
        {
            batches[(int)colour].Clear();
        }
        for (int i = 0; i < Count; i++)
        {
            Mite mite = mites[i];
            float light = mite.flash > 0f ? 1.8f : 1f - 0.22f * mite.hits;
            var place = Matrix4x4.TRS(new Vector3(mite.x, flightHeight, mite.z), Quaternion.identity, Vector3.one * (1f - ScalePerHit * mite.hits));
            batches[(int)mite.colour].Add(place, new Vector4(light, light, light, 1f));
        }
        foreach (UnitColour colour in AllColours)
        {
            batches[(int)colour].Draw(worldBounds);
        }
    }

    void SpawnWave(float spawnZ)
    {
        if (wavesLeft == 0)
        {
            Colour = NextColour;
            NextColour = PickNext(Colour);
            wavesLeft = wavesPerColour;
        }
        wavesLeft--;

        float limit = Lane.HalfWidth - 0.35f;
        int size = mitesPerWave + (int)(Overtime / rampSecondsPerMite);
        float centreX = Mathf.Lerp(-3.5f, 3.5f, Random01());
        for (int i = 0; i < size && Count < Capacity; i++)
        {
            float offsetX = (i - (size - 1) * 0.5f) * MiteSpacing;
            mites[Count] = new Mite
            {
                x = Mathf.Clamp(centreX + offsetX, -limit, limit),
                z = spawnZ + (i % 2) * 0.6f,
                offsetX = offsetX,
                colour = Colour
            };
            Count++;
        }
    }

    UnitColour PickNext(UnitColour current)
    {
        if (colours.Length == 1)
        {
            return current;
        }

        int index = System.Array.IndexOf(colours, current);
        return colours[(index + 1 + (int)(Random01() * (colours.Length - 1))) % colours.Length];
    }

    // The same generator as Field's stars
    float Random01()
    {
        random = random * 1664525u + 1013904223u;
        return (random >> 8) / 16777216f;
    }
}
