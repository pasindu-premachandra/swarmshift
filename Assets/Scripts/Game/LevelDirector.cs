using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)] // Awake fits the view before Field.Awake builds its card from the camera
public class LevelDirector : MonoBehaviour
{
    enum State
    {
        Playing,
        Won,
        Lost
    }

    [SerializeField] Mothership mothership;
    [SerializeField] Swarm swarm;
    [SerializeField] MiteWaves mites;
    [SerializeField] Hive hive;
    [SerializeField] Champion champion;
    [SerializeField] Gate[] gates;
    [SerializeField] WarpRing[] rings;
    [SerializeField] Autopilot autopilot;
    [SerializeField] Field field;
    [SerializeField] Material haloMaterial;
    [SerializeField] Material unitMaterial;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] GameObject failedButtons;
    [SerializeField] Button reviveButton;
    [SerializeField] Button retryButton;
    [SerializeField] float contactRadius = 0.52f;
    [SerializeField] float maxStep = 0.05f;

    static readonly Bounds WorldBounds = new Bounds(new Vector3(0f, 1f, 18f), new Vector3(14f, 8f, 50f));
    const float SparkHeight = 1.2f;
    const float HiveSparkGap = 0.06f; // seconds between sparks on the hive's face
    const string ReviveRewardId = "revive";
    const float DesignAspect = 390f / 844f;

    State state;
    Halos halos;
    Effects effects;
    float hiveSparkTime;
    Camera view;
    float designFieldOfView;
    float resultTime;
    float simTime;
    bool loaded;
    bool reviveUsed;
    bool reviveWaiting;

    public event System.Action<bool> Finished; // true for a win
    public float PlayTime => simTime;
    public bool ReviveUsed { get => reviveUsed; set => reviveUsed = value; }
    public int Plates { get; set; } // ship hits a run's hull plates still take

    // Before Awake: a run builds its own gates and rings.
    public void SetLayout(Gate[] runGates, WarpRing[] runRings)
    {
        gates = runGates;
        rings = runRings;
    }

    void Awake()
    {
        view = Camera.main;
        designFieldOfView = view.fieldOfView;
        FitView();
        halos = new Halos(haloMaterial, view.transform);
        effects = new Effects(unitMaterial, view.transform);
        reviveButton.onClick.AddListener(Revive);
        retryButton.onClick.AddListener(Retry);
    }

    void Start()
    {
        Progress.Load(OnProgressLoaded);
    }

    void OnProgressLoaded(bool sessionStart)
    {
        if (sessionStart && SceneManager.GetActiveScene().buildIndex == 0 && Progress.Data.highestLevelWon > 0)
        {
            SceneManager.LoadScene(GameScenes.Home); // a session starts in the first scene; a player with a win starts at home
            return;
        }

        loaded = true;
        PlatformServices.Instance.Lifecycle.GameReady();
    }

    // A frame narrower than the 390 x 844 design keeps the design's width of view, so the whole lane stays on screen.
    void FitView()
    {
        float aspect = view.aspect;
        if (!(aspect > 0f) || float.IsInfinity(aspect))
        {
            return; // a 0 height frame while YouTube loads the game
        }

        float fieldOfView = designFieldOfView;
        if (aspect < DesignAspect)
        {
            fieldOfView = 2f * Mathf.Atan(Mathf.Tan(designFieldOfView * 0.5f * Mathf.Deg2Rad) * DesignAspect / aspect) * Mathf.Rad2Deg;
        }
        view.fieldOfView = fieldOfView;
    }

    void Update()
    {
        FitView();
        if (!loaded)
        {
            return;
        }

        if (state == State.Playing)
        {
            Simulate(Mathf.Min(Time.deltaTime, maxStep)); // a long Editor frame must not let units pass through each other
        }
        else if (state == State.Won)
        {
            swarm.Coast(Time.deltaTime, hive.FrontZ);
            ShowWin();
        }
        effects.Tick(Time.deltaTime);

        swarm.Draw(WorldBounds);
        mites.Draw(WorldBounds);
        effects.Draw(WorldBounds);
        halos.Clear();
        field.AddHalos(halos);
        hive.AddHalos(halos);
        swarm.AddHalos(halos);
        halos.Draw(WorldBounds);
    }

    // The hive breaks apart first; then the text.
    void ShowWin()
    {
        float age = Time.time - resultTime;
        if (age >= Hive.CrackTime && !resultText.gameObject.activeSelf)
        {
            resultText.gameObject.SetActive(true);
            Sounds.Play(Sound.Win);
        }
    }

    void Simulate(float deltaTime)
    {
        simTime += deltaTime;
        int launches = mothership.Tick(deltaTime);
        if (mothership.ChampionReleased)
        {
            champion.Launch(mothership.X, mothership.NoseZ);
        }
        swarm.Launch(mothership.X, mothership.NoseZ, launches);
        if (launches > 0)
        {
            Sounds.Play(Sound.Launch);
        }
        foreach (Gate gate in gates)
        {
            gate.Tick(simTime);
        }
        int hitPoints = hive.HitPoints;
        swarm.Tick(deltaTime, simTime, gates, rings, hive, champion);
        if (hive.HitPoints < hitPoints)
        {
            SparkHive();
        }
        mites.Tick(deltaTime, hive.FrontZ - 0.5f, mothership.X);
        hive.ShowColours(mites.Colour, mites.NextColour, mites.ShowingNext, deltaTime);
        champion.Tick(deltaTime, mites, hive, effects);
        ResolveContacts();

        if (autopilot != null && autopilot.enabled)
        {
            autopilot.Record(simTime, swarm, mites.Count, gates);
        }

        if (hive.HitPoints <= 0)
        {
            Finish(State.Won, "HIVE CRACKED");
            return;
        }

        int hit = mites.FirstReached(mothership.NoseZ);
        if (hit >= 0)
        {
            mothership.PlayHit(mites.Mites[hit].x, mites.Mites[hit].colour);
            if (Plates > 0)
            {
                Plates--;
                ClearMites();
                Sounds.Play(Sound.ShipHit);
                return;
            }
            Finish(State.Lost, "MOTHERSHIP HIT");
        }
    }

    void ResolveContacts()
    {
        Drone[] drones = swarm.Drones;
        Mite[] enemies = mites.Mites;
        float reachSquared = contactRadius * contactRadius;

        for (int m = mites.Count - 1; m >= 0; m--)
        {
            for (int d = swarm.Count - 1; d >= 0; d--)
            {
                float dz = drones[d].z - enemies[m].z;
                float dx = drones[d].x - enemies[m].x;
                if (dz > contactRadius || dz < -contactRadius || dx * dx + dz * dz > reachSquared)
                {
                    continue;
                }

                UnitColour colour = drones[d].colour;
                var place = new Vector3(enemies[m].x, SparkHeight, enemies[m].z);
                if (colour != enemies[m].colour)
                {
                    swarm.RemoveAt(d);
                    if (!mites.Wear(m))
                    {
                        effects.Contact(place, enemies[m].colour, colour, 0.6f);
                        continue;
                    }
                }
                effects.Contact(place, enemies[m].colour, colour, 1f);
                Sounds.Play(Sound.Kill);
                mites.RemoveAt(m);
                break;
            }
        }
    }

    void SparkHive()
    {
        Sounds.Play(Sound.HiveHit);
        if (simTime - hiveSparkTime >= HiveSparkGap)
        {
            hiveSparkTime = simTime;
            effects.Contact(new Vector3(hive.LastHitX, SparkHeight, hive.FrontZ - 0.4f), UnitColour.White, UnitColour.White, 1f);
        }
    }

    void CrackHive()
    {
        ClearMites();
        hive.Crack(effects);
        Sounds.Play(Sound.HiveCrack);
    }

    void ClearMites()
    {
        for (int m = mites.Count - 1; m >= 0; m--)
        {
            Mite mite = mites.Mites[m];
            effects.Contact(new Vector3(mite.x, SparkHeight, mite.z), mite.colour, mite.colour, 1f);
        }
        mites.Clear();
    }

    void Finish(State result, string message)
    {
        state = result;
        resultTime = Time.time;
        resultText.text = message;

        if (result == State.Won)
        {
            CrackHive();
        }
        else
        {
            resultText.gameObject.SetActive(true);
            Sounds.Play(Sound.ShipHit);
            reviveButton.gameObject.SetActive(!reviveUsed && PlatformServices.Instance.Ads.RewardedAvailable);
            failedButtons.SetActive(true);
            Debug.Log($"[Level] Level failed: hive {hive.HitPoints}, drones {swarm.Count}, mites {mites.Count}, Revive offered {!reviveUsed}");
        }

        if (autopilot != null && autopilot.enabled)
        {
            autopilot.Report(message, gates, rings, champion.Launches);
        }
        Finished?.Invoke(result == State.Won);
    }

    void Revive()
    {
        if (state != State.Lost || reviveUsed || reviveWaiting)
        {
            return;
        }

        reviveWaiting = true;
        reviveButton.interactable = false;
        PlatformServices.Instance.Ads.ShowRewarded(ReviveRewardId, OnReviveResult);
    }

    void OnReviveResult(bool rewarded)
    {
        if (this == null)
        {
            return; // the level was left while the ad was showing
        }

        reviveWaiting = false;
        reviveButton.interactable = true;
        Debug.Log($"[Level] Revive reward {(rewarded ? "granted" : "not granted")}");
        if (!rewarded || state != State.Lost)
        {
            return;
        }

        reviveUsed = true;
        int cleared = mites.Count;
        mites.Clear();
        failedButtons.SetActive(false);
        resultText.gameObject.SetActive(false);
        state = State.Playing;
        Debug.Log($"[Level] Revived: cleared {cleared} mites, play resumes with hive {hive.HitPoints} and {swarm.Count} drones");
    }

    void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
