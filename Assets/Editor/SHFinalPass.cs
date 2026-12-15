using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using System.Linq;
using System.Collections.Generic;

public static class SHFinalPass
{
    const string First="Assets/Scenes/SampleScene.unity", Second="Assets/Scenes/Level2.unity", Menu="Assets/Scenes/MainMenuScene.unity";
    const string Art="Assets/SHCryptArt/";
    [MenuItem("Shadow Hunters/Finalizar nivel 1 y conectar niveles")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("Detener Play primero"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Second)==null) { Debug.LogError("Falta Level2"); return; }
        var lit=AssetDatabase.LoadAssetAtPath<Material>(Art+"StoneLit.mat");
        var unlit=AssetDatabase.LoadAssetAtPath<Material>(Art+"PropUnlit.mat");
        var torch=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"Torch.png");
        if(lit==null || unlit==null || torch==null) { Debug.LogError("Primero aplica Acabado visual final de ambos niveles"); return; }
        var scene=EditorSceneManager.OpenScene(First);
        var ground=FindMap("camino y suelo"); var wall=FindMap("paredes");
        var player=GameObject.Find("Clary"); var gate=GameObject.Find("TX Props Wooden Gate");
        if(ground==null || wall==null || player==null || gate==null) { Debug.LogError("Faltan objetos en nivel 1"); return; }
        var gr=ground.GetComponent<TilemapRenderer>();
        gr.sharedMaterial=lit; wall.GetComponent<TilemapRenderer>().sharedMaterial=lit;
        var global=GameObject.Find("Global Light 2D");
        var ambient=global==null?null:global.GetComponent<Light2D>();
        if(ambient!=null) { ambient.color=new Color(.86f,.88f,1f); ambient.intensity=.83f; }
        Remove("SH_Exterior_Final");
        var root=new GameObject("SH_Exterior_Final");
        foreach(var obj in scene.GetRootGameObjects())
        {
            if(!obj.name.StartsWith("TX ")) continue;
            foreach(var sr in obj.GetComponentsInChildren<SpriteRenderer>()) sr.sharedMaterial=lit;
        }
        var previousPlants=GameObject.Find("SH_Nivel1_Decoracion");
        if(previousPlants!=null) foreach(var sr in previousPlants.GetComponentsInChildren<SpriteRenderer>()) sr.sharedMaterial=lit;
        var samples=ground.GetTilesBlock(ground.cellBounds).Where(t=>t!=null).GroupBy(t=>t).OrderByDescending(g=>g.Count()).ToArray();
        var grass=samples.FirstOrDefault(g=>g.Key.name.ToLowerInvariant().Contains("grass")) ?? samples.FirstOrDefault();
        var path=samples.FirstOrDefault(g=>g.Key!= (grass==null?null:grass.Key) && g.Key.name.ToLowerInvariant().Contains("stone")) ?? samples.FirstOrDefault(g=>g.Key!=(grass==null?null:grass.Key));
        var occupied=scene.GetRootGameObjects().Where(o=>o.name.StartsWith("TX ") || o.name=="Clary" || o.name=="Dmg Zone" || o.name=="Cure" || o.name=="NPC_Aldeano" || o.name=="ObjInteractuable").Select(o=>o.transform.position).ToList();
        if(previousPlants!=null) occupied.AddRange(previousPlants.GetComponentsInChildren<SpriteRenderer>().Select(s=>s.transform.position));
        var plants=scene.GetRootGameObjects().Where(o=>o.name.StartsWith("TX Bush")||o.name.StartsWith("TX Plant")).Select(o=>o.GetComponentInChildren<SpriteRenderer>()).Where(s=>s!=null && s.sprite!=null).ToArray();
        var rng=new System.Random(123);
        var available=new List<Vector3Int>();
        foreach(var c in ground.cellBounds.allPositionsWithin) if(ground.HasTile(c)&&!wall.HasTile(c)) available.Add(c);
        var cells=available.OrderBy(c=>rng.Next()).ToArray();
        int count=0, lamps=0;
        foreach(var c in cells)
        {
            if(grass==null || ground.GetTile(c)!=grass.Key) continue;
            var pos=ground.GetCellCenterWorld(c);
            if(occupied.Any(p=>Vector2.Distance(p,pos)<1.65f)) continue;
            bool nearPath=path!=null && new[]{Vector3Int.left,Vector3Int.right,Vector3Int.up,Vector3Int.down}.Any(d=>ground.GetTile(c+d)==path.Key);
            if(nearPath && lamps<8 && Vector2.Distance(pos,player.transform.position)>2f)
            {
                var go=Prop(root,pos,torch,unlit,gr.sortingLayerID,Mathf.Max(1,gr.sortingOrder+2),"Farol_"+lamps);
                AddLight(go,new Color(1f,.64f,.32f),3.3f,1.05f);
                lamps++; occupied.Add(pos); continue;
            }
            if(count>=16 || plants.Length==0 || nearPath) continue;
            var src=plants[rng.Next(plants.Length)];
            var prop=Prop(root,pos,src.sprite,lit,src.sortingLayerID,src.sortingOrder,"Vegetacion_"+count);
            prop.transform.localScale=src.transform.lossyScale*.8f;
            prop.GetComponent<SpriteRenderer>().color=src.color;
            occupied.Add(pos); count++;
        }
        AddLight(Prop(root,gate.transform.position+new Vector3(-1.1f,-.5f,0),torch,unlit,gr.sortingLayerID,2,"Farol_Entrada_Izq"),new Color(.9f,.48f,.32f),3.8f,1.3f);
        AddLight(Prop(root,gate.transform.position+new Vector3(1.1f,-.5f,0),torch,unlit,gr.sortingLayerID,2,"Farol_Entrada_Der"),new Color(.9f,.48f,.32f),3.8f,1.3f);
        if(Camera.main!=null) { Camera.main.clearFlags=CameraClearFlags.SolidColor; Camera.main.backgroundColor=new Color(.035f,.05f,.075f); }
        Route(ground,wall,player,gate,"Level2","Nivel 1 | Encuentra la entrada a la cripta");
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        scene=EditorSceneManager.OpenScene(Second);
        ground=FindMap("camino y suelo"); wall=FindMap("paredes"); player=GameObject.Find("Clary"); gate=GameObject.Find("TX Props Wooden Gate");
        if(ground==null || wall==null || player==null || gate==null) { Debug.LogError("Faltan objetos en nivel 2"); return; }
        Route(ground,wall,player,gate,"","Nivel 2 | Explora la cripta y encuentra la salida");
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        var required=new[]{Menu,First,Second};
        var settings=required.Where(p=>AssetDatabase.LoadAssetAtPath<SceneAsset>(p)!=null).Select(p=>new EditorBuildSettingsScene(p,true)).Concat(EditorBuildSettings.scenes.Where(s=>!required.Contains(s.path))).ToArray();
        EditorBuildSettings.scenes=settings;
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(First);
        Debug.Log("FINALIZADO: exterior mejorado, "+lamps+" faroles, "+count+" plantas adicionales y rutas configuradas. Probar ambos niveles.");
    }
    static Tilemap FindMap(string name) { var go=GameObject.Find(name); return go==null?null:go.GetComponent<Tilemap>(); }
    static void Remove(string name) { var go=GameObject.Find(name); if(go!=null) Object.DestroyImmediate(go); }
    static GameObject Prop(GameObject root,Vector3 pos,Sprite sprite,Material mat,int layer,int order,string name)
    {
        var go=new GameObject(name); go.transform.SetParent(root.transform); go.transform.position=pos;
        var sr=go.AddComponent<SpriteRenderer>(); sr.sprite=sprite; sr.sharedMaterial=mat; sr.sortingLayerID=layer; sr.sortingOrder=order; return go;
    }
    static void AddLight(GameObject go,Color color,float radius,float intensity)
    {
        var l=go.AddComponent<Light2D>(); l.lightType=Light2D.LightType.Point; l.color=color; l.intensity=intensity; l.pointLightInnerRadius=.5f; l.pointLightOuterRadius=radius; l.pointLightInnerAngle=360; l.pointLightOuterAngle=360;
        var so=new SerializedObject(l); var p=so.FindProperty("m_ApplyToSortingLayers");
        if(p!=null && p.isArray) {p.arraySize=SortingLayer.layers.Length; for(int i=0;i<p.arraySize;i++) p.GetArrayElementAtIndex(i).intValue=SortingLayer.layers[i].id; so.ApplyModifiedPropertiesWithoutUndo();}
    }
    static void Route(Tilemap ground,Tilemap wall,GameObject player,GameObject gate,string next,string objective)
    {
        var cell=ground.WorldToCell(gate.transform.position); var candidates=new List<Vector3>();
        for(int x=-3;x<=3;x++) for(int y=-3;y<=3;y++)
        {
            if(x==0&&y==0) continue;
            var c=cell+new Vector3Int(x,y,0); if(!ground.HasTile(c)||wall.HasTile(c)) continue;
            var pos=ground.GetCellCenterWorld(c); if(Vector2.Distance(pos,gate.transform.position)<.8f) continue; candidates.Add(pos);
        }
        if(candidates.Count==0) throw new System.Exception("No hay acceso libre junto a la puerta en "+ground.gameObject.scene.name);
        var target=candidates.OrderBy(p=>Vector2.Distance(p,gate.transform.position)+(p.y>=gate.transform.position.y?.35f:0f)).First();
        Remove("SH_Objetivo"); Remove("SH_Ruta_Final");
        var go=new GameObject("SH_Ruta_Final"); go.transform.position=target;
        var route=go.AddComponent<SHLevelRoute>(); route.player=player.transform; route.nextScene=next; route.objective=objective;
    }
}
