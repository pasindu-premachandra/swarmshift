using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The Home scene: home, the level map and the upgrades, one page at a time.
public class HomeScreen : MonoBehaviour
{
    public enum Page
    {
        Home,
        Levels,
        Upgrades
    }

    const float SafeTop = -66f; // the middle of the top band, 44 dp clear of the edge

    static Page opening = Page.Home;

    [SerializeField] TMP_FontAsset font;
    [SerializeField] HomeShow show;

    RectTransform page;

    public static void Open(Page target)
    {
        opening = target;
        SceneManager.LoadScene(GameScenes.Home);
    }

    public static void StartEndless()
    {
        StartRun(false);
    }

    static void StartRun(bool daily)
    {
        Run.Start(daily);
        SceneManager.LoadScene(GameScenes.Run);
    }

    void Start()
    {
        Progress.Load(first =>
        {
            Show(opening);
            opening = Page.Home;
            PlatformServices.Instance.Lifecycle.GameReady();
        });
    }

    void Show(Page target)
    {
        if (page != null)
        {
            Destroy(page.gameObject);
        }
        page = Ui.Group(transform, target.ToString());
        show.gameObject.SetActive(target == Page.Home);
        switch (target)
        {
            case Page.Levels: BuildLevels(); break;
            case Page.Upgrades: BuildUpgrades(); break;
            default: BuildHome(); break;
        }
    }

    void BuildHome()
    {
        SaveData data = Progress.Data;
        RectTransform top = Band();
        Ui.CreditsChip(top, new Vector2(120f, 0f), font).SetText("{0}", data.credits);

        Ui.Text(page, "SWARM", 72f, new Vector2(-14f, 262f), 380f, font);
        Ui.Text(page, "SHIFT", 72f, new Vector2(14f, 200f), 380f, font).color = Palette.Cyan;

        int next = Progress.NextLevel;
        Button play = Ui.Primary(page, "PLAY", new Vector2(0f, -130f), new Vector2(320f, 80f), 32f, font, () => SceneManager.LoadScene(next - 1));
        Lower(play, $"LEVEL {next}", 12f, -20f, Palette.Ink);
        AddRunButton("ENDLESS RUN", data.endlessBest, -83f, false);
        AddRunButton("DAILY RUN", data.dailyBest, 83f, true);
        Ui.Secondary(page, "LEVELS", new Vector2(-83f, -288f), new Vector2(154f, 52f), 17f, font, () => Show(Page.Levels));
        Ui.Secondary(page, "UPGRADES", new Vector2(83f, -288f), new Vector2(154f, 52f), 17f, font, () => Show(Page.Upgrades));
    }

    void AddRunButton(string text, int best, float x, bool daily)
    {
        Button button = Ui.Secondary(page, text, new Vector2(x, -216f), new Vector2(154f, 68f), 17f, font, () => StartRun(daily));
        Lower(button, best > 0 ? $"BEST {best}" : daily ? "NEW EVERY DAY" : "PICK 1 OF 3", 11f, -13f, Palette.CyanLight);
    }

    // Lifts a button's label and puts a small second line under it.
    void Lower(Button button, string line, float lift, float y, Color colour)
    {
        button.GetComponentInChildren<TextMeshProUGUI>().rectTransform.anchoredPosition = new Vector2(0f, lift);
        Ui.Text(button.transform, line, 13f, new Vector2(0f, y), 150f, font).color = colour;
    }

    void BuildLevels()
    {
        SaveData data = Progress.Data;
        RectTransform top = Band();
        AddBack(top);
        int total = 0;
        for (int i = 0; i < GameScenes.LevelCount; i++)
        {
            total += data.stars[i];
            AddLevel(i + 1, data.stars[i], i <= data.highestLevelWon, new Vector2((i % 3 - 1) * 114f, 226f - i / 3 * 112f));
        }
        Ui.Text(top, "LEVELS", 24f, Vector2.zero, 180f, font);
        Ui.Icon(top, Icon.Star, new Vector2(104f, 0f), 22f, Palette.Yellow);
        Ui.Text(top, $"{total}/{GameScenes.LevelCount * StarRule.Most}", 17f, new Vector2(146f, 0f), 60f, font);
        Ui.Text(page, "WIN FASTER TO EARN MORE STARS", 15f, new Vector2(0f, -306f), 360f, font).color = Ui.Muted;
    }

