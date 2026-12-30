using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The HUD look as parts: plates, texts, icons and buttons, placed in dp from the middle of their parent.
public static class Ui
{
    public static readonly Color Muted = new Color32(185, 197, 255, 255); // space-muted
    static readonly Color SecondaryBand = new Color32(51, 68, 159, 255);
    static readonly Color PrimaryBand = new Color32(157, 247, 189, 255);
    static readonly Color CreditBand = new Color32(255, 224, 163, 255);
    static readonly Color CreditLip = new Color32(196, 106, 0, 255);
    static readonly Color Disabled = new Color32(42, 53, 119, 255);

    public static RectTransform Group(Transform parent, string name)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static void Scrim(Transform parent, float alpha)
    {
        var image = Place<Image>(parent, "Scrim", Vector2.zero, Vector2.zero);
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.color = new Color(Palette.Ink.r, Palette.Ink.g, Palette.Ink.b, alpha);
    }

    public static ChamferBox Panel(Transform parent, Vector2 position, Vector2 size)
    {
        var box = Place<ChamferBox>(parent, "Panel", position, size);
        box.color = Palette.Panel;
        box.edgeColour = Palette.Border;
        box.chamfer = 16f;
        box.drop = 8f;
        return box;
    }

    public static TextMeshProUGUI Text(Transform parent, string text, float size, Vector2 position, float width, TMP_FontAsset font, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var label = Place<TextMeshProUGUI>(parent, "Text", position, new Vector2(width, size * 1.5f));
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = align;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    public static Icon Icon(Transform parent, string shapes, Vector2 position, float size, Color colour)
    {
        var icon = Place<Icon>(parent, "Icon", position, new Vector2(size, size));
        icon.color = colour;
        icon.raycastTarget = false;
        icon.Show(shapes);
        return icon;
    }

    public static Button Primary(Transform parent, string text, Vector2 position, Vector2 size, float textSize, TMP_FontAsset font, Action onClick)
    {
        Button button = MakeButton(parent, text, position, size, textSize, font, onClick);
        Paint(button, Palette.Plus, PrimaryBand, Palette.PlusShade, Palette.Ink);
        return button;
    }

    public static Button Secondary(Transform parent, string text, Vector2 position, Vector2 size, float textSize, TMP_FontAsset font, Action onClick)
    {
        Button button = MakeButton(parent, text, position, size, textSize, font, onClick);
        Paint(button, Palette.Raised, SecondaryBand, Palette.Ink, Color.white);
        return button;
    }

    // A text link with a 44 dp touch area.
    public static Button Link(Transform parent, string text, Vector2 position, float width, TMP_FontAsset font, Action onClick)
    {
        var area = Place<Image>(parent, text, position, new Vector2(width, 44f));
        area.color = Color.clear;
        Text(area.transform, text, 17f, Vector2.zero, width, font).color = Muted;
        return Listen(area.gameObject, area, onClick);
    }

    // The look of the two buttons BuildLevels puts in every scene.
    public static void Restyle(Button button, bool ad)
    {
        GameObject target = button.gameObject;
        Vector2 size = ((RectTransform)target.transform).sizeDelta;
        target.GetComponent<Image>().enabled = false;
        target.GetComponent<Outline>().enabled = false;
        ChamferBox box = Place<ChamferBox>(target.transform, "Face", Vector2.zero, size);
        box.transform.SetAsFirstSibling();
        button.targetGraphic = box;
        Paint(button, ad ? Palette.Credit : Palette.Plus, ad ? CreditBand : PrimaryBand, ad ? CreditLip : Palette.PlusShade, Palette.Ink);
    }

    public static void Enable(Button button, bool enabled)
    {
        button.interactable = enabled;
        Paint(button, enabled ? Palette.Raised : Disabled, enabled ? SecondaryBand : Disabled, Palette.Ink, enabled ? Color.white : Palette.Rail);
    }

    // The credits readout: icon and number, right aligned at this place.
    public static TextMeshProUGUI CreditsChip(Transform parent, Vector2 position, TMP_FontAsset font)
    {
        var chip = Place<ChamferBox>(parent, "Credits", position, new Vector2(116f, 40f));
        chip.color = Palette.Panel;
        chip.chamfer = 6f;
        Icon(chip.transform, global::Icon.Credit, new Vector2(-38f, 0f), 22f, Palette.Credit);
        return Text(chip.transform, "0", 20f, new Vector2(14f, 0f), 76f, font);
    }

    public static Icon[] Stars(Transform parent, Vector2 position, float size, float gap)
    {
        var stars = new Icon[StarRule.Most];
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i] = Icon(parent, global::Icon.Star, position + new Vector2((i - 1) * gap, 0f), size, Palette.Yellow);
        }
        return stars;
    }

    public static void ShowStars(Icon[] stars, int earned)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = i < earned ? Palette.Yellow : Palette.FieldHigh;
        }
    }

    static Button MakeButton(Transform parent, string text, Vector2 position, Vector2 size, float textSize, TMP_FontAsset font, Action onClick)
    {
        var box = Place<ChamferBox>(parent, text, position, size);
        Text(box.transform, text, textSize, new Vector2(0f, 1f), size.x - 8f, font);
        return Listen(box.gameObject, box, onClick);
    }

    static Button Listen(GameObject target, Graphic graphic, Action onClick)
    {
        var button = target.AddComponent<Button>();
        button.targetGraphic = graphic;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() =>
        {
            Sounds.Play(Sound.Ring);
            onClick();
        });
        return button;
    }

    static void Paint(Button button, Color fill, Color band, Color lip, Color text)
    {
        var box = (ChamferBox)button.targetGraphic;
        box.color = fill;
        box.bandColour = band;
        box.lipColour = lip;
        box.band = 3f;
        box.lip = 4f;
        box.SetVerticesDirty();
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
        {
            label.color = text;
        }
        ColorBlock colours = button.colors;
        colours.disabledColor = Color.white; // the plate's own colours show the state
        colours.fadeDuration = 0.05f;
        button.colors = colours;
    }

    static T Place<T>(Transform parent, string name, Vector2 position, Vector2 size) where T : Graphic
    {
        var target = new GameObject(name, typeof(RectTransform));
        target.transform.SetParent(parent, false);
        var graphic = target.AddComponent<T>();
        graphic.rectTransform.anchoredPosition = position;
        graphic.rectTransform.sizeDelta = size;
        return graphic;
    }
}
