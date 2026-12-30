// A small integer generator (xorshift32), so a seed gives the same run on every platform.
public class RunRandom
{
    uint state;

    // Each hive and each use of it gets its own stream, so one choice never shifts the next.
    public RunRandom(int seed, int hive, int stream)
    {
        uint mixed = Mix((uint)seed);
        mixed = Mix(mixed ^ (uint)hive * 2654435761u);
        state = Mix(mixed ^ (uint)stream * 3266489917u);
        if (state == 0u)
        {
            state = 1u; // xorshift never leaves 0
        }
    }

    // From min to max, both included.
    public int Range(int min, int max)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return min + (int)((state >> 8) % (uint)(max - min + 1));
    }

    public int[] Shuffled(int count)
    {
        var order = new int[count];
        for (int i = 0; i < count; i++)
        {
            order[i] = i;
        }
        for (int i = count - 1; i > 0; i--)
        {
            int j = Range(0, i);
            (order[i], order[j]) = (order[j], order[i]);
        }
        return order;
    }

    static uint Mix(uint value)
    {
        value ^= value >> 16;
        value *= 2246822507u;
        value ^= value >> 13;
        value *= 3266489909u;
        value ^= value >> 16;
        return value;
    }
}
