using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using System.IO;
using System.Collections.Generic;

public static class ShadowVisualUpgrade
{
    const string Folder = "Assets/ShadowHuntersArt";

    [MenuItem("Shadow Hunters/Mejorar estetica de cripta")]
    static void Upgrade()
    {
        if (EditorApplication.isPlaying) return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.OpenScene(
            "Assets/Scenes/Level2.unity");

        var ground = GameObject.Find("camino y suelo")
            .GetComponent<Tilemap>();

        var walls = GameObject.Find("paredes")
            .GetComponent<Tilemap>();

        Tile[] floors = new Tile[4];

        for (int i = 0; i < 4; i++)
            floors[i] = MakeTile("CryptFloor" + i, 0, i);

        Tile wall = MakeTile("CryptWall", 1, 0);

        Sprite torch = MakeSprite("CryptTorch", 2, 0);
        Sprite hazard = MakeSprite("CryptHazard", 3, 0);
        Sprite heal = MakeSprite("CryptHeal", 4, 0);

        ground.color = Color.white;
        walls.color = Color.white;

        Shader shader = Shader.Find(
            "Universal Render Pipeline/2D/Sprite-Unlit-Default");

        Material mat = null;

        if (shader != null)
        {
            string path = Folder + "/CryptMaterial.mat";
            mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            ground.GetComponent<TilemapRenderer>().sharedMaterial = mat;
            walls.GetComponent<TilemapRenderer>().sharedMaterial = mat;
        }

        var cells = new List<Vector3Int>();

        foreach (var p in ground.cellBounds.allPositionsWithin)
        {
            if (!ground.HasTile(p)) continue;

            int index = Mathf.Abs(p.x * 13 + p.y * 17) % 4;

            ground.SetTile(p, floors[index]);
            cells.Add(p);
        }

        foreach (var p in walls.cellBounds.allPositionsWithin)
        {
            if (walls.HasTile(p))
                walls.SetTile(p, wall);
        }

        var old = GameObject.Find("SH_Cripta_Decoracion");

        if (old != null)
            Object.DestroyImmediate(old);

        var decor = new GameObject("SH_Cripta_Decoracion");
        var positions = new List<Vector3>();

        foreach (var p in cells)
        {
            if (!walls.HasTile(p + Vector3Int.up))
                continue;

            Vector3 pos = ground.GetCellCenterWorld(p);

            bool near = false;

            foreach (var other in positions)
                if (Vector2.Distance(pos, other) < 5f)
                    near = true;

            if (near) continue;

            var obj = new GameObject("Antorcha_" + positions.Count);

            obj.transform.SetParent(decor.transform);
            obj.transform.position = pos;

            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = torch;
            sr.sortingOrder = 2;

            if (mat != null)
                sr.sharedMaterial = mat;

            positions.Add(pos);

            if (positions.Count >= 14)
                break;
        }

        ReplaceSprite("Dmg Zone", hazard, mat);
        ReplaceSprite("Cure", heal, mat);

        if (Camera.main != null)
            Camera.main.backgroundColor =
                new Color(0.025f, 0.025f, 0.055f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("CRIPTA MEJORADA CORRECTAMENTE");
    }

    static void ReplaceSprite(string name, Sprite sprite, Material mat)
    {
        var obj = GameObject.Find(name);

        if (obj == null) return;

        var sr = obj.GetComponentInChildren<SpriteRenderer>();

        if (sr == null) return;

        sr.sprite = sprite;
        sr.color = Color.white;

        if (mat != null)
            sr.sharedMaterial = mat;
    }

    static Tile MakeTile(string name, int type, int variant)
    {
        Sprite sprite = MakeSprite(name, type, variant);

        string path = Folder + "/" + name + ".asset";

        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);

        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }

        tile.sprite = sprite;
        tile.colliderType = Tile.ColliderType.None;

        EditorUtility.SetDirty(tile);

        return tile;
    }

    static Sprite MakeSprite(string name, int type, int variant)
    {
        Texture2D tex = new Texture2D(
            32, 32, TextureFormat.RGBA32, false);

        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            Color32 c = new Color32(0, 0, 0, 0);

            int noise = Mathf.Abs(
                x * 17 + y * 23 + x * y * 3 + variant * 11) % 12;

            if (type == 0)
            {
                bool joint = y % 16 == 0 ||
                    (x + (y / 16) * 8) % 16 == 0;

                c = joint
                    ? new Color32(30, 32, 44, 255)
                    : new Color32(
                        (byte)(61 + noise),
                        (byte)(64 + noise),
                        (byte)(80 + noise), 255);

                if (y % 16 == 1)
                    c = new Color32(83, 86, 103, 255);

                if (variant == 2 && x == y / 2 + 7)
                    c = new Color32(39, 43, 54, 255);
            }

            if (type == 1)
            {
                bool joint = y % 8 == 0 ||
                    (x + (y / 8) * 8) % 16 == 0;

                c = joint
                    ? new Color32(25, 24, 38, 255)
                    : new Color32(
                        (byte)(86 + noise),
                        (byte)(83 + noise),
                        (byte)(105 + noise), 255);

                if (y > 26)
                    c = new Color32(123, 119, 143, 255);

                if (y < 5)
                    c = new Color32(37, 35, 53, 255);
            }

            if (type == 2)
            {
                float d = Vector2.Distance(
                    new Vector2(x, y), new Vector2(16, 21));

                if (d < 13)
                    c = new Color32(255, 134, 35,
                        (byte)(45 * (1 - d / 13)));

                if (x >= 14 && x <= 17 && y >= 4 && y <= 19)
                    c = new Color32(102, 65, 38, 255);

                if (d < 6)
                    c = new Color32(255, 110, 25, 255);

                if (d < 3)
                    c = new Color32(255, 236, 117, 255);
            }

            if (type == 3 || type == 4)
            {
                float d = Vector2.Distance(
                    new Vector2(x, y), new Vector2(16, 16));

                bool symbol = Mathf.Abs(x - 16) < 2 ||
                              Mathf.Abs(y - 16) < 2;

                if (d < 12)
                    c = type == 3
                        ? new Color32(96, 25, 65, 150)
                        : new Color32(25, 105, 94, 150);

                if ((d > 10 && d < 13) || (symbol && d < 8))
                    c = type == 3
                        ? new Color32(234, 65, 133, 255)
                        : new Color32(88, 240, 185, 255);
            }

            tex.SetPixel(x, y, c);
        }

        tex.Apply();

        string path = Folder + "/" + name + ".png";

        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(
            path, ImportAssetOptions.ForceSynchronousImport);

        var importer = (TextureImporter)
            AssetImporter.GetAtPath(path);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression =
            TextureImporterCompression.Uncompressed;

        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
