using UnityEngine;
using UnityEngine.UI;

// The HUD's cut-corner plate (DESIGN 7): ink shadow, edge, then a face with a light top band and a dark lip.
[RequireComponent(typeof(CanvasRenderer))]
public class ChamferBox : MaskableGraphic
{
    public float chamfer = 10f;
    public float edge = 2f;
    public float drop;
    public float band;
    public float lip;
    public Color edgeColour = Palette.Ink;
    public Color bandColour;
    public Color lipColour;

    protected override void OnPopulateMesh(VertexHelper helper)
    {
        helper.Clear();
        Rect box = GetPixelAdjustedRect();
        var outer = new Rect(box.x - edge, box.y - edge, box.width + edge * 2f, box.height + edge * 2f);
        if (drop > 0f)
        {
            Add(helper, new Rect(outer.x, outer.y - drop, outer.width, outer.height), chamfer + edge, Palette.Ink);
        }
        Add(helper, outer, chamfer + edge * 0.6f, edgeColour);
        if (lip > 0f)
        {
            Add(helper, box, chamfer, lipColour);
            box.yMin += lip;
        }
        if (band > 0f)
        {
            Add(helper, box, chamfer, bandColour);
            box.yMax -= band;
        }
        Add(helper, box, chamfer, color);
    }

    void Add(VertexHelper helper, Rect box, float cut, Color colour)
    {
        int start = helper.currentVertCount;
        helper.AddVert(new Vector3(box.xMin + cut, box.yMin), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMin, box.yMin + cut), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMin, box.yMax - cut), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMin + cut, box.yMax), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMax - cut, box.yMax), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMax, box.yMax - cut), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMax, box.yMin + cut), colour, Vector4.zero);
        helper.AddVert(new Vector3(box.xMax - cut, box.yMin), colour, Vector4.zero);
        for (int i = 1; i < 7; i++)
        {
            helper.AddTriangle(start, start + i, start + i + 1);
        }
    }
}
