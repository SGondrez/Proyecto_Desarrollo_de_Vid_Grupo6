using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class P4CombatVisualBuilder
{
    const string Root = "Assets/P4_CombateVisual";
    const float FPS = 10f;

    [MenuItem("Tools/Persona 4/Generar recursos y escena de prueba")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Root + "/Demo/P4_CombateVisual.unity") != null)
        { Debug.Log("P4: los recursos ya existen. Abre la escena Demo/P4_CombateVisual."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (var dir in new[]{"Animations","Animators","Prefabs","Demo"}) Directory.CreateDirectory(Root + "/" + dir);
        AssetDatabase.Refresh();
        foreach (string file in Directory.GetFiles(Root + "/Sprites", "*.png", SearchOption.AllDirectories))
        {
            string path = file.Replace('\\','/');
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(.5f, path.Contains("/Clary/") ? 16f/96f : path.Contains("/Enemigo/") ? 11f/64f : .5f);
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        var enemy = Controller("Enemy");
        var ei = State(enemy,"Idle",Clip("Enemigo","Idle",true));
        State(enemy,"Walk",Clip("Enemigo","Walk",true));
        Return(State(enemy,"Attack",Clip("Enemigo","Attack",false)),ei);
        State(enemy,"Death",Clip("Enemigo","Death",false));
        var enemyPrefab = Prefab("EnemyVisual", enemy, First("Enemigo","Idle"));
        var player = Controller("ClaryAttack");
        foreach (var dir in new[]{"South","North","East","West"})
        {
            var idle = State(player,"Idle_"+dir,Clip("Clary","Idle_"+dir,true));
            Return(State(player,"Attack_"+dir,Clip("Clary","Attack_"+dir,false)),idle);
        }
        var playerPrefab = Prefab("ClaryAttackVisual",player,First("Clary","Idle_South"));
        var runes = new GameObject[3];
        int index=0;
        foreach (var rune in new[]{"Fuerza","Curacion","Velocidad"})
        {
            var c = Controller("Rune_"+rune);
            State(c,"Activate",Clip("Runas",rune,false));
            runes[index++]=Prefab("Rune_"+rune,c,First("Runas",rune));
        }
        AssetDatabase.SaveAssets();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Main Camera");camera.tag="MainCamera";
        var cam=camera.AddComponent<Camera>(); cam.orthographic=true; cam.orthographicSize=3;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.08f,.07f,.13f);camera.transform.position=new Vector3(0,0,-10);
        var p=(GameObject)PrefabUtility.InstantiatePrefab(playerPrefab,scene);p.transform.position=new Vector3(-1.7f,-.7f,0);
        var e=(GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab,scene);e.transform.position=new Vector3(1.7f,-.7f,0);
        var demo=new GameObject("Controles de prueba").AddComponent<P4CombatVisualDemo>();demo.clary=p.GetComponent<Animator>();demo.enemy=e.GetComponent<Animator>();demo.runePrefabs=runes;
        EditorSceneManager.SaveScene(scene,Root+"/Demo/P4_CombateVisual.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("P4: recursos generados. Play para probar ataques y runas.");
    }
    static Sprite[] Frames(string group,string name) => Directory.GetFiles(Root+"/Sprites/"+group+"/"+name,"*.png").OrderBy(x=>x).Select(x=>AssetDatabase.LoadAssetAtPath<Sprite>(x.Replace('\\','/'))).ToArray();
    static Sprite First(string group,string name)=>Frames(group,name)[0];
    static AnimationClip Clip(string group,string name,bool loop)
    {
        var frames=Frames(group,name);
        var clip=new AnimationClip{frameRate=FPS,name=group+"_"+name};
        var keys=new ObjectReferenceKeyframe[frames.Length+1];
        for(int i=0;i<frames.Length;i++) keys[i]=new ObjectReferenceKeyframe{time=i/FPS,value=frames[i]};
        keys[frames.Length]=new ObjectReferenceKeyframe{time=frames.Length/FPS,value=loop?frames[0]:frames[frames.Length-1]};
        AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
        var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,settings);
        AssetDatabase.CreateAsset(clip,Root+"/Animations/"+clip.name+".anim");return clip;
    }
    static AnimatorController Controller(string name)=>AnimatorController.CreateAnimatorControllerAtPath(Root+"/Animators/"+name+".controller");
    static AnimatorState State(AnimatorController c,string name,AnimationClip clip)
    {var s=c.layers[0].stateMachine.AddState(name);s.motion=clip;return s;}
    static void Return(AnimatorState from,AnimatorState to)
    {var t=from.AddTransition(to);t.hasExitTime=true;t.exitTime=1f;t.duration=0;t.hasFixedDuration=true;}
    static GameObject Prefab(string name,AnimatorController controller,Sprite first)
    {
        var go=new GameObject(name);var sr=go.AddComponent<SpriteRenderer>();sr.sprite=first;
        // Use the existing SpriteRenderer material; rune renders above actors.
        sr.sortingOrder=name.StartsWith("Rune_")?10:1;
        var a=go.AddComponent<Animator>();a.runtimeAnimatorController=controller;
        var p=PrefabUtility.SaveAsPrefabAsset(go,Root+"/Prefabs/"+name+".prefab");Object.DestroyImmediate(go);return p;
    }
}
