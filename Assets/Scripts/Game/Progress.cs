using System;
using UnityEngine;

// The player's save, read once a session and kept across scene loads.
public static class Progress
{
    static int scoreSent; // the best daily score YouTube already has

    public static SaveData Data { get; private set; }

    public static int NextLevel
    {
        get
        {
            if (Data.highestLevelWon < GameScenes.LevelCount)
            {
                return Data.highestLevelWon + 1;
            }
            int unfinished = Array.FindIndex(Data.stars, stars => stars < StarRule.Most);
            return unfinished < 0 ? 1 : unfinished + 1; // all won: the first level that still has a star to earn
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession()
    {
        Data = null; // the Editor keeps statics between Play sessions
    }

    // onLoaded gets true on the first load of the session.
    public static void Load(Action<bool> onLoaded)
    {
        PlatformServices.Instance.Save.Load(json =>
        {
            bool first = Data == null;
            if (first)
            {
                Data = Read(json);
                scoreSent = Data.dailyBest;
                PlatformServices.Instance.Lifecycle.Paused += () => Save("pause");
                Debug.Log($"[Level] Progress loaded: highest level won {Data.highestLevelWon}, next level {NextLevel}");
            }
            onLoaded(first);
        });
    }

    // The daily best goes to YouTube only once the save that holds it is stored, so the two always match.
    public static void Save(string reason)
    {
        int dailyBest = Data.dailyBest;
        PlatformServices.Instance.Save.Save(JsonUtility.ToJson(Data), saved =>
        {
            Debug.Log($"[Level] Progress {(saved ? "saved" : "not saved")} ({reason})");
            if (saved && dailyBest > scoreSent)
            {
                scoreSent = dailyBest;
                PlatformServices.Instance.Score.Send(dailyBest);
            }
        });
    }

    public static SaveData Read(string json)
    {
        SaveData data = null;
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                data = JsonUtility.FromJson<SaveData>(json);
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("[Level] Saved progress unreadable, starting with default progress");
            }
        }

        data ??= new SaveData();
        data.highestLevelWon = Mathf.Clamp(data.highestLevelWon, 0, GameScenes.LevelCount);
        data.stars = Fill(data.stars, GameScenes.LevelCount, StarRule.Most);
        data.upgrades = Fill(data.upgrades, Upgrades.Count, Upgrades.Levels);
        for (int i = 0; i < data.highestLevelWon; i++)
        {
            data.stars[i] = Mathf.Max(1, data.stars[i]); // won before stars existed
        }
        return data;
    }

    static int[] Fill(int[] saved, int length, int most)
    {
        var values = new int[length];
        for (int i = 0; saved != null && i < Mathf.Min(length, saved.Length); i++)
        {
            values[i] = Mathf.Clamp(saved[i], 0, most);
        }
        return values;
    }
}
