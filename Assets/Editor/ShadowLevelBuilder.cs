using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

public static class ShadowLevelBuilder
{
    [MenuItem("Shadow Hunters/Construir niveles")]
    public static void Build()
    {
        const string first = "Assets/Scenes/SampleScene.unity";
        const string second = "Assets/Scenes/Level2.unity";

        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Detener Play antes de construir.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.OpenScene(first);

        Tilemap ground = GameObject.Find("camino y suelo").GetComponent<Tilemap>();
        Tilemap walls = GameObject.Find("paredes").GetComponent<Tilemap>();

        var tiles = ground.GetTilesBlock(ground.cellBounds)
            .Where(t => t != null)
            .GroupBy(t => t)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key).ToArray();

        var wallTiles = walls.GetTilesBlock(walls.cellBounds)
            .Where(t => t != null)
            .GroupBy(t => t)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key).ToArray();

        if (tiles.Length < 2 || wallTiles.Length == 0)
        {
            Debug.LogError("No se encontraron suficientes tiles.");
            return;
        }

        TileBase grass = tiles.FirstOrDefault(t =>
            t.name.ToLower().Contains("grass")) ?? tiles[0];

        TileBase stone = tiles.FirstOrDefault(t =>
            t.name.ToLower().Contains("stone") && t != grass)
            ?? tiles.First(t => t != grass);

        TileBase wall = wallTiles[0];

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(second) == null)
            EditorSceneManager.SaveScene(scene, second, true);

        GameObject previous = GameObject.Find("SH_Nivel1_Decoracion");
        if (previous != null)
            Object.DestroyImmediate(previous);

        GameObject decoration = new GameObject("SH_Nivel1_Decoracion");

        var plants = scene.GetRootGameObjects()
            .Where(o => o.name.StartsWith("TX Bush") ||
                        o.name.StartsWith("TX Plant"))
            .ToArray();

        var occupied = scene.GetRootGameObjects()
            .Where(o => o.GetComponent<SpriteRenderer>() != null ||
                        o.name == "Clary")
            .Select(o => o.transform.position).ToList();

        var random = new System.Random(32);
        BoundsInt bounds = ground.cellBounds;
        int count = 0;

        if (plants.Length > 0)
        {
            for (int i = 0; i < 400 && count < 24; i++)
            {
                Vector3Int cell = new Vector3Int(
                    random.Next(bounds.xMin + 1, bounds.xMax - 1),
                    random.Next(bounds.yMin + 1, bounds.yMax - 1), 0);

                if (ground.GetTile(cell) != grass || walls.HasTile(cell))
                    continue;

                Vector3 pos = ground.GetCellCenterWorld(cell);

                if (occupied.Any(p => Vector2.Distance(p, pos) < 2.2f))
                    continue;

                GameObject plant = Object.Instantiate(
                    plants[random.Next(plants.Length)],
                    decoration.transform);

                plant.name = "Vegetacion_" + count;
                plant.transform.position = pos;
                occupied.Add(pos);
                count++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        scene = EditorSceneManager.OpenScene(second);

        ground = GameObject.Find("camino y suelo").GetComponent<Tilemap>();
        walls = GameObject.Find("paredes").GetComponent<Tilemap>();

        ground.ClearAllTiles();
        walls.ClearAllTiles();

        GameObject player = GameObject.Find("Clary");
        Vector3Int origin = ground.WorldToCell(player.transform.position);

        HashSet<Vector3Int> floor = new HashSet<Vector3Int>();

        Room(floor, origin, -4, -3, 4, 3);
        Room(floor, origin, 5, -1, 8, 1);
        Room(floor, origin, 9, -4, 16, 4);
        Room(floor, origin, 11, 5, 13, 8);
        Room(floor, origin, 8, 9, 17, 16);
        Room(floor, origin, 3, 11, 7, 13);
        Room(floor, origin, -5, 9, 2, 16);

        foreach (Vector3Int cell in floor)
            ground.SetTile(cell, stone);

        HashSet<Vector3Int> border = new HashSet<Vector3Int>();

        foreach (Vector3Int cell in floor)
        {
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int next = cell + new Vector3Int(x, y, 0);
                if (!floor.Contains(next))
                    border.Add(next);
            }
        }

        foreach (Vector3Int cell in border)
            walls.SetTile(cell, wall);

        ground.color = new Color(0.68f, 0.72f, 0.85f);
        walls.color = new Color(0.55f, 0.60f, 0.78f);

        foreach (Collider2D collider in ground.GetComponents<Collider2D>())
            collider.enabled = false;

        foreach (Collider2D collider in walls.GetComponents<Collider2D>())
            collider.enabled = false;

        GameObject oldCollision = GameObject.Find("SH_MurosColision");
        if (oldCollision != null)
            Object.DestroyImmediate(oldCollision);

        GameObject collision = new GameObject("SH_MurosColision");
        collision.layer = walls.gameObject.layer;

        foreach (Vector3Int cell in border)
        {
            BoxCollider2D box = collision.AddComponent<BoxCollider2D>();
            box.offset = (Vector2)ground.GetCellCenterWorld(cell);
            box.size = Vector2.one;
        }

        foreach (GameObject obj in scene.GetRootGameObjects())
        {
            if (obj.name.StartsWith("TX Bush") ||
                obj.name.StartsWith("TX Plant") ||
                obj.name.StartsWith("TX Tree") ||
                obj.name == "SH_Nivel1_Decoracion" ||
                obj.name == "TX Props Well")
                obj.SetActive(false);
        }

        Move("TX Props Chest", ground, origin, 14, 13);
        Move("TX Props Gravestone B", ground, origin, -2, 13);
        Move("TX Props Wooden Gate", ground, origin, 0, 15);
        Move("Dmg Zone", ground, origin, 12, 2);
        Move("Cure", ground, origin, 10, 11);
        Move("NPC_Aldeano", ground, origin, -2, 1);
        Move("ObjInteractuable", ground, origin, 15, 1);

        if (Camera.main != null)
            Camera.main.backgroundColor =
                new Color(0.045f, 0.04f, 0.085f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var buildScenes = EditorBuildSettings.scenes.ToList();

        foreach (string path in new[] {
            "Assets/Scenes/MainMenuScene.unity", first, second })
        {
            int index = buildScenes.FindIndex(s => s.path == path);

            if (index < 0)
                buildScenes.Add(new EditorBuildSettingsScene(path, true));
            else
                buildScenes[index] = new EditorBuildSettingsScene(path, true);
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = ground.gameObject;

        Debug.Log("NIVELES GENERADOS. Vegetacion: " + count +
                  ". Tiles de cripta: " + floor.Count +
                  ". Muros: " + border.Count);
    }

    static void Room(HashSet<Vector3Int> floor, Vector3Int origin,
                     int x1, int y1, int x2, int y2)
    {
        for (int x = x1; x <= x2; x++)
        for (int y = y1; y <= y2; y++)
            floor.Add(origin + new Vector3Int(x, y, 0));
    }

    static void Move(string name, Tilemap map,
                     Vector3Int origin, int x, int y)
    {
        GameObject obj = GameObject.Find(name);

        if (obj != null)
        {
            Vector3 pos = map.GetCellCenterWorld(
                origin + new Vector3Int(x, y, 0));

            pos.z = obj.transform.position.z;
            obj.transform.position = pos;
        }
    }
}
