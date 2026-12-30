// The Run and Home scenes, and the parts that link levels and runs to them.
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static partial class BuildLevels
{
    // One scene for every hive of a run. Its gates and ring are patterns that RunDirector copies; its numbers are replaced on load.
    public static string RunScene()
    {
        return Build(new Layout
        {
            number = GameScenes.Run + 1,
            hive = 1000,
            firstWave = 2f,
            waveInterval = 1f,
            mitesPerWave = 5,
            miteSpeed = 2.5f,
            seed = 1,
            colours = new[] { UnitColour.Cyan, UnitColour.Yellow },
            colourTime = 12f,
            previewTime = 5.8f,
            offColourCost = 4,
            championDamage = 50,
            gates = new[] { Gate(0f, 12f, 2), Gate(0f, 12f, -5) },
            rings = new[] { Ring(0f, 6f, UnitColour.Cyan) }
        });
    }

    public static string HomeScene()
    {
        var world = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/World.mat");
        var units = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Units.mat");
        var fieldMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Field.mat");
        string scenePath = ScenePaths[GameScenes.Home];
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = AddCamera(fieldMaterial, out _);
        camera.transform.SetPositionAndRotation(new Vector3(0f, 7.5f, -8f), Quaternion.Euler(33f, 0f, 0f));
        AddPlatform();

        GameObject shipObject = Renderable("Mothership", null, new Vector3(0f, 0f, 1.6f), world);
        GameObject spark = Renderable("Spark", null, Vector3.zero, world);
        var mothership = shipObject.AddComponent<Mothership>();
        Set(mothership, "spark", spark.transform);
        var show = new GameObject("Home Show").AddComponent<HomeShow>();
        Set(show, "mothership", mothership);
        Set(show, "unitMaterial", units);
        shipObject.transform.SetParent(show.transform, true);

        var home = AddHud(camera).AddComponent<HomeScreen>();
        Set(home, "font", AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath));
        Set(home, "show", show);
        AddEvents();

        EditorSceneManager.SaveScene(scene, scenePath);
        return $"saved {scenePath}";
    }

    static void AddLevelFlow(SerializedObject director)
    {
        var flow = new SerializedObject(((LevelDirector)director.targetObject).gameObject.AddComponent<LevelFlow>());
        Link(flow, director, "mothership", "champion", "hive", "resultText", "failedButtons", "reviveButton", "retryButton");
        flow.ApplyModifiedPropertiesWithoutUndo();
    }

    static void AddRunDirector(SerializedObject director, Gate[] gates, WarpRing[] rings, TextMeshProUGUI title)
    {
        var run = new SerializedObject(((LevelDirector)director.targetObject).gameObject.AddComponent<RunDirector>());
        Link(run, director, "mothership", "champion", "mites", "hive", "resultText", "failedButtons", "reviveButton", "retryButton");
        run.FindProperty("goodGate").objectReferenceValue = gates[0];
        run.FindProperty("cutGate").objectReferenceValue = gates[1];
        run.FindProperty("ring").objectReferenceValue = rings[0];
        run.FindProperty("title").objectReferenceValue = title;
        run.ApplyModifiedPropertiesWithoutUndo();
        foreach (Gate gate in gates)
        {
            gate.gameObject.SetActive(false);
        }
        rings[0].gameObject.SetActive(false);

        var hive = (Hive)director.FindProperty("hive").objectReferenceValue;
        var label = hive.GetComponentInChildren<TextMeshPro>();
        label.enableAutoSizing = true; // late hives pass 9,999
        label.fontSizeMin = 12f;
        label.fontSizeMax = label.fontSize;
    }

    static void Link(SerializedObject target, SerializedObject director, params string[] shared)
    {
        target.FindProperty("director").objectReferenceValue = director.targetObject;
        foreach (string name in shared)
        {
            target.FindProperty(name).objectReferenceValue = director.FindProperty(name).objectReferenceValue;
        }
    }
}
