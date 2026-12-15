using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using System.IO;

public static class P4SceneFix
{
    const string Root = "Assets/P4_CombateVisual";

    [MenuItem("Tools/Persona 4/Reparar escena de prueba")]
    public static void Build()
    {
        if (!Application.isBatchMode &&
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Directory.CreateDirectory(Root + "/Demo");

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        GameObject camera = new GameObject("Main Camera");
        camera.tag = "MainCamera";

        Camera cam = camera.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 3;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.08f, .07f, .13f);

        camera.transform.position = new Vector3(0, 0, -10);

        GameObject light = new GameObject("Global Light 2D");
        Light2D globalLight = light.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 1f;

        GameObject clary = Spawn(
            "ClaryAttackVisual", scene,
            new Vector3(-1.7f, -.7f, 0)
        );

        GameObject enemy = Spawn(
            "EnemyVisual", scene,
            new Vector3(1.7f, -.7f, 0)
        );

        var demo = new GameObject("Controles de prueba")
            .AddComponent<P4CombatVisualDemo>();

        demo.clary = clary.GetComponent<Animator>();
        demo.enemy = enemy.GetComponent<Animator>();

        demo.runePrefabs = new GameObject[]
        {
            Load("Rune_Fuerza"),
            Load("Rune_Curacion"),
            Load("Rune_Velocidad")
        };

        if (!EditorSceneManager.SaveScene(
            scene, Root + "/Demo/P4_CombateVisual.unity"))
            throw new System.Exception("No se pudo guardar la escena.");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("P4: ESCENA CREADA CORRECTAMENTE");
    }

    static GameObject Load(string name)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            Root + "/Prefabs/" + name + ".prefab"
        );

        if (prefab == null)
            throw new System.Exception("Falta prefab: " + name);

        return prefab;
    }

    static GameObject Spawn(
        string name, Scene scene, Vector3 position)
    {
        var obj = (GameObject)PrefabUtility.InstantiatePrefab(
            Load(name), scene
        );

        obj.transform.position = position;
        return obj;
    }
}
