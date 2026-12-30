using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Hive : MonoBehaviour
{
    public const float CrackTime = 0.7f; // DESIGN 17.3

    const float GlowAlpha = 0.6f;
    const float PodHaloAlpha = 0.55f;
    const int PodQueue = 3001; // pods draw after the halos, so a pod covers its own halo
    const float HitTime = 0.12f;
    const float FlashGap = 0.4f; // a steady stream of hits must not make the whole hive flicker
    const float CapFlash = 0.06f;
    const float ShakeTime = 0.08f;
    const float ShakeDistance = 0.17f; // 2 dp on a 390 wide screen
    const float VeinFlash = 0.1f;
    const float PodPop = 0.15f;
    const float SideCrystal = 3f; // hits further out than this strike a side crystal
    const float QuietPod = 0.8f;
    const float NextBeat = 5f; // pulses in 2 s of the pod about to take over
    static readonly Color[] PodLights = { Palette.CyanLight, Palette.YellowLight, Palette.MagentaLight };
    static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] int startHitPoints = 120;
    [SerializeField] float radius = 2.4f;
    [SerializeField] TextMeshPro label;

    readonly Transform[] pods = new Transform[3];
    readonly GameObject[] badges = new GameObject[3];
    readonly float[] podScales = { 1f, 1f, 1f };
    readonly MeshRenderer[] crystals = new MeshRenderer[5];
    readonly Vector3[] crystalHomes = new Vector3[5];
    MaterialPropertyBlock tint;
    Transform plate;
    Vector3 plateHome;
    Bounds body;
    float hitAge = 1f;
    float flashAge = 1f;
    float crackAge = -1f;
    int struck;

    public int HitPoints { get; private set; }
    public int StartHitPoints => startHitPoints;
    public float X => transform.position.x;
    public float HalfWidth => radius;
    public float FrontZ => transform.position.z - radius * 0.866f;
    public float LastHitX { get; private set; }

    // Before Awake: a run sets each hive's number itself.
    public void SetStart(int hitPoints)
    {
        startHitPoints = hitPoints;
    }

    void Awake()
    {
        HitPoints = startHitPoints;
        label.SetText("{0}", HitPoints);
        tint = new MaterialPropertyBlock();

        // The spec hive: five crystal pieces and three pods, kept separate so they can be thrown apart; its front face stands at FrontZ
        Material world = GetComponent<MeshRenderer>().sharedMaterial;
        var podMaterial = new Material(world) { name = "Hive Pod", renderQueue = PodQueue };
        var spec = new GameObject("Spec").transform;
        spec.SetParent(transform, false);
        spec.localPosition = new Vector3(0f, 0f, -radius * 0.866f - SpecMeshData.HiveFrontZ);
        for (int i = 0; i < crystals.Length; i++)
        {
            crystals[i] = AddPiece(spec, SpecMeshData.HiveCrystals[i], world);
            crystalHomes[i] = crystals[i].transform.localPosition;
            if (i == 0)
            {
                body = crystals[i].bounds;
            }
            body.Encapsulate(crystals[i].bounds);
        }
        for (int i = 0; i < pods.Length; i++)
        {
            MeshRenderer pod = AddPiece(spec, SpecMeshData.HivePods[i], podMaterial);
            body.Encapsulate(pod.bounds);
            pods[i] = pod.transform;
            badges[i] = AddBadge(pod.transform, (UnitColour)(i + 1), podMaterial);
        }

        // Number plate, its bottom 0.5 above the spike tips
        float plateHeight = 2.25f;
        plateHome = new Vector3(0f, body.max.y - transform.position.y + 0.5f + plateHeight * 0.5f, -0.5f);
        var builder = new MeshBuilder();
        builder.Box(new Vector3(0f, 0f, 0.05f), new Vector3(4.85f, plateHeight, 0.15f), Palette.Hive300, Palette.Hive300);
        builder.Box(Vector3.zero, new Vector3(4.6f, 2f, 0.2f), Palette.Hive900, Palette.Hive900);
        plate = AddRenderer("Plate", transform, builder.ToMesh("Hive Plate"), world).transform;
        plate.localPosition = plateHome;
        label.transform.SetParent(plate, false);
        label.transform.localPosition = new Vector3(0f, 0f, -0.15f);
    }

    // The hive glow sits behind the whole hive; each pod's halo sits in front of the crystal face and under its pod
    public void AddHalos(Halos halos)
    {
        float left = crackAge < 0f ? 1f : Mathf.Clamp01(1f - crackAge / CrackTime);
        if (left <= 0f)
        {
            return;
        }

        halos.Add(body.center, new Vector2(body.size.x, body.size.y) * Halos.Scale, Palette.Hive500, GlowAlpha * left, -(body.extents.z + 1f));
        for (int i = 0; i < pods.Length; i++)
        {
            float size = 2f * SpecMeshData.HivePods[i].Radius * Halos.Scale * podScales[i];
            if (podScales[i] > QuietPod)
            {
                halos.Add(pods[i].position, new Vector2(size, size), PodLights[i], PodHaloAlpha * left, size * 0.5f);
            }
        }
    }

    // The pod of the wave's colour is large and carries its ring's shape; the next colour's pod beats before it takes over.
    public void ShowColours(UnitColour current, UnitColour next, bool showNext, float deltaTime)
    {
        for (int i = 0; i < pods.Length; i++)
        {
            var colour = (UnitColour)(i + 1);
            bool coming = showNext && colour == next;
            float goal = colour == current ? 1.15f : QuietPod;
            if (coming)
            {
                goal = 1.15f + 0.3f * Mathf.Sin(Time.time * NextBeat * Mathf.PI);
            }
            podScales[i] = Mathf.MoveTowards(podScales[i], goal, 5f * deltaTime);
            pods[i].localScale = Vector3.one * podScales[i];
            badges[i].SetActive(coming || colour == current);
        }
    }

    public void Hit(float x)
    {
        LastHitX = x;
        Damage(1);
    }

    public void Damage(int amount)
    {
        if (HitPoints <= 0)
        {
            return;
        }

        HitPoints = Mathf.Max(0, HitPoints - amount);
        label.SetText("{0}", HitPoints);
        if (hitAge >= HitTime)
        {
            hitAge = 0f;
        }
        if (flashAge >= FlashGap)
        {
            flashAge = 0f;
            struck = LastHitX < X - SideCrystal ? 3 : LastHitX > X + SideCrystal ? 4 : 0;
        }
    }

    // DESIGN 17.3: veins flash white, the plate drops, the pods pop, the five crystals fly apart and shrink.
    public void Crack(Effects effects)
    {
        crackAge = 0f;
        plate.localPosition = plateHome;
        for (int i = 0; i < pods.Length; i++)
        {
            badges[i].SetActive(false);
            effects.Burst(pods[i].position + new Vector3(0f, 0f, -1.2f), Palette.Unit((UnitColour)(i + 1)), Palette.White, 4f);
        }
        effects.Burst(body.center + new Vector3(0f, 0f, -body.extents.z), Palette.Hive300, Palette.White, 9f);
    }

    void Update()
    {
        if (crackAge >= 0f)
        {
            crackAge += Time.deltaTime;
            BreakApart(Mathf.Clamp01(crackAge / CrackTime));
            return;
        }

        hitAge += Time.deltaTime;
        flashAge += Time.deltaTime;
        Tint(crystals[struck], flashAge < CapFlash ? 1.4f : 1f);
        float shake = Mathf.Max(0f, 1f - hitAge / ShakeTime) * ShakeDistance;
        plate.localPosition = plateHome + new Vector3(Mathf.Sin(hitAge * 160f) * shake, 0f, 0f);
    }

    void BreakApart(float t)
    {
        float reach = 1f - (1f - t) * (1f - t);
        for (int i = 0; i < crystals.Length; i++)
        {
            Transform piece = crystals[i].transform;
            Vector3 home = crystalHomes[i];
            var away = new Vector3(home.x * 1.1f, 4f + home.y * 0.5f, i == 0 ? -5f : 2f);
            piece.localPosition = home + away * reach + Vector3.down * (6f * t * t);
            piece.localRotation = Quaternion.Euler(t * (i == 0 ? -70f : 40f), 0f, t * (home.x < 0f ? 120f : -120f));
            piece.localScale = Vector3.one * (1f - t * t);
            Tint(crystals[i], crackAge < VeinFlash ? 6f : 1f);
        }

        float pod = crackAge < PodPop ? 1f + 0.6f * crackAge / PodPop : 0f;
        for (int i = 0; i < pods.Length; i++)
        {
            pods[i].localScale = Vector3.one * (podScales[i] * pod);
        }

        plate.localPosition = plateHome + Vector3.down * (18f * t * t);
        plate.localRotation = Quaternion.Euler(0f, 0f, -25f * t);
        plate.localScale = Vector3.one * (1f - t * t);
    }

    void Tint(MeshRenderer piece, float light)
    {
        tint.SetColor(ColorId, new Color(light, light, light, 1f));
        piece.SetPropertyBlock(tint);
    }

    // The ring's own shape in front of its pod: circle, triangle or diamond.
    static GameObject AddBadge(Transform pod, UnitColour colour, Material material)
    {
        int sides = colour == UnitColour.Cyan ? 32 : colour == UnitColour.Yellow ? 3 : 4;
        float size = colour == UnitColour.Yellow ? 1f : 0.78f;
        float angle = colour == UnitColour.Cyan ? 0f : 90f;
        var builder = new MeshBuilder();
        builder.FlatPolygon(new Vector3(0f, 0f, 0.02f), size + 0.14f, sides, angle, Palette.Ink);
        builder.FlatPolygon(Vector3.zero, size, sides, angle, Palette.Unit(colour));
        builder.FlatPolygon(new Vector3(0f, 0f, -0.02f), size * 0.55f, sides, angle, Palette.Ink);
        GameObject badge = AddRenderer("Badge", pod, builder.ToMesh("Hive Badge " + colour), material).gameObject;
        badge.transform.localPosition = new Vector3(0f, 0.4f, -1.3f);
        return badge;
    }

    static MeshRenderer AddPiece(Transform parent, SpecMesh spec, Material material)
    {
        MeshRenderer renderer = AddRenderer(spec.Name, parent, spec.ToMesh(), material);
        renderer.transform.localPosition = spec.Origin;
        return renderer;
    }

    static MeshRenderer AddRenderer(string name, Transform parent, Mesh mesh, Material material)
    {
        var piece = new GameObject(name);
        piece.transform.SetParent(parent, false);
        piece.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = piece.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return renderer;
    }
}
