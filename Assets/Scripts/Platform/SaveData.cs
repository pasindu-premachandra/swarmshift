using System;

// The cloud save: the highest level won (1 = Level01). JsonUtility ignores fields it does not know, so older saves still load.
[Serializable]
public class SaveData
{
    public int highestLevelWon;
    public int credits;
    public int[] stars; // best stars per level, Level01 first
    public int[] upgrades; // levels bought, in the order of Upgrade
    public int endlessBest;
    public int dailyBest;
}
