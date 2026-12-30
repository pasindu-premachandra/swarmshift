// Builds every level scene from one layout per level; the single source for the scenes.
// unity command eval 'return BuildLevels.Materials();' (once), then BuildLevels.Level01() to BuildLevels.Level15(), BuildLevels.RunScene(), BuildLevels.HomeScene(), BuildLevels.BuildList()
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static partial class BuildLevels
{
    const string FontAssetPath = "Assets/Fonts/Exo2-BlackItalic SDF.asset";
    static readonly string[] ScenePaths =
    {
        "Assets/Scenes/Level01.unity", "Assets/Scenes/Level02.unity", "Assets/Scenes/Level03.unity", "Assets/Scenes/Level04.unity",
        "Assets/Scenes/Level05.unity", "Assets/Scenes/Level06.unity", "Assets/Scenes/Level07.unity", "Assets/Scenes/Level08.unity",
        "Assets/Scenes/Level09.unity", "Assets/Scenes/Level10.unity", "Assets/Scenes/Level11.unity", "Assets/Scenes/Level12.unity",
        "Assets/Scenes/Level13.unity", "Assets/Scenes/Level14.unity", "Assets/Scenes/Level15.unity",
        "Assets/Scenes/Run.unity", "Assets/Scenes/Home.unity" // in the order of GameScenes
    };

    struct GateSpec
    {
        public float x;
        public float z;
        public int value; // xN when positive, -N when negative
        public float halfWidth;
        public float slide; // moves this far to each side of x, once every slidePeriod seconds
        public float slidePeriod;
        public int growEvery; // climbs one step each time this many drones have crossed, up to xgrowCap
        public int growCap;
    }

    struct RingSpec
    {
        public float x;
        public float z;
        public UnitColour colour;
    }

    struct Layout
    {
        public int number;
        public int hive;
        public float firstWave;
        public float waveInterval;
        public int mitesPerWave;
        public float miteSpeed;
        public int seed;
        public UnitColour[] colours;
        public float colourTime; // the least time between two colour changes
        public float previewTime; // how long before its first wave the hive shows the next colour
        public int offColourCost; // drones of another colour spent to clear one mite
        public int championDamage;
        public GateSpec[] gates;
        public RingSpec[] rings;
    }

    // Tutorial: hold to launch, slide to the x2; one colour of mite.
    public static string Level01()
    {
        return Build(new Layout
        {
            number = 1,
            hive = 120,
            firstWave = 2f,
            waveInterval = 2f,
            mitesPerWave = 5,
            miteSpeed = 2.5f,
            seed = 1,
            colours = new[] { UnitColour.Cyan },
            colourTime = 12f,
            previewTime = 6f,
            offColourCost = 4,
            championDamage = 6,
            gates = new[] { Gate(-2.5f, 10f, 2), Gate(2.5f, 10f, -5) },
            rings = new[] { Ring(-3.33f, 19f, UnitColour.Cyan), Ring(0f, 19f, UnitColour.Yellow), Ring(3.33f, 19f, UnitColour.Magenta) }
        });
    }

    // New: the hive changes colour. Two rings share the good gate.
    public static string Level02()
    {
        return Build(new Layout
        {
            number = 2,
            hive = 1100,
            firstWave = 2f,
            waveInterval = 1.27f,
            mitesPerWave = 6,
            miteSpeed = 2.6f,
            seed = 2,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 12.1f,
            previewTime = 5.1f,
            offColourCost = 4,
            championDamage = 54,
            gates = new[] { Gate(-2.5f, 12f, 3), Gate(2.5f, 12f, -10) },
            rings = new[] { Ring(-3.6f, 6f, UnitColour.Cyan), Ring(-1.2f, 6f, UnitColour.Yellow), Ring(2.5f, 6f, UnitColour.Magenta) }
        });
    }

    // New: the -N gate on the left, where the first two levels put the good gate.
    public static string Level03()
    {
        return Build(new Layout
        {
            number = 3,
            hive = 700,
            firstWave = 2f,
            waveInterval = 1.2f,
            mitesPerWave = 5,
            miteSpeed = 2.6f,
            seed = 3,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 12f,
            previewTime = 6f,
            offColourCost = 4,
            championDamage = 35,
            gates = new[] { Gate(-2.5f, 12f, -5), Gate(2.5f, 12f, 2) },
            rings = new[] { Ring(-2.5f, 6f, UnitColour.Cyan), Ring(1.2f, 6f, UnitColour.Yellow), Ring(3.6f, 6f, UnitColour.Magenta) }
        });
    }

    // New: no rings. White drones trade one for one with every mite here.
    public static string Level04()
    {
        return Build(new Layout
        {
            number = 4,
            hive = 1000,
            firstWave = 2f,
            waveInterval = 0.84f,
            mitesPerWave = 9,
            miteSpeed = 2.9f,
            seed = 4,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 14.9f,
            previewTime = 4.6f,
            offColourCost = 1,
            championDamage = 80,
            gates = new[] { Gate(-2.5f, 12f, 3), Gate(2.5f, 12f, -8) },
            rings = new RingSpec[0]
        });
    }

    // New: two gate rows.
    public static string Level05()
    {
        return Build(new Layout
        {
            number = 5,
            hive = 1850,
            firstWave = 1.9f,
            waveInterval = 0.57f,
            mitesPerWave = 8,
            miteSpeed = 3.1f,
            seed = 15,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 12.4f,
            previewTime = 5.9f,
            offColourCost = 4,
            championDamage = 110,
            gates = new[] { Gate(-2.5f, 11f, 2), Gate(2.5f, 11f, -6), Gate(-2.5f, 18f, 2), Gate(2.5f, 18f, -8) },
            rings = new[] { Ring(-3.6f, 6f, UnitColour.Cyan), Ring(-1.2f, 6f, UnitColour.Yellow), Ring(2.5f, 6f, UnitColour.Magenta) }
        });
    }

    // New: a gate that slides across the rings.
    public static string Level06()
    {
        return Build(new Layout
        {
            number = 6,
            hive = 850,
            firstWave = 1.8f,
            waveInterval = 0.54f,
            mitesPerWave = 10,
            miteSpeed = 2.7f,
            seed = 6,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 11.9f,
            previewTime = 5.4f,
            offColourCost = 4,
            championDamage = 37,
            gates = new[] { Slider(-1.2f, 13f, 4, 1.8f, 2.6f, 6f) },
            rings = new[] { Ring(-2.4f, 6f, UnitColour.Cyan), Ring(0f, 6f, UnitColour.Yellow), Ring(3f, 6f, UnitColour.Magenta) }
        });
    }

    // New: a big x5 beside a -20. No rings, as on level 4.
    public static string Level07()
    {
        return Build(new Layout
        {
            number = 7,
            hive = 2150,
            firstWave = 1.7f,
            waveInterval = 0.72f,
            mitesPerWave = 6,
            miteSpeed = 2.9f,
            seed = 7,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 9.6f,
            previewTime = 5.5f,
            offColourCost = 1,
            championDamage = 110,
            gates = new[] { Gate(-2.5f, 14f, -20), Gate(2.5f, 14f, 5) },
            rings = new RingSpec[0]
        });
    }

    // New: a gate that grows as drones cross it. A breather otherwise.
    public static string Level08()
    {
        return Build(new Layout
        {
            number = 8,
            hive = 1450,
            firstWave = 2.2f,
            waveInterval = 0.79f,
            mitesPerWave = 9,
            miteSpeed = 2.8f,
            seed = 24,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 13.7f,
            previewTime = 4.5f,
            offColourCost = 4,
            championDamage = 116,
            gates = new[] { Grower(-2.5f, 12f, 60, 4) },
            rings = new[] { Ring(-3.6f, 6f, UnitColour.Cyan), Ring(-1.2f, 6f, UnitColour.Yellow), Ring(2.5f, 6f, UnitColour.Magenta) }
        });
    }

    // New: a cut that slides behind the x3.
    public static string Level09()
    {
        return Build(new Layout
        {
            number = 9,
            hive = 1200,
            firstWave = 1.7f,
            waveInterval = 0.67f,
            mitesPerWave = 8,
            miteSpeed = 3.4f,
            seed = 9,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 9.5f,
            previewTime = 6.8f,
            offColourCost = 4,
            championDamage = 67,
            gates = new[] { Gate(-2.5f, 12f, -8), Gate(2.5f, 12f, 3), Slider(2.5f, 19f, -12, 1.2f, 1.2f, 5f) },
            rings = new[] { Ring(-2.5f, 6f, UnitColour.Cyan), Ring(1.2f, 6f, UnitColour.Yellow), Ring(3.6f, 6f, UnitColour.Magenta) }
        });
    }

    // New: both gates help, but only the x4 is enough.
    public static string Level10()
    {
        return Build(new Layout
        {
            number = 10,
            hive = 3000,
            firstWave = 1.6f,
            waveInterval = 0.46f,
            mitesPerWave = 8,
            miteSpeed = 3.1f,
            seed = 59,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 11.6f,
            previewTime = 5.6f,
            offColourCost = 4,
            championDamage = 123,
            gates = new[] { Gate(-2.5f, 12f, 4), Gate(2.5f, 12f, 2) },
            rings = new[] { Ring(-3.6f, 6f, UnitColour.Cyan), Ring(-1.2f, 6f, UnitColour.Yellow), Ring(2.5f, 6f, UnitColour.Magenta) }
        });
    }

    // A growing gate beside a -12.
    public static string Level11()
    {
        return Build(new Layout
        {
            number = 11,
            hive = 2150,
            firstWave = 1.6f,
            waveInterval = 0.37f,
            mitesPerWave = 7,
            miteSpeed = 3.4f,
            seed = 59,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 12.6f,
            previewTime = 6.4f,
            offColourCost = 4,
            championDamage = 153,
            gates = new[] { Gate(-2.5f, 13f, -12), Grower(2.5f, 13f, 80, 4) },
            rings = new[] { Ring(-2.5f, 6f, UnitColour.Cyan), Ring(1.2f, 6f, UnitColour.Yellow), Ring(3.6f, 6f, UnitColour.Magenta) }
        });
    }

    // Finale of the ramp: x4 beside a -15, then a sliding cut.
    public static string Level12()
    {
        return Build(new Layout
        {
            number = 12,
            hive = 2300,
            firstWave = 1.5f,
            waveInterval = 0.6f,
            mitesPerWave = 8,
            miteSpeed = 2.9f,
            seed = 59,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 8f,
            previewTime = 5.2f,
            offColourCost = 4,
            championDamage = 184,
            gates = new[] { Gate(-2.5f, 12f, 4), Gate(2.5f, 12f, -15), Slider(-2.5f, 19f, -15, 1.2f, 1.2f, 4f) },
            rings = new[] { Ring(-3.6f, 6f, UnitColour.Cyan), Ring(-1.2f, 6f, UnitColour.Yellow), Ring(2.5f, 6f, UnitColour.Magenta) }
        });
    }

    // Hard: one row, every slip loses.
    public static string Level13()
    {
        return Build(new Layout
        {
            number = 13,
            hive = 3750,
            firstWave = 1.5f,
            waveInterval = 0.75f,
            mitesPerWave = 8,
            miteSpeed = 3f,
            seed = 33,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 12.6f,
            previewTime = 5.4f,
            offColourCost = 4,
            championDamage = 151,
            gates = new[] { Gate(-2.5f, 13f, -20), Gate(2.5f, 13f, 4) },
            rings = new[] { Ring(-2.5f, 6f, UnitColour.Cyan), Ring(1.2f, 6f, UnitColour.Yellow), Ring(3.6f, 6f, UnitColour.Magenta) }
        });
    }

    // Hard: the x3, then a sliding -15.
    public static string Level14()
    {
        return Build(new Layout
        {
            number = 14,
            hive = 1800,
            firstWave = 1.5f,
            waveInterval = 0.73f,
            mitesPerWave = 7,
            miteSpeed = 4.2f,
            seed = 9,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 10.7f,
            previewTime = 6f,
            offColourCost = 4,
            championDamage = 87,
            gates = new[] { Gate(-2.5f, 11f, -20), Gate(2.5f, 11f, 3), Slider(2.5f, 17f, -15, 1.2f, 1.2f, 5f) },
            rings = new[] { Ring(-2.5f, 6f, UnitColour.Cyan), Ring(1.2f, 6f, UnitColour.Yellow), Ring(3.6f, 6f, UnitColour.Magenta) }
        });
    }

    // Hard: three rows, x2, a sliding -10 and x2 again.
    public static string Level15()
    {
        return Build(new Layout
        {
            number = 15,
            hive = 3850,
            firstWave = 2f,
            waveInterval = 0.69f,
            mitesPerWave = 7,
            miteSpeed = 4.4f,
            seed = 15,
            colours = new[] { UnitColour.Yellow, UnitColour.Magenta },
            colourTime = 10f,
            previewTime = 5.6f,
            offColourCost = 4,
            championDamage = 282,
            gates = new[] { Gate(-2.5f, 10f, -20), Gate(2.5f, 10f, 2), Slider(2.5f, 15f, -10, 1.2f, 1.2f, 5f), Gate(-2.5f, 20f, -30), Gate(2.5f, 20f, 2) },
            rings = new[] { Ring(-2.5f, 5f, UnitColour.Cyan), Ring(1.2f, 5f, UnitColour.Yellow), Ring(3.6f, 5f, UnitColour.Magenta) }
        });
    }

    // Lane 4: the mite rim (inverted hull), the halo sprite and the field backdrop
    public static string Materials()
    {
        var flat = Shader.Find("SWARMSHIFT/FlatUnlit");
        var log = new StringBuilder("materials:");

        var rim = MakeMaterial("Assets/Materials/UnitsRim.mat", flat, log);
        rim.enableInstancing = true;
        rim.SetFloat("_Cull", (float)CullMode.Front);

        var halo = MakeMaterial("Assets/Materials/Halo.mat", Shader.Find("SWARMSHIFT/Halo"), log);
        halo.enableInstancing = true;

        var field = MakeMaterial("Assets/Materials/Field.mat", flat, log);
        field.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        field.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        field.SetFloat("_ZWrite", 0f);
        field.renderQueue = (int)RenderQueue.Background; // drawn first, no depth write

        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static Material MakeMaterial(string path, Shader shader, StringBuilder log)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            log.Append($" created {path} ({shader.name});");
        }
        else
        {
            material.shader = shader;
            log.Append($" updated {path} ({shader.name});");
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    public static string BuildList()
    {
        EditorBuildSettings.scenes = ScenePaths.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
        EditorSceneManager.OpenScene(ScenePaths[0], OpenSceneMode.Single);
        var log = new StringBuilder("build scenes:");
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            log.Append($" {scene.path} ({scene.enabled})");
        }
        log.Append($"; open scene {EditorSceneManager.GetActiveScene().path}");
        return log.ToString();
    }

    static GateSpec Gate(float x, float z, int value)
    {
        return new GateSpec { x = x, z = z, value = value, halfWidth = 2.5f, slidePeriod = 5f };
    }

    static GateSpec Slider(float x, float z, int value, float halfWidth, float slide, float period)
    {
        return new GateSpec { x = x, z = z, value = value, halfWidth = halfWidth, slide = slide, slidePeriod = period };
    }

    static GateSpec Grower(float x, float z, int every, int cap)
    {
        return new GateSpec { x = x, z = z, value = 2, halfWidth = 2.5f, slidePeriod = 5f, growEvery = every, growCap = cap };
    }

    static RingSpec Ring(float x, float z, UnitColour colour)
    {
        return new RingSpec { x = x, z = z, colour = colour };
    }

    static string Build(Layout layout)
    {
        string scenePath = ScenePaths[layout.number - 1];
        var log = new StringBuilder();
        log.AppendLine($"replacing open scene {EditorSceneManager.GetActiveScene().path} (dirty {EditorSceneManager.GetActiveScene().isDirty})");

        var world = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/World.mat");
        var fade = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WorldFade.mat");
        var units = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Units.mat");
        var unitsRim = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/UnitsRim.mat");
        var halo = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Halo.mat");
        var fieldMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Field.mat");
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = AddCamera(fieldMaterial, out Field field);
        AddPlatform();

        var level = new GameObject("Level");
        var swarm = level.AddComponent<Swarm>();
        Set(swarm, "material", units);
        var mites = level.AddComponent<MiteWaves>();
        Set(mites, "material", units);
        Set(mites, "rimMaterial", unitsRim);
        var miteSettings = new SerializedObject(mites);
        miteSettings.FindProperty("firstWaveDelay").floatValue = layout.firstWave;
        miteSettings.FindProperty("waveInterval").floatValue = layout.waveInterval;
        miteSettings.FindProperty("mitesPerWave").intValue = layout.mitesPerWave;
        miteSettings.FindProperty("speed").floatValue = layout.miteSpeed;
        miteSettings.FindProperty("seed").intValue = layout.seed;
        SerializedProperty waveColours = miteSettings.FindProperty("colours");
        waveColours.arraySize = layout.colours.Length;
        for (int i = 0; i < layout.colours.Length; i++)
        {
            waveColours.GetArrayElementAtIndex(i).enumValueIndex = (int)layout.colours[i];
        }
        miteSettings.FindProperty("colourTime").floatValue = layout.colourTime;
        miteSettings.FindProperty("previewTime").floatValue = layout.previewTime;
        miteSettings.FindProperty("offColourCost").intValue = layout.offColourCost;
        miteSettings.ApplyModifiedPropertiesWithoutUndo();
        var autopilot = level.AddComponent<Autopilot>();
        autopilot.enabled = false;
        var director = level.AddComponent<LevelDirector>();

        Renderable("Lane", null, Vector3.zero, world).AddComponent<Lane>();

        GameObject shipObject = Renderable("Mothership", null, Vector3.zero, world);
        GameObject meterObject = Renderable("Charge Meter", shipObject.transform, new Vector3(0f, 1.15f, -1.3f), world);
        meterObject.transform.localRotation = Quaternion.Euler(27f, 0f, 0f);
        var meter = meterObject.AddComponent<ChargeMeter>();
        GameObject spark = Renderable("Spark", null, Vector3.zero, world);
        var mothership = shipObject.AddComponent<Mothership>();
        Set(mothership, "autopilot", autopilot);
        Set(mothership, "meter", meter);
        Set(mothership, "spark", spark.transform);

        var champion = Renderable("Champion", null, Vector3.zero, world).AddComponent<Champion>();
        var championSettings = new SerializedObject(champion);
        championSettings.FindProperty("hiveDamage").intValue = layout.championDamage;
        championSettings.ApplyModifiedPropertiesWithoutUndo();

        var gates = new Gate[layout.gates.Length];
        for (int i = 0; i < gates.Length; i++)
        {
            GateSpec spec = layout.gates[i];
            string sign = spec.value > 0 ? "×" + spec.value : "-" + -spec.value;
            gates[i] = MakeGate("Gate " + sign, spec, sign, world, fade, font);
        }

        var rings = new WarpRing[layout.rings.Length];
        for (int i = 0; i < rings.Length; i++)
        {
            rings[i] = MakeRing("Ring " + layout.rings[i].colour, layout.rings[i], world);
        }

        GameObject hiveObject = Renderable("Hive", null, new Vector3(0f, 0f, 37.5f), world);
        TextMeshPro hiveLabel = WorldLabel(hiveObject.transform, layout.hive.ToString(), 30f, new Vector2(4.6f, 2f), font);
        var hive = hiveObject.AddComponent<Hive>();
        Set(hive, "label", hiveLabel);
        var hiveSettings = new SerializedObject(hive);
        hiveSettings.FindProperty("startHitPoints").intValue = layout.hive;
        hiveSettings.ApplyModifiedPropertiesWithoutUndo();

        GameObject hud = AddHud(camera);
        TextMeshProUGUI title = HudText(hud.transform, "Level Label", "LEVEL " + layout.number, 24f, new Vector2(0.5f, 1f), new Vector2(0f, -76f), font);
        TextMeshProUGUI result = HudText(hud.transform, "Result", "HIVE CRACKED", 40f, new Vector2(0.5f, 0.5f), Vector2.zero, font);
        result.gameObject.SetActive(false);

        if (layout.number == 1)
        {
            var fingerObject = new GameObject("Ghost Finger", typeof(RectTransform));
            fingerObject.transform.SetParent(hud.transform, false);
            var finger = fingerObject.AddComponent<GhostFinger>();
            finger.raycastTarget = false;
            Set(finger, "mothership", mothership);
            RectTransform fingerRect = finger.rectTransform;
            fingerRect.anchorMin = fingerRect.anchorMax = new Vector2(0.5f, 0f);
            fingerRect.sizeDelta = new Vector2(80f, 80f);
            fingerRect.anchoredPosition = new Vector2(0f, 118f);
        }

        var failed = new GameObject("Failed Buttons", typeof(RectTransform));
        failed.transform.SetParent(hud.transform, false);
        Button revive = HudButton(failed.transform, "Revive", "REVIVE", new Vector2(0f, -76f), new Vector2(240f, 48f), 20f, Palette.Credit, font);
        TextMeshProUGUI reviveLabel = revive.GetComponentInChildren<TextMeshProUGUI>();
        reviveLabel.rectTransform.offsetMin = new Vector2(28f, 0f);
        Image chip = Panel(revive.transform, "Ad Chip", new Vector2(-98f, 0f), new Vector2(30f, 30f), Palette.Ink);
        TextMeshProUGUI chipLabel = HudText(chip.transform, "Label", "AD", 13f, new Vector2(0.5f, 0.5f), Vector2.zero, font);
        chipLabel.rectTransform.sizeDelta = new Vector2(30f, 30f);
        Button retry = HudButton(failed.transform, "Retry", "RETRY", new Vector2(0f, -144f), new Vector2(280f, 56f), 24f, Palette.Plus, font);
        failed.SetActive(false);

        AddEvents();

        var serialized = new SerializedObject(director);
        serialized.FindProperty("mothership").objectReferenceValue = mothership;
        serialized.FindProperty("swarm").objectReferenceValue = swarm;
        serialized.FindProperty("mites").objectReferenceValue = mites;
        serialized.FindProperty("hive").objectReferenceValue = hive;
        serialized.FindProperty("champion").objectReferenceValue = champion;
        serialized.FindProperty("autopilot").objectReferenceValue = autopilot;
        serialized.FindProperty("field").objectReferenceValue = field;
        serialized.FindProperty("haloMaterial").objectReferenceValue = halo;
        serialized.FindProperty("unitMaterial").objectReferenceValue = units;
        serialized.FindProperty("resultText").objectReferenceValue = result;
        serialized.FindProperty("failedButtons").objectReferenceValue = failed;
        serialized.FindProperty("reviveButton").objectReferenceValue = revive;
        serialized.FindProperty("retryButton").objectReferenceValue = retry;
        if (layout.number > GameScenes.LevelCount)
        {
            AddRunDirector(serialized, gates, rings, title);
        }
        else
        {
            SetArray(serialized.FindProperty("gates"), gates);
            SetArray(serialized.FindProperty("rings"), rings);
            AddLevelFlow(serialized);
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, scenePath);
        log.AppendLine($"saved {scenePath}: level {layout.number}, hive {layout.hive}, waves of {layout.mitesPerWave} every {layout.waveInterval} s at {layout.miteSpeed} units/s, " +
            $"{gates.Length} gates, {rings.Length} rings");
        return log.ToString();
    }

    static Camera AddCamera(Material fieldMaterial, out Field field)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetPositionAndRotation(new Vector3(0f, 15.5f, -11f), Quaternion.Euler(27f, 0f, 0f));
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Palette.FieldLow;
        camera.fieldOfView = 70f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 200f;
        camera.allowHDR = false;
        camera.allowMSAA = true; // off in the pipeline asset, switched on by RenderQuality
        cameraObject.AddComponent<AudioListener>();
        var cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        cameraData.renderPostProcessing = false;
        cameraData.antialiasing = AntialiasingMode.None;
        cameraData.renderShadows = false;
        field = Renderable("Field", cameraObject.transform, Vector3.zero, fieldMaterial).AddComponent<Field>();
        return camera;
    }

    static void AddPlatform()
    {
        var platform = new GameObject("YTGameWrapper");
        platform.AddComponent<YTGameSDK.YTGameWrapper>();
        platform.AddComponent<PlatformServices>();
        var sounds = new SerializedObject(platform.AddComponent<Sounds>());
        SetArray(sounds.FindProperty("clips"), System.Enum.GetNames(typeof(Sound)).Select(Clip).ToArray());
        sounds.FindProperty("music").objectReferenceValue = Clip("Music");
        sounds.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject AddHud(Camera camera)
    {
        var hud = new GameObject("HUD");
        var canvas = hud.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1f;
        canvas.sortingOrder = 1; // over the hive pods, which draw after everything else in the world
        var scaler = hud.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(390f, 844f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        hud.AddComponent<GraphicRaycaster>();
        return hud;
    }

    static void AddEvents()
    {
        var events = new GameObject("EventSystem");
        events.AddComponent<EventSystem>();
        events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    static AudioClip Clip(string name)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{name}.wav");
    }

    static GameObject Renderable(string name, Transform parent, Vector3 localPosition, Material material)
    {
        var gameObject = new GameObject(name);
        gameObject.transform.SetParent(parent, false);
        gameObject.transform.localPosition = localPosition;
        gameObject.AddComponent<MeshFilter>();
        var renderer = gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return gameObject;
    }

    static Gate MakeGate(string name, GateSpec spec, string sign, Material world, Material fade, TMP_FontAsset font)
    {
        GameObject gateObject = Renderable(name, null, new Vector3(spec.x, 0f, spec.z), world);
        GameObject field = Renderable("Field", gateObject.transform, Vector3.zero, fade);
        TextMeshPro label = WorldLabel(gateObject.transform, sign, 12f, new Vector2(2.4f, 1.2f), font);
        var gate = gateObject.AddComponent<Gate>();
        var serialized = new SerializedObject(gate);
        serialized.FindProperty("value").intValue = spec.value;
        serialized.FindProperty("halfWidth").floatValue = spec.halfWidth;
        serialized.FindProperty("slide").floatValue = spec.slide;
        serialized.FindProperty("slidePeriod").floatValue = spec.slidePeriod;
        serialized.FindProperty("growEvery").intValue = spec.growEvery;
        serialized.FindProperty("growCap").intValue = spec.growCap;
        serialized.FindProperty("frame").objectReferenceValue = gateObject.GetComponent<MeshFilter>();
        serialized.FindProperty("field").objectReferenceValue = field.GetComponent<MeshFilter>();
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return gate;
    }

    static WarpRing MakeRing(string name, RingSpec spec, Material world)
    {
        GameObject ringObject = Renderable(name, null, new Vector3(spec.x, 1.2f, spec.z), world);
        var ring = ringObject.AddComponent<WarpRing>();
        var serialized = new SerializedObject(ring);
        serialized.FindProperty("colour").enumValueIndex = (int)spec.colour;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return ring;
    }

    static TextMeshPro WorldLabel(Transform parent, string text, float size, Vector2 box, TMP_FontAsset font)
    {
        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(parent, false);
        var label = labelObject.AddComponent<TextMeshPro>();
        label.font = font;
        label.fontSharedMaterial = font.material;
        label.text = text;
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.rectTransform.sizeDelta = box;
        return label;
    }

    static TextMeshProUGUI HudText(Transform parent, string name, string text, float size, Vector2 anchor, Vector2 position, TMP_FontAsset font)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        var label = textObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSharedMaterial = font.material;
        label.text = text;
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(390f, size * 1.6f);
        return label;
    }

    static Image Panel(Transform parent, string name, Vector2 position, Vector2 size, Color colour)
    {
        var panelObject = new GameObject(name, typeof(RectTransform));
        panelObject.transform.SetParent(parent, false);
        var image = panelObject.AddComponent<Image>();
        image.color = colour;
        RectTransform rect = image.rectTransform;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return image;
    }

    // A flat button in the HUD look: fill colour, 2 dp ink outline, ink Exo 2 label.
    static Button HudButton(Transform parent, string name, string text, Vector2 position, Vector2 size, float textSize, Color fill, TMP_FontAsset font)
    {
        Image image = Panel(parent, name, position, size, fill);
        var outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = Palette.Ink;
        outline.effectDistance = new Vector2(2f, -2f);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        TextMeshProUGUI label = HudText(image.transform, "Label", text, textSize, new Vector2(0.5f, 0.5f), Vector2.zero, font);
        label.color = Palette.Ink;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return button;
    }

    static void Set(Object target, string property, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetArray(SerializedProperty property, params Object[] values)
    {
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
