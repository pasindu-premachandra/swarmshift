using UnityEngine;
using UnityEngine.UI;

// Level 1 only: a see-through finger that shows hold, then slide, until the player has done both. It takes no touches.
[RequireComponent(typeof(CanvasRenderer))]
public class GhostFinger : MaskableGraphic
{
    const float SlideDone = 0.8f; // lane units the ship must move
    const float Cycle = 1.6f;
    const float SlideWidth = 96f;
    const int Sides = 28;

    [SerializeField] Mothership mothership;

    Vector2 home;
    float startX;
    float age;
    float press;
    bool launched;

    protected override void Start()
    {
        base.Start();
        raycastTarget = false;
        home = rectTransform.anchoredPosition;
    }

    void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        age += Time.deltaTime;
        if (!launched && mothership.Firing)
        {
            launched = true;
            startX = mothership.X;
            age = 0f;
        }
        if (launched && Mathf.Abs(mothership.X - startX) > SlideDone)
        {
            gameObject.SetActive(false);
            return;
        }

        float t = age % Cycle / Cycle;
        press = launched ? 1f : Mathf.Clamp01(t * 5f) * Mathf.Clamp01((1f - t) * 8f);
        float slide = launched ? Mathf.Sin(age / Cycle * Mathf.PI) * SlideWidth : 0f;
        rectTransform.anchoredPosition = home + new Vector2(-slide, 0f);
        SetVerticesDirty();
    }

    // The tip is at the pivot; the finger leans down and to the right.
    protected override void OnPopulateMesh(VertexHelper helper)
    {
        helper.Clear();
        var fill = new Color(1f, 1f, 1f, 0.5f);
        var edge = new Color(Palette.Ink.r, Palette.Ink.g, Palette.Ink.b, 0.55f);
        float lift = (1f - press) * 12f;
        Vector2 tip = new Vector2(lift * 0.4f, lift);
        Vector2 along = new Vector2(0.35f, -0.94f);

        float ring = 26f + 10f * press;
        AddBand(helper, Vector2.zero, ring, 4f, new Color(1f, 1f, 1f, 0.75f * press));
        AddCapsule(helper, tip, tip + along * 78f, 21f, edge);
        AddCapsule(helper, tip, tip + along * 78f, 18f, fill);
    }

    static void AddCapsule(VertexHelper helper, Vector2 from, Vector2 to, float radius, Color colour)
    {
        Vector2 axis = (to - from).normalized;
        float turn = Mathf.Atan2(axis.y, axis.x) + Mathf.PI * 0.5f;
        int start = helper.currentVertCount;
        for (int i = 0; i < Sides; i++)
        {
            float angle = turn + i * Mathf.PI * 2f / (Sides - 2) - (i >= Sides / 2 ? Mathf.PI * 2f / (Sides - 2) : 0f);
            Vector2 centre = i < Sides / 2 ? from : to;
            helper.AddVert(centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, colour, Vector4.zero);
        }
        for (int i = 1; i < Sides - 1; i++)
        {
            helper.AddTriangle(start, start + i, start + i + 1);
        }
    }

    static void AddBand(VertexHelper helper, Vector2 centre, float radius, float width, Color colour)
    {
        int start = helper.currentVertCount;
        for (int i = 0; i <= Sides; i++)
        {
            float angle = i * Mathf.PI * 2f / Sides;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            helper.AddVert(centre + direction * radius, colour, Vector4.zero);
            helper.AddVert(centre + direction * (radius - width), colour, Vector4.zero);
        }
        for (int i = 0; i < Sides; i++)
        {
            int v = start + i * 2;
            helper.AddTriangle(v, v + 2, v + 1);
            helper.AddTriangle(v + 1, v + 2, v + 3);
        }
    }
}
