using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// A flat icon on the design's 24 grid, drawn from convex shapes, so no sprite is needed.
[RequireComponent(typeof(CanvasRenderer))]
public class Icon : MaskableGraphic
{
    // Points are "x,y" from the bottom left, shapes are split by ";", and a shape that starts with "!" is cut out in ink.
    public const string Star = "12,23 9,15 12,12 15,15;12,12 9,15 1,15 7.3,9.8;12,12 7.3,9.8 5,1.5 12,6.3;12,12 12,6.3 19,1.5 16.7,9.8;12,12 16.7,9.8 23,15 15,15";
    public const string Credit = "8,1 1,8 1,16 8,23 16,23 23,16 23,8 16,1;!12,19 10,14 12,12 14,14;!12,5 14,10 12,12 10,10;!5,12 10,10 12,12 10,14;!19,12 14,14 12,12 14,10";
    public const string Lock = "4,2 4,13 20,13 20,2;6,13 6,18 8.6,18 8.6,13;15.4,13 15.4,18 18,18 18,13;6,18 9,22 15,22 18,18 15.4,18 14,19.6 10,19.6 8.6,18;!10.8,5 10.8,10 13.2,10 13.2,5";
    public const string Back = "3,12 13,22 16.5,18.5 10,12;3,12 10,12 16.5,5.5 13,2;8,10 8,14 22,14 22,10";

    static readonly string[] BoostShapes =
    {
        "2,13 12,22 12,17 2,8;22,13 12,22 12,17 22,8;2,5 12,14 12,9 2,0;22,5 12,14 12,9 22,0",
        "12,23 8,12 12,14 16,12;5,13 1,2 5,4 9,2;19,13 15,2 19,4 23,2",
        "2,8 2,16 22,16 22,8;7,3 7,8 17,8 17,3;4,17 8,21 16,21 20,17;!11,5 11,14 13,14 13,5",
        "14,23 4,10 11,10 14,14;10,1 20,14 13,14 10,10",
        "1,12 7,18 7,6;23,12 17,6 17,18;7,10 7,14 17,14 17,10;10,3 10,21 14,21 14,3",
        "3,20 12,23 21,20 21,11 12,1 3,11;!12,19 7,12 12,6 17,12",
        "4,23 20,23 12,12;4,1 12,12 20,1;2,21 2,23 22,23 22,21;2,1 2,3 22,3 22,1",
        "1,1 1,22 4.5,22 4.5,1;19.5,1 19.5,22 23,22 23,1;4.5,19 4.5,22 19.5,22 19.5,19;10.5,3 10.5,16 13.5,16 13.5,3;5.8,8 5.8,11 18.2,11 18.2,8",
        "12,23 22,17.5 22,6.5 12,1 2,6.5 2,17.5;!10.5,6 10.5,18 13.5,18 13.5,6;!6,10.5 6,13.5 18,13.5 18,10.5",
        "11,23 3,16 3,7 9,1 12,8 9,13;14,22 21,16 21,7 12,1 15,8 12,13"
    };

    string shapes = "";

    public static string For(Boost boost)
    {
        return BoostShapes[(int)boost];
    }

    public void Show(string icon)
    {
        shapes = icon;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper helper)
    {
        helper.Clear();
        Rect box = GetPixelAdjustedRect();
        foreach (string shape in shapes.Split(';'))
        {
            if (shape.Length == 0)
            {
                continue;
            }

            bool cut = shape[0] == '!';
            string[] points = (cut ? shape.Substring(1) : shape).Split(' ');
            int start = helper.currentVertCount;
            foreach (string point in points)
            {
                string[] pair = point.Split(',');
                float x = float.Parse(pair[0], CultureInfo.InvariantCulture) / 24f;
                float y = float.Parse(pair[1], CultureInfo.InvariantCulture) / 24f;
                helper.AddVert(new Vector3(box.x + x * box.width, box.y + y * box.height), cut ? Palette.Ink : color, Vector4.zero);
            }
            for (int i = 1; i < points.Length - 1; i++)
            {
                helper.AddTriangle(start, start + i, start + i + 1);
            }
        }
    }
}
