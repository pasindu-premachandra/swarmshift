using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Everything around the fight on Level01 to Level15: the upgrades it starts with, the star clock, and the result.
public class LevelFlow : MonoBehaviour
{
    [SerializeField] LevelDirector director;
    [SerializeField] Mothership mothership;
    [SerializeField] Champion champion;
    [SerializeField] Hive hive;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] GameObject failedButtons;
    [SerializeField] Button reviveButton;
    [SerializeField] Button retryButton;

    int level;
    int shownSecond = -1;
    bool over;
    TMP_FontAsset font;
    TextMeshProUGUI clock;
    TextMeshProUGUI hiveLeft;
    Icon[] clockStars;

    void Awake()
    {
        level = SceneManager.GetActiveScene().buildIndex + 1;
        font = resultText.font;
        if (Progress.Data != null)
        {
            Loadout.FromUpgrades(Progress.Data.upgrades).Fit(mothership, champion); // empty only on a new player's first level
        }
        director.Finished += OnFinished;

        RectTransform top = Ui.Group(resultText.transform.parent, "Clock");
        top.anchorMin = top.anchorMax = new Vector2(0.5f, 1f);
        top.anchoredPosition = new Vector2(0f, -108f);
        clock = Ui.Text(top, "0", 20f, new Vector2(-38f, 0f), 60f, font);
        clockStars = Ui.Stars(top, new Vector2(30f, 0f), 20f, 24f);
        BuildFailed();
    }

    void Update()
    {
        if (over)
        {
            return;
        }

        int second = (int)director.PlayTime;
        if (second != shownSecond)
        {
            shownSecond = second;
            clock.SetText("{0} s", second);
            Ui.ShowStars(clockStars, StarRule.For(level, director.PlayTime));
        }
    }

    // Lives under the failed buttons, so Revive hides it with them.
    void BuildFailed()
    {
        Transform card = failedButtons.transform;
        ChamferBox panel = Ui.Panel(card, new Vector2(0f, -92f), new Vector2(336f, 292f));
        panel.transform.SetAsFirstSibling();
        Ui.Restyle(reviveButton, true);
        Ui.Restyle(retryButton, false);
        hiveLeft = Ui.Text(card, "", 17f, new Vector2(0f, -34f), 300f, font);
        hiveLeft.color = Ui.Muted;
        Ui.Link(card, "UPGRADES", new Vector2(-70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Upgrades));
        Ui.Link(card, "HOME", new Vector2(70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Home));
    }

    void OnFinished(bool won)
    {
        resultText.transform.SetAsLastSibling();
        if (!won)
        {
            resultText.fontSize = 34f;
            hiveLeft.text = $"HIVE LEFT {hive.HitPoints}";
            return;
        }

        over = true;
        SaveData data = Progress.Data;
        int stars = StarRule.For(level, director.PlayTime);
        int pay = Credits.ForLevel(level, level > data.highestLevelWon);
        data.stars[level - 1] = Mathf.Max(data.stars[level - 1], stars);
        data.highestLevelWon = Mathf.Max(data.highestLevelWon, level);
        data.credits += pay;
        Progress.Save("win");
        StartCoroutine(ShowWon(stars, pay));
    }

    // The hive breaks apart first.
    IEnumerator ShowWon(int stars, int pay)
    {
        yield return new WaitForSeconds(Hive.CrackTime);

        RectTransform card = Ui.Group(resultText.transform.parent, "Won");
        Ui.Panel(card, new Vector2(0f, -54f), new Vector2(336f, 368f));
        Ui.ShowStars(Ui.Stars(card, new Vector2(0f, 74f), 60f, 76f), stars);
        string goal = stars == StarRule.Most ? "TOP TIME" : $"{stars + 1} STARS UNDER {StarRule.Limit(level, stars + 1)} s";
        Ui.Text(card, $"{director.PlayTime:F1} s   {goal}", 15f, new Vector2(0f, -36f), 320f, font).color = Ui.Muted;
        Ui.Icon(card, Icon.Credit, new Vector2(-44f, -76f), 28f, Palette.Credit);
        Ui.Text(card, $"+{pay}", 32f, new Vector2(18f, -76f), 120f, font);
        bool last = level == GameScenes.LevelCount;
        Ui.Primary(card, last ? "ENDLESS RUN" : "NEXT LEVEL", new Vector2(0f, -144f), new Vector2(280f, 56f), 24f, font, last ? HomeScreen.StartEndless : NextLevel);
        Ui.Link(card, "UPGRADES", new Vector2(-70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Upgrades));
        Ui.Link(card, "HOME", new Vector2(70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Home));
        if (last)
        {
            resultText.text = "ALL HIVES CRACKED";
            resultText.fontSize = 32f;
        }
        resultText.rectTransform.anchoredPosition = new Vector2(0f, 8f);
        resultText.transform.SetAsLastSibling();
    }

    void NextLevel()
    {
        SceneManager.LoadScene(level); // build index of the level after this one
    }
}
