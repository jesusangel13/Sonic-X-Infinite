using System.IO;
using System.Linq;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class RadicalHighTrafficBuilder
{
    private const string Report = "Backups/RadicalHigh_20261014_before_repair";
    private const string Prefabs = "Assets/Source/Prefabs/HE1/Common/RadicalHigh";
    private const string Materials = "Assets/Source/Materials/Stages/RadicalHigh";
    static RadicalHighTrafficBuilder() { EditorApplication.delayCall += RequestedBuild; }
    private static void RequestedBuild()
    {
        if (File.Exists(Report + "/build-traffic.request"))
        { File.Delete(Report + "/build-traffic.request"); BuildCars(); }
        if (File.Exists(Report + "/build-helicopters.request"))
        { File.Delete(Report + "/build-helicopters.request"); BuildHelicopters(); }
    }
    private static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        Folder(Path.GetDirectoryName(path).Replace('\\','/'));
        AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'), Path.GetFileName(path));
    }
    private static Material Mat(string name, Color color, bool glow = false)
    {
        string path = Materials + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat) return mat;
        mat = new Material(Shader.Find("HDRP/Lit")) { name = name, enableInstancing = true };
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", name == "Glass" ? 0.65f : 0.4f);
        mat.SetFloat("_Smoothness", 0.7f);
        if (glow) { mat.SetColor("_EmissiveColor", color * 8); mat.SetColor("_EmissiveColorLDR", color); }
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }
    private static Transform Part(Transform parent, string name, PrimitiveType shape, Vector3 position, Vector3 scale, Material material, Vector3 euler = default)
    {
        var obj = GameObject.CreatePrimitive(shape);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.transform.localRotation = Quaternion.Euler(euler);
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj.transform;
    }
    private static void Target(GameObject root, Vector3 offset, float radius)
    {
        root.layer = LayerMask.NameToLayer("Breakable");
        root.AddComponent<RadicalHighDestructible>();
        var target = new GameObject("Homing Target");
        target.transform.SetParent(root.transform, false);
        target.transform.localPosition = offset;
        target.layer = LayerMask.NameToLayer("Homing");
        target.AddComponent<SphereCollider>().isTrigger = true;
        target.GetComponent<SphereCollider>().radius = radius;
        target.AddComponent<HomingTarget>().SetDistanceThreshold(0.8f);
    }
    private static GameObject Car(string kind, Color color)
    {
        string path = Prefabs + "/" + kind + ".prefab";
        var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (saved) return saved;
        var root = new GameObject("RH " + kind);
        var paint = Mat(kind + " Paint", color);
        var glass = Mat("Glass", new Color(0.035f,0.09f,0.16f));
        var tire = Mat("Tires", new Color(0.025f,0.028f,0.035f));
        var trim = Mat("Alloy", new Color(0.35f,0.42f,0.5f));
        bool truck = kind == "Delivery Truck", van = kind == "Van", sport = kind == "Sports Car";
        float length = truck ? 4.6f : 3.8f;
        Part(root.transform,"Body",PrimitiveType.Cube,new Vector3(0,.72f,0),new Vector3(1.85f,.65f,length),paint);
        Part(root.transform,"Cabin Glass",PrimitiveType.Cube,new Vector3(0,1.25f,truck ? 1.2f : 0),new Vector3(1.5f,van ? 1.2f : .65f,truck ? 1.3f : 1.85f),glass);
        Part(root.transform,"Roof",PrimitiveType.Cube,new Vector3(0,van ? 1.9f : 1.62f,truck ? 1.2f : 0),new Vector3(1.58f,.12f,truck ? 1.4f : 1.95f),paint);
        if (truck) Part(root.transform,"Cargo",PrimitiveType.Cube,new Vector3(0,1.5f,-.65f),new Vector3(2.05f,1.8f,2.7f),paint);
        foreach (int side in new[]{-1,1})
        {
            Part(root.transform,"Door Pillar",PrimitiveType.Cube,new Vector3(side*.77f,1.28f,0),new Vector3(.07f,.65f,.1f),paint);
            Part(root.transform,"Mirror",PrimitiveType.Cube,new Vector3(side*1.02f,1.2f,.7f),new Vector3(.25f,.15f,.28f),paint);
            foreach (int axle in new[]{-1,1})
            {
                Part(root.transform,"Wheel",PrimitiveType.Cylinder,new Vector3(side*.92f,.38f,axle*length*.31f),new Vector3(.72f,.15f,.72f),tire,new Vector3(0,0,90));
                Part(root.transform,"Rim",PrimitiveType.Cylinder,new Vector3(side*1.08f,.38f,axle*length*.31f),new Vector3(.44f,.015f,.44f),trim,new Vector3(0,0,90));
            }
            Part(root.transform,"Headlight",PrimitiveType.Cube,new Vector3(side*.62f,.8f,length*.505f),new Vector3(.42f,.18f,.06f),Mat("Headlights",new Color(.6f,.85f,1),true));
            Part(root.transform,"Tail Light",PrimitiveType.Cube,new Vector3(side*.62f,.8f,-length*.505f),new Vector3(.42f,.18f,.06f),Mat("Tail Lights",new Color(1,.025f,.015f),true));
        }
        if (kind == "Taxi") Part(root.transform,"Taxi Sign",PrimitiveType.Cube,new Vector3(0,1.83f,0),new Vector3(.8f,.3f,.3f),Mat("Taxi Sign",new Color(1,.7f,.1f),true));
        if (sport) Part(root.transform,"Spoiler",PrimitiveType.Cube,new Vector3(0,1.25f,-1.5f),new Vector3(1.95f,.12f,.4f),paint);
        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0,truck ? 1.2f : 1,0); box.size = new Vector3(1.9f,truck ? 2.4f : 1.7f,length);
        Target(root,new Vector3(0,1.2f,0),1.1f);
        saved = PrefabUtility.SaveAsPrefabAsset(root,path);
        Object.DestroyImmediate(root);
        return saved;
    }
    private static RadicalHighImpactPool Pool(Transform parent)
    {
        var root = new GameObject("Impact Pool (4 bursts)"); root.transform.SetParent(parent,false);
        var pool = root.AddComponent<RadicalHighImpactPool>();
        var effects = new ParticleSystem[4];
        var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        var mesh = sphere.GetComponent<MeshFilter>().sharedMesh; Object.DestroyImmediate(sphere);
        for (int i=0;i<effects.Length;i++)
        {
            var fx = new GameObject("Burst " + i); fx.transform.SetParent(root.transform,false);
            var ps = fx.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop=false; main.playOnAwake=false; main.duration=.8f; main.startLifetime=.65f;
            main.startSpeed=5; main.startSize=.25f; main.startColor=new Color(1,.45f,.07f); main.maxParticles=28;
            main.simulationSpace=ParticleSystemSimulationSpace.World; main.gravityModifier=.7f; main.stopAction=ParticleSystemStopAction.Disable;
            var emission=ps.emission; emission.rateOverTime=0; emission.SetBursts(new[]{new ParticleSystem.Burst(0,24)});
            var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Sphere; shape.radius=.4f;
            var size=ps.sizeOverLifetime; size.enabled=true; size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
            var renderer=ps.GetComponent<ParticleSystemRenderer>(); renderer.renderMode=ParticleSystemRenderMode.Mesh; renderer.mesh=mesh;
            renderer.sharedMaterial=Mat("Impact Glow",new Color(1,.3f,.02f),true); renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            fx.SetActive(false); effects[i]=ps;
        }
        pool.SetEffects(effects); return pool;
    }
    [MenuItem("Surge Engine/Radical Highway/Add initial traffic")]
    public static void BuildCars()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.name!="radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode || GameObject.Find("RadicalHigh Traffic")) return;
        Folder(Prefabs); Folder(Materials);
        EditorSceneManager.SaveScene(scene,Report+"/radicalHigh.before-traffic.unity",true);
        var cars=new[]{Car("City Car",new Color(.08f,.35f,.6f)),Car("Taxi",new Color(1,.65f,.03f)),Car("Van",new Color(.7f,.75f,.8f)),Car("Sports Car",new Color(.7f,.035f,.05f)),Car("Delivery Truck",new Color(.2f,.3f,.4f))};
        var root=new GameObject("RadicalHigh Traffic"); Undo.RegisterCreatedObjectUndo(root,"Add initial traffic");
        var pool=Pool(root.transform);
        Vector3 origin=GameObject.Find("Radical_Highway_Master").transform.position;
        for(int i=0;i<3;i++)
        {
            var car=(GameObject)PrefabUtility.InstantiatePrefab(cars[i==2?3:i]);
            car.transform.SetParent(root.transform,false);
            car.transform.SetPositionAndRotation(origin+new Vector3(165-i*40,45,100+(i%2==0?3:-3)),Quaternion.Euler(0,-90,0));
            car.GetComponent<RadicalHighDestructible>().SetImpactPool(pool);
            PrefabUtility.RecordPrefabInstancePropertyModifications(car.GetComponent<RadicalHighDestructible>());
        }
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Report+"/traffic-built.txt","Five vehicle prefabs; three placed on the existing entry bridge, alternating side lanes. Four reusable impact bursts.\n");
    }

    private static GameObject Helicopter(bool destructible)
    {
        string name=destructible?"Attack Helicopter":"Ambient Helicopter";
        string path=Prefabs+"/"+name+".prefab";
        var saved=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(saved) return saved;
        var root=new GameObject(name);
        var paint=Mat("Helicopter Paint",new Color(.12f,.18f,.25f));
        var glass=Mat("Glass",new Color(.035f,.09f,.16f));
        var metal=Mat("Alloy",new Color(.35f,.42f,.5f));
        Part(root.transform,"Fuselage",PrimitiveType.Capsule,Vector3.zero,new Vector3(1.7f,1.4f,1.7f),paint,new Vector3(90,0,0));
        Part(root.transform,"Cockpit",PrimitiveType.Sphere,new Vector3(0,.12f,1),new Vector3(1.55f,1.25f,1.65f),glass);
        Part(root.transform,"Tail Boom",PrimitiveType.Cube,new Vector3(0,.15f,-2.2f),new Vector3(.32f,.4f,2.8f),paint,new Vector3(-8,0,0));
        Part(root.transform,"Tail Fin",PrimitiveType.Cube,new Vector3(0,.8f,-3.3f),new Vector3(.15f,1.2f,.7f),paint,new Vector3(-15,0,0));
        foreach(int side in new[]{-1,1})
        {
            Part(root.transform,"Landing Skid",PrimitiveType.Cube,new Vector3(side*.85f,-1,0),new Vector3(.14f,.14f,3.2f),metal);
            Part(root.transform,"Skid Strut",PrimitiveType.Cube,new Vector3(side*.7f,-.65f,0),new Vector3(.12f,.7f,.12f),metal);
            Part(root.transform,"Navigation Light",PrimitiveType.Sphere,new Vector3(side*.85f,.2f,0),Vector3.one*.15f,
                Mat(side<0?"Port Red":"Starboard Green",side<0?Color.red:Color.green,true));
        }
        var main=new GameObject("Main Rotor").transform; main.SetParent(root.transform,false); main.localPosition=Vector3.up*1.25f;
        Part(main,"Rotor Hub",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.3f,.2f,.3f),metal);
        for(int i=0;i<4;i++) Part(main,"Rotor Blade",PrimitiveType.Cube,Quaternion.Euler(0,i*90,0)*new Vector3(0,.1f,1.8f),new Vector3(.22f,.06f,3.6f),paint,new Vector3(0,i*90,0));
        var tail=new GameObject("Tail Rotor").transform; tail.SetParent(root.transform,false); tail.localPosition=new Vector3(.3f,.65f,-3.3f);
        Part(tail,"Tail Blade A",PrimitiveType.Cube,Vector3.zero,new Vector3(.07f,1.4f,.12f),metal);
        Part(tail,"Tail Blade B",PrimitiveType.Cube,Vector3.zero,new Vector3(.07f,.12f,1.4f),metal);
        root.AddComponent<RadicalHighHelicopterMotion>().Configure(main,tail,destructible?2:15);
        var audio=root.AddComponent<AudioSource>();
        audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Models/Props/helicopter_military/Helicoptero  Efecto de sonido.mp3");
        audio.loop=true; audio.playOnAwake=true; audio.spatialBlend=1; audio.volume=.12f; audio.minDistance=8; audio.maxDistance=100; audio.rolloffMode=AudioRolloffMode.Logarithmic;
        if(destructible)
        {
            var box=root.AddComponent<BoxCollider>(); box.size=new Vector3(1.7f,1.7f,3.2f);
            var body=root.AddComponent<Rigidbody>(); body.isKinematic=true; body.useGravity=false; body.interpolation=RigidbodyInterpolation.Interpolate; body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            Target(root,Vector3.zero,1.4f);
        }
        saved=PrefabUtility.SaveAsPrefabAsset(root,path); Object.DestroyImmediate(root); return saved;
    }
    [MenuItem("Surge Engine/Radical Highway/Add helicopters")]
    public static void BuildHelicopters()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.name!="radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode || GameObject.Find("RadicalHigh Helicopters")) return;
        EditorSceneManager.SaveScene(scene,Report+"/radicalHigh.before-helicopters.unity",true);
        Folder(Prefabs); Folder(Materials);
        var root=new GameObject("RadicalHigh Helicopters"); Undo.RegisterCreatedObjectUndo(root,"Add helicopters");
        Vector3 origin=GameObject.Find("Radical_Highway_Master").transform.position;
        var pool=Object.FindAnyObjectByType<RadicalHighImpactPool>();
        var attack=(GameObject)PrefabUtility.InstantiatePrefab(Helicopter(true)); attack.transform.SetParent(root.transform,false);
        attack.transform.SetPositionAndRotation(origin+new Vector3(-35,50,80),Quaternion.Euler(0,-90,0));
        attack.GetComponent<RadicalHighDestructible>().SetImpactPool(pool); PrefabUtility.RecordPrefabInstancePropertyModifications(attack.GetComponent<RadicalHighDestructible>());
        for(int i=0;i<2;i++)
        {
            var ambient=(GameObject)PrefabUtility.InstantiatePrefab(Helicopter(false)); ambient.transform.SetParent(root.transform,false);
            ambient.transform.SetPositionAndRotation(origin+new Vector3(-120-i*150,140+i*30,-120-i*110),Quaternion.Euler(0,40+i*90,0));
        }
        foreach(var item in new[]{("Van",new Vector3(-25,45,81)),("Delivery Truck",new Vector3(-58,45,75))})
        {
            var car=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+item.Item1+".prefab"));
            car.transform.SetParent(GameObject.Find("RadicalHigh Traffic").transform,false);
            car.transform.SetPositionAndRotation(origin+item.Item2,Quaternion.Euler(0,-90,0));
            car.GetComponent<RadicalHighDestructible>().SetImpactPool(pool); PrefabUtility.RecordPrefabInstancePropertyModifications(car.GetComponent<RadicalHighDestructible>());
        }
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Report+"/helicopters-built.txt","One reachable destructible helicopter, two distant ambient helicopters; animated rotors, navigation emissions, spatial audio. Added van and delivery truck on opposite side lanes of existing S03.\n");
    }
}
