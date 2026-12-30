using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The Run scene: lays out this hive before anything else wakes, then offers boosts after a win and ends the run on a hit.
[DefaultExecutionOrder(-10)]
public class RunDirector : MonoBehaviour
{
    [SerializeField] LevelDirector director;
    [SerializeField] Mothership mothership;
    [SerializeField] Champion champion;
    [SerializeField] MiteWaves mites;
    [SerializeField] Hive hive;
    [SerializeField] Gate goodGate; // one inactive gate and ring that the run copies
    [SerializeField] Gate cutGate;
    [SerializeField] WarpRing ring;
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] GameObject failedButtons;
    [SerializeField] Button reviveButton;
    [SerializeField] Button retryButton;

    Run run;
    Loadout gear;
    TMP_FontAsset font;
    TextMeshProUGUI status;
    TextMeshProUGUI scoreText;
    TextMeshProUGUI bestText;
    TextMeshProUGUI paidText;
    Icon[] plates;
    int shownScore = -1;
    int best; // before this run touched it

    void Awake()
    {
        if (Run.Current == null || Run.Current.over)
        {
            Run.Start(Run.Current != null && Run.Current.daily);
        }
        run = Run.Current;
        font = resultText.font;

        gear = run.Gear(Progress.Data != null ? Progress.Data.upgrades : new int[Upgrades.Count]);
        RunLayout layout = RunGenerator.Make(run.seed, run.hive, gear);
        mites.SetUp(layout);
        hive.SetStart(layout.hive);
        champion.SetDamage(layout.championDamage);
        director.SetLayout(MakeGates(layout), MakeRings(layout));
        director.Plates = run.plates;
        director.ReviveUsed = run.reviveUsed;
        director.Finished += OnFinished;
        title.text = $"HIVE {run.hive}";
        BuildHud();
        BuildFailed();
        Debug.Log($"[Run] {(run.daily ? "daily" : "endless")} {run.seed} hive {run.hive}: {layout.Describe()}");
    }

    void Start()
    {
        gear.Fit(mothership, champion);
        best = Best;
    }

    int Best
    {
        get => run.daily ? Progress.Data.dailyBest : Progress.Data.endlessBest;
        set
        {
            if (run.daily)
            {
                Progress.Data.dailyBest = value;
            }
            else
            {
                Progress.Data.endlessBest = value;
            }
        }
    }

    void Update()
    {
        int score = run.Score(hive.HitPoints, hive.StartHitPoints);
        if (score != shownScore)
        {
            shownScore = score;
            status.SetText(run.daily ? "DAILY {0}" : "SCORE {0}", score);
        }
        for (int i = 0; i < plates.Length; i++)
        {
            plates[i].enabled = i < director.Plates;
        }
    }

    Gate[] MakeGates(RunLayout layout)
    {
        var gates = new Gate[layout.gates.Length];
        for (int i = 0; i < gates.Length; i++)
        {
            RunLayout.GatePlace place = layout.gates[i];
            gates[i] = Instantiate(place.value > 0 ? goodGate : cutGate, new Vector3(place.x, 0f, place.z), Quaternion.identity);
            gates[i].SetUp(place);
            gates[i].gameObject.SetActive(true);
        }
        return gates;
    }

    WarpRing[] MakeRings(RunLayout layout)
    {
        var rings = new WarpRing[layout.rings.Length];
        for (int i = 0; i < rings.Length; i++)
        {
            RunLayout.RingPlace place = layout.rings[i];
            rings[i] = Instantiate(ring, new Vector3(place.x, ring.transform.position.y, place.z), Quaternion.identity);
            rings[i].SetUp(place.colour);
            rings[i].gameObject.SetActive(true);
        }
        return rings;
    }

    void BuildHud()
    {
        RectTransform top = Ui.Group(title.transform.parent, "Run Status");
        top.anchorMin = top.anchorMax = new Vector2(0.5f, 1f);
        top.anchoredPosition = new Vector2(0f, -108f);
        status = Ui.Text(top, "", 20f, Vector2.zero, 200f, font);
        plates = new Icon[Boosts.All[(int)Boost.HullPlate].cap];
        for (int i = 0; i < plates.Length; i++)
        {
            plates[i] = Ui.Icon(top, Icon.For(Boost.HullPlate), new Vector2(110f + i * 28f, 0f), 24f, Palette.Hull);
        }
    }

    // Lives under the failed buttons, so Revive hides it with them.
    void BuildFailed()
    {
        Transform card = failedButtons.transform;
        Ui.Panel(card, new Vector2(0f, -42f), new Vector2(336f, 392f)).transform.SetAsFirstSibling();
        Ui.Restyle(reviveButton, true);
        Ui.Restyle(retryButton, false);
        retryButton.GetComponentInChildren<TextMeshProUGUI>().text = run.daily ? "PLAY AGAIN" : "NEW RUN";
        scoreText = Ui.Text(card, "", 52f, new Vector2(0f, 68f), 320f, font);
        bestText = Ui.Text(card, "", 17f, new Vector2(0f, 24f), 320f, font);
        paidText = Ui.Text(card, "", 17f, new Vector2(0f, -10f), 320f, font);
        paidText.color = Ui.Muted;
        Ui.Link(card, "UPGRADES", new Vector2(-70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Upgrades));
        Ui.Link(card, "HOME", new Vector2(70f, -204f), 130f, font, () => HomeScreen.Open(HomeScreen.Page.Home));
    }

    void OnFinished(bool won)
    {
        run.plates = director.Plates;
        run.reviveUsed = director.ReviveUsed;
        run.over = !won;
        int score = run.Score(hive.HitPoints, hive.StartHitPoints);
        bool beaten = score > Best;
        if (beaten)
        {
            Best = score;
        }
        if (won)
        {
            int pay = Credits.ForHive(run.hive);
            run.credits += pay;
            Progress.Data.credits += pay;
        }
        if (won || beaten)
        {
            Progress.Save(won ? $"hive {run.hive}" : "run over");
        }
        Debug.Log($"[Run] hive {run.hive} {(won ? "cracked" : "stands")} at {director.PlayTime:F1} s, score {score}, best {Best}");

        if (won)
        {
            StartCoroutine(OfferBoosts());
            return;
        }

        resultText.rectTransform.anchoredPosition = new Vector2(0f, 122f);
        resultText.fontSize = 32f;
        resultText.transform.SetAsLastSibling();
        scoreText.SetText("{0}", score);
        bestText.text = score > best ? "NEW BEST" : $"BEST {best}";
        bestText.color = score > best ? Palette.Yellow : Color.white;
        paidText.text = $"{run.Cracked} CRACKED   +{run.credits} CREDITS";
    }

    // The hive breaks apart first.
    IEnumerator OfferBoosts()
    {
        yield return new WaitForSeconds(Hive.CrackTime);

        List<Boost> cards = Boosts.Offer(run.seed, run.hive, run.boosts);
        Debug.Log($"[Run] cards after hive {run.hive}: {string.Join(", ", cards)}");
        RectTransform page = Ui.Group(resultText.transform.parent, "Boosts");
        Ui.Scrim(page, 0.72f);
        resultText.rectTransform.anchoredPosition = new Vector2(0f, 196f);
        resultText.transform.SetAsLastSibling();
        if (cards.Count == 0)
        {
            Ui.Primary(page, "NEXT HIVE", Vector2.zero, new Vector2(280f, 56f), 24f, font, NextHive);
            yield break;
        }

        Ui.Text(page, $"PICK 1 OF {cards.Count}", 20f, new Vector2(0f, 152f), 320f, font).color = Ui.Muted;
        for (int i = 0; i < cards.Count; i++)
        {
            AddCard(page, cards[i], new Vector2(0f, 82f - i * 112f));
        }
    }

    void AddCard(Transform page, Boost boost, Vector2 position)
    {
        Boosts.Card card = Boosts.All[(int)boost];
        Transform face = Ui.Secondary(page, "", position, new Vector2(336f, 98f), 20f, font, () => Pick(boost)).transform;
        Ui.Icon(face, Icon.For(boost), new Vector2(-128f, 2f), 48f, Palette.Cyan);
        Ui.Text(face, card.name, 20f, new Vector2(34f, 26f), 250f, font, TextAlignmentOptions.Left);
        Ui.Text(face, card.line, 15f, new Vector2(34f, 0f), 250f, font, TextAlignmentOptions.Left).color = Ui.Muted;
        Ui.Text(face, $"{run.boosts[(int)boost]} OF {card.cap} TAKEN", 13f, new Vector2(34f, -24f), 250f, font, TextAlignmentOptions.Left).color = Palette.CyanLight;
    }

    void Pick(Boost boost)
    {
        run.Take(boost);
        Debug.Log($"[Run] took {boost}");
        SceneManager.LoadScene(GameScenes.Run);
    }

    void NextHive()
    {
        run.hive++;
        SceneManager.LoadScene(GameScenes.Run);
    }
}
