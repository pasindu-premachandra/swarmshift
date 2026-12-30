using System.Collections.Generic;

// The ten boosts of a run: what the card says and how often each can be taken.
public static class Boosts
{
    public struct Card
    {
        public string name;
        public string line;
        public int cap;
    }

    public const int Offered = 3;

    public static readonly Card[] All =
    {
        new Card { name = "RAPID LAUNCH", line = "+15% drones each second", cap = 5 },
        new Card { name = "FULL BAY", line = "+60 drones burst out first", cap = 4 },
        new Card { name = "HEAVY CHAMPION", line = "Champion hits +60% harder", cap = 4 },
        new Card { name = "QUICK CHARGE", line = "Champion ready 15% sooner", cap = 3 },
        new Card { name = "WIDE CHAMPION", line = "Champion clears a wider path", cap = 2 },
        new Card { name = "TOUGH DRONES", line = "Wrong colour costs 1 drone less", cap = 2 },
        new Card { name = "SLOW WAVES", line = "Mites fly 8% slower", cap = 4 },
        new Card { name = "BIGGER GATE", line = "First good gate gives +1", cap = 2 },
        new Card { name = "HULL PLATE", line = "Survive one ship hit", cap = 2 },
        new Card { name = "THIN SHELL", line = "Hives start 12% smaller", cap = 4 }
    };

    // The seed fixes the order for each hive; a boost already at its cap is passed over.
    public static List<Boost> Offer(int seed, int hive, int[] taken)
    {
        var cards = new List<Boost>();
        foreach (int index in new RunRandom(seed, hive, 1).Shuffled(All.Length))
        {
            if (taken[index] < All[index].cap && cards.Count < Offered)
            {
                cards.Add((Boost)index);
            }
        }
        return cards;
    }
}
