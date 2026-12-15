using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using System.Linq;

public static class SHCryptPolish
{
    const string Folder = "Assets/SHCryptArt/";
    static Material lit, unlit;
    static int layer;
    static int order;

    [MenuItem("Shadow Hunters/Acabado visual final de ambos niveles")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("Detener Play primero."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/SHCryptArt" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 32;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }
        lit = Mat("StoneLit", "Universal Render Pipeline/2D/Sprite-Lit-Default");
        unlit = Mat("PropUnlit", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (lit == null || unlit == null) { Debug.LogError("No se encontraron shaders 2D URP."); return; }
        var floors = Enumerable.Range(0,6).Select(i => MakeTile("Floor"+i)).ToArray();
        var walls = Enumerable.Range(0,3).Select(i => MakeTile("Wall"+i)).ToArray();
        if (floors.Any(t => t.sprite == null) || walls.Any(t => t.sprite == null)) { Debug.LogError("Faltan sprites."); return; }
        // Preserve the existing outdoor map and its game logic.
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Replace("Dmg Zone", "Hazard"); Replace("Cure", "Heal");
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        scene = EditorSceneManager.OpenScene("Assets/Scenes/Level2.unity");
        var ground = GameObject.Find("camino y suelo").GetComponent<Tilemap>();
        var wall = GameObject.Find("paredes").GetComponent<Tilemap>();
        var gRenderer = ground.GetComponent<TilemapRenderer>();
        var wRenderer = wall.GetComponent<TilemapRenderer>();
        layer = gRenderer.sortingLayerID; order = Mathf.Max(gRenderer.sortingOrder,wRenderer.sortingOrder)+1;
        gRenderer.sharedMaterial = lit; wRenderer.sharedMaterial = lit;
        ground.color = Color.white; wall.color = Color.white;
        var player = GameObject.Find("Clary");
        var origin = ground.WorldToCell(player.transform.position);
        foreach (var cell in ground.cellBounds.allPositionsWithin)
        {
            if (!ground.HasTile(cell)) continue;
            int i = Mathf.Abs(cell.x*17+cell.y*23+cell.x*cell.y*3)%3;
            if (cell.y >= origin.y+9) i += 3;
            ground.SetTile(cell,floors[i]);
        }
        foreach (var cell in wall.cellBounds.allPositionsWithin)
            if (wall.HasTile(cell)) wall.SetTile(cell,walls[Mathf.Abs(cell.x*7+cell.y*11)%3]);
        foreach (string n in new[] {"SH_Cripta_Decoracion","SH_Cripta_Final"})
        {
            var old = GameObject.Find(n); if (old != null) Object.DestroyImmediate(old);
        }
        var root = new GameObject("SH_Cripta_Final");
        var global = GameObject.Find("Global Light 2D");
        var ambient = global == null ? null : global.GetComponent<Light2D>();
        if (ambient != null) { ambient.color = new Color(.73f,.77f,1f); ambient.intensity = .65f; }
        else { var go = new GameObject("SH_Luz_Ambiente"); go.transform.SetParent(root.transform); ambient = go.AddComponent<Light2D>(); ambient.lightType = Light2D.LightType.Global; ambient.color = new Color(.73f,.77f,1f); ambient.intensity = .65f; }
        SetLayers(ambient);
        int[,] torchPositions = {{-3,2},{3,2},{-3,-2},{10,3},{15,3},{15,-3},{10,-3},{12,7},{9,10},{16,10},{9,15},{16,15},{-4,10},{1,10},{-4,15},{1,15}};
        for (int i=0;i<torchPositions.GetLength(0);i++)
        {
            var pos = origin+new Vector3Int(torchPositions[i,0],torchPositions[i,1],0);
            if (!ground.HasTile(pos) || wall.HasTile(pos)) continue;
            var obj = Prop(root,ground,pos,"Torch",true);
            Light(obj,new Color(1f,.55f,.23f),4.3f,1.65f);
        }
        int[,] columns = {{-4,1},{4,1},{9,0},{16,0},{8,13},{17,13},{-5,13},{2,13}};
        for(int i=0;i<columns.GetLength(0);i++) Place(root,ground,wall,origin,columns[i,0],columns[i,1],"Pillar");
        int[,] bones = {{-3,-1},{3,-2},{10,-2},{15,2},{9,12},{16,14},{-4,12},{1,14}};
        for(int i=0;i<bones.GetLength(0);i++) Place(root,ground,wall,origin,bones[i,0],bones[i,1],"Bones");
        var altarCell = origin+new Vector3Int(12,14,0);
        if (ground.HasTile(altarCell) && !wall.HasTile(altarCell))
        {
            var altar = Prop(root,ground,altarCell,"Altar",false);
            Light(altar,new Color(1f,.23f,.57f),4.0f,1.3f);
        }
        Replace("Dmg Zone","Hazard"); Replace("Cure","Heal");
        if (Camera.main != null) { Camera.main.clearFlags = CameraClearFlags.SolidColor; Camera.main.backgroundColor = new Color(.025f,.022f,.04f); }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("ACABADO VISUAL FINAL APLICADO. Prueba Level2 en Play.");
    }
    static void SetLayers(Light2D light)
    {
        var so = new SerializedObject(light);
        var prop = so.FindProperty("m_ApplyToSortingLayers");
        if (prop == null || !prop.isArray) return;
        prop.arraySize = SortingLayer.layers.Length;
        for(int i=0;i<prop.arraySize;i++) prop.GetArrayElementAtIndex(i).intValue=SortingLayer.layers[i].id;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Light(GameObject parent,Color color,float radius,float intensity)
    {
        var go = new GameObject("Luz 2D"); go.transform.SetParent(parent.transform,false);
        var l=go.AddComponent<Light2D>(); l.lightType=Light2D.LightType.Point;
        l.color=color; l.intensity=intensity; l.pointLightInnerRadius=.65f; l.pointLightOuterRadius=radius;
        l.pointLightInnerAngle=360; l.pointLightOuterAngle=360; l.falloffIntensity=.65f;
        SetLayers(l);
    }
    static void Place(GameObject root,Tilemap ground,Tilemap wall,Vector3Int origin,int x,int y,string name)
    {
        var p=origin+new Vector3Int(x,y,0);
        if(ground.HasTile(p) && !wall.HasTile(p)) Prop(root,ground,p,name,false);
    }
    static GameObject Prop(GameObject root,Tilemap map,Vector3Int cell,string name,bool emissive)
    {
        var obj=new GameObject(name); obj.transform.SetParent(root.transform); obj.transform.position=map.GetCellCenterWorld(cell);
        var sr=obj.AddComponent<SpriteRenderer>(); sr.sprite=SpriteFor(name); sr.sharedMaterial=emissive?unlit:lit; sr.sortingLayerID=layer; sr.sortingOrder=order;
        return obj;
    }
    static void Replace(string objectName,string art)
    {
        var obj=GameObject.Find(objectName); if(obj==null) return;
        var sr=obj.GetComponentInChildren<SpriteRenderer>(); if(sr==null) return;
        sr.sprite=SpriteFor(art); sr.color=Color.white; sr.sharedMaterial=unlit;
    }
    static Sprite SpriteFor(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(Folder+name+".png"); }
    static Tile MakeTile(string name)
    {
        var path=Folder+name+".asset"; var t=AssetDatabase.LoadAssetAtPath<Tile>(path);
        if(t==null) { t=ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(t,path); }
        t.sprite=SpriteFor(name); t.colliderType=Tile.ColliderType.None; EditorUtility.SetDirty(t); return t;
    }
    static Material Mat(string name,string shaderName)
    {
        var shader=Shader.Find(shaderName); if(shader==null) return null;
        string path=Folder+name+".mat"; var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null) {m=new Material(shader); AssetDatabase.CreateAsset(m,path);} return m;
    }
}
