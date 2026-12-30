using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WarpRing : MonoBehaviour
{
    const float FlashTime = 0.12f; // DESIGN 17.3
    const float RankTime = 0.2f;

    [SerializeField] UnitColour colour = UnitColour.Cyan;
    [SerializeField] float radius = 1.1f;
    [SerializeField] float bandWidth = 0.2f;

    MeshRenderer centreLine;
    float flashAge = 1f;

    public UnitColour Colour => colour;
    public float Z => transform.position.z;
    public int Charged { get; private set; }

    public bool Contains(float x)
    {
        return Mathf.Abs(x - transform.position.x) <= radius;
    }

    public UnitColour Charge()
    {
        Charged++;
        if (flashAge >= RankTime)
        {
            flashAge = 0f;
        }
        return colour;
    }

    // Before Awake: a run colours its own rings.
    public void SetUp(UnitColour ringColour)
    {
        colour = ringColour;
    }

    void Awake()
    {
        int sides = 32;
        float angle = 0f;
        float shapeRadius = radius;
        if (colour == UnitColour.Yellow)
        {
            sides = 3;
            angle = 90f;
            shapeRadius = radius * 1.4f; // a triangle needs a larger circumradius to be as wide at its centre
        }
        else if (colour == UnitColour.Magenta)
        {
            sides = 4;
            angle = 90f;
        }

        var builder = new MeshBuilder();
        builder.FlatOutline(new Vector3(0f, 0f, 0.03f), shapeRadius + 0.06f, bandWidth + 0.12f, sides, angle, Palette.Ink);
        builder.FlatOutline(Vector3.zero, shapeRadius, bandWidth, sides, angle, Palette.Unit(colour));
        GetComponent<MeshFilter>().sharedMesh = builder.ToMesh(name);

        var line = new MeshBuilder();
        line.FlatOutline(new Vector3(0f, 0f, -0.03f), shapeRadius - bandWidth * 0.2f, bandWidth * 0.6f, sides, angle, Palette.White);
        var lineObject = new GameObject("Centre Line");
        lineObject.transform.SetParent(transform, false);
        lineObject.AddComponent<MeshFilter>().sharedMesh = line.ToMesh(name + " Line");
        centreLine = lineObject.AddComponent<MeshRenderer>();
        centreLine.sharedMaterial = GetComponent<MeshRenderer>().sharedMaterial;
        centreLine.shadowCastingMode = ShadowCastingMode.Off;
        centreLine.receiveShadows = false;
        centreLine.enabled = false;
    }

    void Update()
    {
        flashAge += Time.deltaTime;
        centreLine.enabled = flashAge < FlashTime;
    }
}
