using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Gate : MonoBehaviour
{
    const float PopTime = 0.15f;
    const float PopScale = 0.12f;
    const float ClimbScale = 0.35f; // a growing gate pops harder when its number climbs
    const float FlashTime = 0.04f;
    const float RankTime = 0.25f; // the least time between two pops
    static readonly int ColorId = Shader.PropertyToID("_Color");

    public const float MinusWindow = 1f; // seconds; a -N gate absorbs at most N drones in any window this long

    [SerializeField] int value = 2; // xN when positive, -N when negative
    [SerializeField] float halfWidth = 2.5f;
    [SerializeField] float height = 2.4f;
    [SerializeField] MeshFilter frame;
    [SerializeField] MeshFilter field;
    [SerializeField] TextMeshPro label;
    [SerializeField] float slide; // how far it moves to each side of its place, 0 for a gate that stands still
    [SerializeField] float slidePeriod = 5f;
    [SerializeField] int growEvery; // an xN gate climbs one step each time this many drones have crossed, 0 for never
    [SerializeField] int growCap = 5;

    readonly int[] crossings = new int[4];
    float[] absorbTimes;
    int nextAbsorb;
    int crossed;
    float homeX;
    Transform plate;
    MeshRenderer fieldRenderer;
    MaterialPropertyBlock fieldTint;
    float popAge = 1f;
    float popScale;

    public int Value => value;
    public float Z => transform.position.z;
    public int Absorbed { get; private set; }
    public int Left { get; private set; }

    // Moves the gate before the drones do, so each drone is judged by where the gate is when it crosses.
    public void Tick(float time)
    {
        if (slide > 0f)
        {
            Vector3 position = transform.position;
            position.x = homeX + Mathf.Sin(time / slidePeriod * 2f * Mathf.PI) * slide;
            transform.position = position;
        }
    }

    public bool Contains(float x)
    {
        return Mathf.Abs(x - transform.position.x) <= halfWidth;
    }

    public int Crossings(UnitColour colour)
    {
        return crossings[(int)colour];
    }

    // How many drones leave the gate for one that crosses at this time: N for xN, 0 or 1 for -N.
    public int Cross(UnitColour colour, float time)
    {
        crossings[(int)colour]++;
        if (value > 0)
        {
            int copies = value;
            Left += copies;
            crossed++;
            if (popAge >= RankTime)
            {
                Pop(PopScale);
            }
            if (growEvery > 0 && value < growCap && crossed % growEvery == 0)
            {
                value++;
                ShowValue();
                Pop(ClimbScale);
            }
            return copies;
        }

        if (time - absorbTimes[nextAbsorb] < MinusWindow)
        {
            Left++;
            return 1; // the oldest of the last N absorptions is inside the window, so this one passes
        }

        absorbTimes[nextAbsorb] = time;
        nextAbsorb = (nextAbsorb + 1) % absorbTimes.Length;
        Absorbed++;
        return 0;
    }

    // Before Awake: a run places its own gates.
    public void SetUp(RunLayout.GatePlace place)
    {
        value = place.value;
        halfWidth = place.halfWidth;
        slide = place.slide;
        slidePeriod = place.slidePeriod;
        growEvery = place.growEvery;
        growCap = place.growCap;
    }

    void Awake()
    {
        homeX = transform.position.x;
        absorbTimes = new float[Mathf.Max(1, -value)];
        for (int i = 0; i < absorbTimes.Length; i++)
        {
            absorbTimes[i] = float.NegativeInfinity;
        }

        bool plus = value > 0;
        Color light = plus ? Palette.Plus : Palette.Minus;
        Color shade = plus ? Palette.PlusShade : Palette.MinusShade;

        var frameBuilder = new MeshBuilder();
        float pylonX = halfWidth - 0.15f;
        frameBuilder.Box(new Vector3(-pylonX, height * 0.5f, 0f), new Vector3(0.3f, height, 0.3f), light, shade);
        frameBuilder.Box(new Vector3(pylonX, height * 0.5f, 0f), new Vector3(0.3f, height, 0.3f), light, shade);
        frameBuilder.Box(new Vector3(0f, height - 0.1f, 0f), new Vector3(halfWidth * 2f, 0.2f, 0.25f), light, shade);

        frame.sharedMesh = frameBuilder.ToMesh(name + " Frame");

        var plateObject = new GameObject("Plate");
        plate = plateObject.transform;
        plate.SetParent(transform, false);
        plate.localPosition = new Vector3(0f, height + 0.6f, 0f);
        var plateBuilder = new MeshBuilder();
        plateBuilder.Box(new Vector3(0f, 0f, 0.05f), new Vector3(2.6f, 1.35f, 0.15f), Palette.Ink, Palette.Ink);
        plateBuilder.Box(Vector3.zero, new Vector3(2.4f, 1.15f, 0.2f), light, shade);
        plateObject.AddComponent<MeshFilter>().sharedMesh = plateBuilder.ToMesh(name + " Plate");
        var plateRenderer = plateObject.AddComponent<MeshRenderer>();
        plateRenderer.sharedMaterial = frame.GetComponent<MeshRenderer>().sharedMaterial;
        plateRenderer.shadowCastingMode = ShadowCastingMode.Off;
        plateRenderer.receiveShadows = false;

        var fieldBuilder = new MeshBuilder();
        float left = -pylonX;
        float right = pylonX;
        float top = height - 0.2f;
        fieldBuilder.Quad(new Vector3(left, 0f, 0f), new Vector3(right, 0f, 0f), new Vector3(right, top, 0f), new Vector3(left, top, 0f),
            new Color(light.r, light.g, light.b, 0.22f));
        for (float y = 0.2f; y < top; y += 0.3f)
        {
            fieldBuilder.Quad(new Vector3(left, y, -0.01f), new Vector3(right, y, -0.01f), new Vector3(right, y + 0.06f, -0.01f),
                new Vector3(left, y + 0.06f, -0.01f), new Color(light.r, light.g, light.b, 0.3f));
        }
        field.sharedMesh = fieldBuilder.ToMesh(name + " Field");
        fieldRenderer = field.GetComponent<MeshRenderer>();
        fieldTint = new MaterialPropertyBlock();

        ShowValue();
        label.transform.SetParent(plate, false);
        label.transform.localPosition = new Vector3(0f, 0f, -0.15f);
    }

    void Update()
    {
        if (popAge >= RankTime)
        {
            return;
        }

        popAge += Time.deltaTime;
        plate.localScale = Vector3.one * (1f + popScale * Mathf.Sin(Mathf.Clamp01(popAge / PopTime) * Mathf.PI));
        TintField(popAge < FlashTime ? 2.5f : 1f);
    }

    // DESIGN 17.3 multiply gate: field flash, then the plate pops.
    void Pop(float scale)
    {
        popAge = 0f;
        popScale = scale;
    }

    void TintField(float strength)
    {
        fieldTint.SetColor(ColorId, new Color(1f, 1f, 1f, strength));
        fieldRenderer.SetPropertyBlock(fieldTint);
    }

    void ShowValue()
    {
        label.text = value > 0 ? "×" + value : "-" + -value;
    }
}