    void AddLevel(int level, int stars, bool open, Vector2 position)
    {
        Button cell = Ui.Secondary(page, open ? level.ToString() : "", position, new Vector2(102f, 98f), 32f, font, () => SceneManager.LoadScene(level - 1));
        Ui.Enable(cell, open);
        if (!open)
        {
            Ui.Icon(cell.transform, Icon.Lock, new Vector2(0f, 12f), 28f, Palette.Rail);
            Ui.Text(cell.transform, level.ToString(), 17f, new Vector2(0f, -22f), 90f, font).color = Palette.Rail;
            return;
        }

        cell.GetComponentInChildren<TextMeshProUGUI>().rectTransform.anchoredPosition = new Vector2(0f, 14f);
        Ui.ShowStars(Ui.Stars(cell.transform, new Vector2(0f, -24f), 24f, 28f), stars);
    }

    void BuildUpgrades()
    {
        SaveData data = Progress.Data;
        RectTransform top = Band();
        AddBack(top);
        Ui.Text(top, "UPGRADES", 24f, new Vector2(-22f, 0f), 150f, font);
        Ui.CreditsChip(top, new Vector2(120f, 0f), font).SetText("{0}", data.credits);
        for (int i = 0; i < Upgrades.Count; i++)
        {
            AddUpgrade((Upgrade)i, new Vector2(0f, 204f - i * 164f));
        }
        Ui.Text(page, "CREDITS COME ONLY FROM CRACKED HIVES", 13f, new Vector2(0f, -240f), 360f, font).color = Ui.Muted;
        Ui.Text(page, "THE DAILY RUN LEAVES UPGRADES OUT", 13f, new Vector2(0f, -262f), 360f, font).color = Ui.Muted;
    }

    void AddUpgrade(Upgrade upgrade, Vector2 position)
    {
        SaveData data = Progress.Data;
        int level = data.upgrades[(int)upgrade];
        int price = Upgrades.Price(level);
        bool most = level == Upgrades.Levels;
        Transform card = Ui.Panel(page, position, new Vector2(346f, 144f)).transform;
        string icon = Icon.For(upgrade == Upgrade.FireRate ? Boost.RapidLaunch : upgrade == Upgrade.Champion ? Boost.HeavyChampion : Boost.FullBay);
        Ui.Icon(card, icon, new Vector2(-136f, 34f), 44f, Palette.Cyan);
        Ui.Text(card, Upgrades.Names[(int)upgrade], 20f, new Vector2(30f, 48f), 260f, font, TextAlignmentOptions.Left);
        string line = level == 0 ? $"NEXT: {Upgrades.Line(upgrade, 1)}" : Upgrades.Line(upgrade, level);
        Ui.Text(card, line, 15f, new Vector2(30f, 22f), 260f, font, TextAlignmentOptions.Left).color = Ui.Muted;
        Ui.Text(card, $"LV {level}", 15f, new Vector2(-134f, -36f), 60f, font);
        for (int i = 0; i < Upgrades.Levels; i++)
        {
            Ui.Icon(card, "2,1 8,23 22,23 16,1", new Vector2(-96f + i * 13f, -36f), 14f, i < level ? Palette.White : Palette.FieldHigh);
        }
        if (most)
        {
            Ui.Text(card, "MAX", 20f, new Vector2(104f, -36f), 100f, font).color = Palette.Yellow;
            return;
        }

        Button buy = Ui.Secondary(card, price.ToString(), new Vector2(104f, -36f), new Vector2(112f, 48f), 20f, font, () => Buy(upgrade, price));
        Ui.Enable(buy, data.credits >= price);
        buy.GetComponentInChildren<TextMeshProUGUI>().rectTransform.anchoredPosition = new Vector2(14f, 1f);
        Ui.Icon(buy.transform, Icon.Credit, new Vector2(-34f, 1f), 22f, Palette.Credit);
        if (data.credits < price)
        {
            Ui.Text(card, $"{price - data.credits} MORE NEEDED", 13f, new Vector2(94f, -4f), 140f, font).color = Palette.Credit;
        }
    }

    void Buy(Upgrade upgrade, int price)
    {
        SaveData data = Progress.Data;
        if (data.credits < price)
        {
            return;
        }

        data.credits -= price;
        data.upgrades[(int)upgrade]++;
        Sounds.Play(Sound.Gate);
        Progress.Save($"bought {upgrade} {data.upgrades[(int)upgrade]}");
        Show(Page.Upgrades);
    }

    RectTransform Band()
    {
        RectTransform band = Ui.Group(page, "Band");
        band.anchorMin = band.anchorMax = new Vector2(0.5f, 1f);
        band.anchoredPosition = new Vector2(0f, SafeTop);
        return band;
    }

    void AddBack(Transform top)
    {
        Button back = Ui.Secondary(top, "", new Vector2(-152f, 0f), new Vector2(46f, 44f), 17f, font, () => Show(Page.Home));
        Ui.Icon(back.transform, Icon.Back, new Vector2(0f, 1f), 24f, Color.white);
    }
}
