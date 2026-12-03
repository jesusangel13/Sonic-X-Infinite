using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class RadicalHighEncounterBuilder
{
    private const string Reports=RadicalHighExpansionBuilder.Reports;
    private const string Prefabs=RadicalHighExpansionBuilder.Prefabs;
    private const string Props=RadicalHighExpansionBuilder.Props;
    private const string Audio="Assets/Source/Scenes/Stages/radical highway/";
    static RadicalHighEncounterBuilder(){EditorApplication.delayCall+=Requested;}
    private static void Requested()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(Reports+"/encounters.request")){File.Delete(Reports+"/encounters.request");Build();}
        if(File.Exists(Reports+"/polish.request")){File.Delete(Reports+"/polish.request");Polish();}
        if(File.Exists(Reports+"/lod.request")){File.Delete(Reports+"/lod.request");AddDistanceLODs();}
        if(File.Exists(Reports+"/final-polish.request")){File.Delete(Reports+"/final-polish.request");FinalPolish();}
        if(File.Exists(Reports+"/blimp-fit.request"))
        {
            File.Delete(Reports+"/blimp-fit.request");var blimp=GameObject.Find("SPEED Blimp");Object.DestroyImmediate(blimp.transform.GetChild(0).gameObject);
            Vector3 p=blimp.transform.position;Quaternion rotation=blimp.transform.rotation;blimp.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            Visual(blimp,Props+"got_ring_blimp/dirigible.fbx",38);blimp.transform.SetPositionAndRotation(p,rotation);
            EditorSceneManager.MarkSceneDirty(blimp.scene);EditorSceneManager.SaveScene(blimp.scene);
            File.WriteAllText(Reports+"/blimp-fit.txt",RadicalHighExpansionBuilder.BoundsOf(blimp).ToString());
        }
        if(File.Exists(Reports+"/inspect-encounters.request"))
        {
            File.Delete(Reports+"/inspect-encounters.request");
            var text=new System.Text.StringBuilder();
            foreach(var name in new[]{"RadicalHigh Traffic","RadicalHigh Helicopters","RadicalHigh Encounters"})
            {
                var root=GameObject.Find(name);if(!root)continue;
                foreach(Transform child in root.transform)text.AppendLine(name+"/"+child.name+" "+RadicalHighExpansionBuilder.BoundsOf(child.gameObject));
            }
            File.WriteAllText(Reports+"/encounter-bounds.txt",text.ToString());
        }
    }
    private static void FinalPolish()
    {
        // The measured runtime batch offered no useful frame-time gain; keep normal player batching.
        var root=GameObject.Find("RadicalHigh Encounters");
        var models=Directory.GetFiles(RadicalHighExpansionBuilder.Skyline,"Tower_*.fbx").Concat(new[]{"Assets/Source/Scenes/Stages/Radical_Highway_Blender_4.2/Radical_Highway_Master.fbx"});
        foreach(string source in models){var importer=(ModelImporter)AssetImporter.GetAtPath(source.Replace('\\','/'));importer.isReadable=false;importer.SaveAndReimport();}
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Materials/Stages/RadicalHigh/Rain Drops.mat");
        var texture=new Texture2D(16,64,TextureFormat.RGBA32,false);
        for(int y=0;y<64;y++)for(int x=0;x<16;x++)
        {
            float a=Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(x-7.5f)/7.5f),2)*Mathf.Sin(Mathf.PI*y/63);
            texture.SetPixel(x,y,new Color(1,1,1,a));
        }
        texture.Apply();string path="Assets/Source/Materials/Stages/RadicalHigh/Rain Drop.png";File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);
        material.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path));material.SetFloat("_SurfaceType",1);material.SetFloat("_BlendMode",0);material.SetFloat("_Smoothness",0);material.SetFloat("_DoubleSidedEnable",1);material.SetColor("_BaseColor",new Color(.28f,.42f,.6f,.25f));material.SetColor("_EmissiveColor",Color.black);HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);
        var rain=Object.FindAnyObjectByType<RadicalHighStorm>().rain;var main=rain.main;main.startSize=.014f;var renderer=rain.GetComponent<ParticleSystemRenderer>();renderer.lengthScale=1;renderer.velocityScale=.012f;
        string scenePath=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        if(!EditorBuildSettings.scenes.Any(s=>s.path==scenePath))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(scenePath,true)}).ToArray();
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(root.scene);EditorSceneManager.SaveScene(root.scene);File.WriteAllText(Reports+"/final-polish.txt","Runtime batching removed after measurement; importer readable flags restored. Rain uses tapered transparent droplets. Radical Highway included in build settings for restart support.");
    }
    private static void AddDistanceLODs()
    {
        var sources=new[]{Props+"2019_nissan_gt-r_r35_varis_kamikaze_r_supersonic/","Assets/Source/Models/Props/2012_lexus_lfa_-_patrol/","Assets/Source/Models/Props/helicopter_military/",Props+"su-30mk2_with_kh-59m/"};
        foreach(var folder in sources)
        {
            string path=folder+"DistanceLOD.fbx";var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var importer=AssetImporter.GetAtPath(path) as ModelImporter;
            var materials=Directory.GetFiles(folder,"*_HDRP.mat").Select(p=>AssetDatabase.LoadAssetAtPath<Material>(p.Replace('\\','/'))).ToArray();
            string Key(string s)=>System.Text.RegularExpressions.Regex.Replace(s.ToLowerInvariant(),"[^a-z0-9]","");
            foreach(var material in model.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())
            {
                var replacement=materials.FirstOrDefault(m=>Key(m.name)==Key(material.name));
                if(replacement)importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),material.name),replacement);
            }
            importer.importCameras=false;importer.importLights=false;importer.importAnimation=false;importer.SaveAndReimport();
        }
        foreach(string file in Directory.GetFiles(Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")||p.Contains("Military")))
        {
            string path=file.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                string source=root.name.Contains("Nissan")?sources[0]:root.name.Contains("Lexus")?sources[1]:sources[2];
                float length=root.name.Contains("Military")?13:5.2f;
                var high=root.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
                var low=Visual(root,source+"DistanceLOD.fbx",length);low.name="Distance LOD";Combine(low,root.name.Replace(' ','_')+"_Distance");
                var lowRenderers=low.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
                foreach(var renderer in lowRenderers)renderer.shadowCastingMode=ShadowCastingMode.Off;
                var lod=root.GetComponent<LODGroup>();if(!lod)lod=root.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(root.name.Contains("Military")?.14f:.09f,high),new LOD(.012f,lowRenderers)});lod.RecalculateBounds();
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        var jet=GameObject.Find("Su-30 Arcade Flyover");Vector3 position=jet.transform.position;Quaternion rotation=jet.transform.rotation;jet.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
        var highJet=jet.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();var lowJet=Visual(jet,sources[3]+"DistanceLOD.fbx",22);Combine(lowJet,"Su30_Distance");var lowJetRenderers=lowJet.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
        foreach(var renderer in jet.GetComponentsInChildren<Renderer>())renderer.shadowCastingMode=ShadowCastingMode.Off;
        var jetLOD=jet.AddComponent<LODGroup>();jetLOD.SetLODs(new[]{new LOD(.18f,highJet),new LOD(.012f,lowJetRenderers)});jetLOD.RecalculateBounds();jet.transform.SetPositionAndRotation(position,rotation);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(jet.scene);EditorSceneManager.SaveScene(jet.scene);File.WriteAllText(Reports+"/lod-applied.txt","Original detail preserved nearby. Derived low-poly geometry used at distance, with distant shadows removed. Nissan 213k->50k, Lexus 91k->23k, helicopter 228k->54k, jet 576k->69k triangles.");
    }
    private static void Polish()
    {
        foreach(string path in Directory.GetFiles(Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")||p.Contains("Military")))
        {
            string assetPath=path.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(assetPath);
            try
            {
                foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    var modelRoot=PrefabUtility.GetOutermostPrefabInstanceRoot(filter.gameObject);
                    if(modelRoot&&modelRoot!=root)PrefabUtility.UnpackPrefabInstance(modelRoot,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
                }
                foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
                    if(AssetDatabase.GetAssetPath(filter.sharedMesh).EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)&&!filter.name.Contains("AH1WRot"))filter.GetComponent<MeshRenderer>().enabled=false;
                if(root.name.Contains("Military"))
                {
                    var main=root.transform.Find("Main Rotor");var tail=new GameObject("Tail Rotor").transform;tail.SetParent(root.transform,false);
                    foreach(var filter in root.GetComponentsInChildren<MeshFilter>().Where(f=>f.name.Contains("AH1WRot")))
                    {
                        var pivot=filter.name.Contains("RotA")?main:tail;
                        pivot.position=RadicalHighExpansionBuilder.BoundsOf(filter.gameObject).center;filter.transform.SetParent(pivot,true);
                    }
                    if(root.TryGetComponent<RadicalHighAirEncounter>(out var air)){air.mainRotor=main;air.tailRotor=tail;}
                    if(root.TryGetComponent<RadicalHighHelicopterMotion>(out var ambient))ambient.Configure(main,tail,15);
                }
                PrefabUtility.SaveAsPrefabAsset(root,assetPath);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        var asphalt=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Materials/Stages/RadicalHigh/City_Asfalto.mat");
        asphalt.SetFloat("_Smoothness",.6f);asphalt.SetFloat("_Metallic",0);asphalt.SetColor("_BaseColor",new Color(.055f,.065f,.085f));HDMaterial.ValidateMaterial(asphalt);EditorUtility.SetDirty(asphalt);
        AssetDatabase.SaveAssets();var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Reports+"/polish-complete.txt","Authoring copies unpacked; original imported files intact. Original renderers suppressed in combined visual prefabs. Main/tail rotor pivots repaired. Wet asphalt visibility adjusted.");
    }
    private static GameObject Visual(GameObject parent,string path,float length)
    {
        var fit=new GameObject("Visual");fit.transform.SetParent(parent.transform,false);
        var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        PrefabUtility.UnpackPrefabInstance(instance,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        int skinIndex=0;
        foreach(var skin in instance.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            string meshPath=Props+Path.GetFileNameWithoutExtension(path)+"_Static_"+skinIndex+++".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(!mesh){mesh=new Mesh{name=skin.name+"_Static",indexFormat=IndexFormat.UInt32};skin.BakeMesh(mesh);AssetDatabase.CreateAsset(mesh,meshPath);}
            var owner=skin.gameObject;var materials=skin.sharedMaterials;Object.DestroyImmediate(skin);
            owner.AddComponent<MeshFilter>().sharedMesh=mesh;owner.AddComponent<MeshRenderer>().sharedMaterials=materials;
        }
        instance.transform.SetParent(fit.transform,false);
        var bounds=RadicalHighExpansionBuilder.BoundsOf(instance);
        float scale=length/Mathf.Max(bounds.size.x,bounds.size.z);fit.transform.localScale=Vector3.one*scale;
        bounds=RadicalHighExpansionBuilder.BoundsOf(instance);instance.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        return fit;
    }
    private static void Combine(GameObject visual,string name)
    {
        string path=Props+name+"_Combined.asset";var filters=visual.GetComponentsInChildren<MeshFilter>();
        var groups=new Dictionary<Material,List<CombineInstance>>();
        foreach(var filter in filters)
        {
            if(filter.name.Contains("AH1WRot"))continue;
            var renderer=filter.GetComponent<MeshRenderer>();if(!renderer)continue;
            for(int s=0;s<filter.sharedMesh.subMeshCount;s++)
            {
                var material=renderer.sharedMaterials[Mathf.Min(s,renderer.sharedMaterials.Length-1)];if(!material)continue;
                if(!groups.ContainsKey(material))groups[material]=new();
                groups[material].Add(new CombineInstance{mesh=filter.sharedMesh,subMeshIndex=s,transform=visual.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix});
            }
            renderer.enabled=false;
        }
        int index=0;
        foreach(var group in groups)
        {
            var mesh=new Mesh{name=name+"_"+index,indexFormat=IndexFormat.UInt32};mesh.CombineMeshes(group.Value.ToArray(),true,true);mesh.RecalculateBounds();
            if(index++==0)AssetDatabase.CreateAsset(mesh,path);else AssetDatabase.AddObjectToAsset(mesh,path);
            var part=new GameObject(group.Key.name);part.transform.SetParent(visual.transform,false);part.AddComponent<MeshFilter>().sharedMesh=mesh;part.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
        }
    }
    private static Material Glow(string name,Color color)
    {
        string path="Assets/Source/Materials/Stages/RadicalHigh/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material)return material;
        material=new Material(Shader.Find("HDRP/Lit")){name=name,enableInstancing=true};material.SetColor("_BaseColor",color);material.SetColor("_EmissiveColor",color*3);HDMaterial.ValidateMaterial(material);AssetDatabase.CreateAsset(material,path);return material;
    }
    private static GameObject Shape(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 size,Material material)
    {
        var obj=GameObject.CreatePrimitive(type);obj.name=name;obj.transform.SetParent(parent,false);obj.transform.localPosition=position;obj.transform.localScale=size;
        Object.DestroyImmediate(obj.GetComponent<Collider>());obj.GetComponent<Renderer>().sharedMaterial=material;return obj;
    }
    private static AudioSource Sound(GameObject owner,string path,float volume,bool loop)
    {
        var audio=owner.AddComponent<AudioSource>();audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);audio.volume=volume;audio.loop=loop;audio.spatialBlend=1;audio.minDistance=8;audio.maxDistance=150;audio.rolloffMode=AudioRolloffMode.Logarithmic;audio.playOnAwake=loop;return audio;
    }
    private static Light Lamp(Transform parent,string name,Vector3 position,Color color)
    {
        var obj=new GameObject(name);obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
        var light=obj.AddComponent<Light>();light.type=LightType.Point;light.color=color;light.range=8;light.intensity=35;light.shadows=LightShadows.None;obj.AddComponent<HDAdditionalLightData>();return light;
    }
    private static void Damage(GameObject owner,Vector3 size)
    {
        owner.layer=LayerMask.NameToLayer("Breakable");var collider=owner.AddComponent<BoxCollider>();collider.size=size;collider.center=Vector3.up*size.y*.5f;
        owner.AddComponent<RadicalHighDestructible>();
        var target=new GameObject("Homing Target");target.layer=LayerMask.NameToLayer("Homing");target.transform.SetParent(owner.transform,false);target.transform.localPosition=collider.center;
        target.AddComponent<HomingTarget>();var trigger=target.AddComponent<SphereCollider>();trigger.radius=.8f;trigger.isTrigger=true;
        var body=owner.AddComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
    }
    private static GameObject Car(bool police)
    {
        string name=police?"Lexus Police Pursuit":"Nissan GT-R Traffic";
        var owner=new GameObject(name);
        var visual=Visual(owner,police?"Assets/Source/Models/Props/2012_lexus_lfa_-_patrol/police2 1.fbx":Props+"2019_nissan_gt-r_r35_varis_kamikaze_r_supersonic/nissang.fbx",5.2f);
        Combine(visual,name.Replace(' ','_'));
        Damage(owner,new Vector3(2.1f,1.5f,5));
        var agent=owner.AddComponent<RadicalHighTrafficAgent>();agent.police=police;agent.visual=visual.transform;
        Sound(owner,Audio+"Vehicle Engine.wav",.1f,true);
        foreach(int side in new[]{-1,1})
        {
            Shape(owner.transform,"Headlight",PrimitiveType.Cube,new Vector3(side*.72f,.55f,2.42f),new Vector3(.3f,.12f,.08f),Glow("Headlamp",new Color(.7f,.85f,1)));
            Shape(owner.transform,"Taillight",PrimitiveType.Cube,new Vector3(side*.72f,.55f,-2.42f),new Vector3(.32f,.12f,.08f),Glow("Rear Lamp",Color.red));
        }
        if(police)
        {
            agent.redLight=Lamp(owner.transform,"Police Red",new Vector3(-.4f,1.6f,0),Color.red);
            agent.blueLight=Lamp(owner.transform,"Police Blue",new Vector3(.4f,1.6f,0),Color.blue);
            agent.siren=Sound(owner,"Assets/Source/Models/Props/2012_lexus_lfa_-_patrol/Efecto de sonido sirena policia.mp3",.16f,true);
            var smoke=new GameObject("Drift Smoke");smoke.transform.SetParent(owner.transform,false);smoke.transform.localPosition=new Vector3(0,.2f,-1.8f);
            agent.tireSmoke=smoke.AddComponent<ParticleSystem>();var main=agent.tireSmoke.main;main.startLifetime=.55f;main.startSpeed=.5f;main.startSize=.35f;main.maxParticles=24;main.startColor=new Color(.3f,.35f,.4f,.25f);
            var emission=agent.tireSmoke.emission;emission.rateOverTime=18;emission.enabled=false;smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial=Glow("Skid Mist",new Color(.2f,.25f,.3f));
        }
        var lod=owner.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.015f,owner.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray())});lod.RecalculateBounds();
        var prefab=PrefabUtility.SaveAsPrefabAsset(owner,Prefabs+name+".prefab");Object.DestroyImmediate(owner);return prefab;
    }
    private static GameObject Hazard()
    {
        var owner=new GameObject("Arcade Air Hazard");var hazard=owner.AddComponent<RadicalHighArcadeHazard>();
        hazard.warning=Shape(owner.transform,"Impact Warning",PrimitiveType.Cylinder,Vector3.zero,new Vector3(4,.04f,4),Glow("Danger Magenta",new Color(1,.025f,.17f))).transform;
        hazard.projectile=Shape(owner.transform,"Arcade Orb",PrimitiveType.Sphere,Vector3.up*10,Vector3.one*.4f,Glow("Arcade Energy",new Color(1,.45f,.04f))).transform;
        hazard.warningAudio=Sound(owner,Audio+"Arcade Warning.wav",.18f,false);
        var prefab=PrefabUtility.SaveAsPrefabAsset(owner,Prefabs+"Arcade Air Hazard.prefab");Object.DestroyImmediate(owner);return prefab;
    }
    private static void Roads(RadicalHighRoadNetwork network)
    {
        var map=GameObject.Find("Radical_Highway_Master");var sectors=new List<RadicalHighRoadNetwork.Sector>();
        foreach(var filter in map.GetComponentsInChildren<MeshFilter>().Where(f=>System.Text.RegularExpressions.Regex.IsMatch(f.name,@"^S\d+[a-z]?_.+_Asfalto$")&&!f.name.Contains("Loop")))
        {
            var vertices=filter.sharedMesh.vertices;var uv=filter.sharedMesh.uv;var normals=filter.sharedMesh.normals;
            var rows=new SortedDictionary<float,List<Vector3>>();
            for(int i=0;i<vertices.Length;i++)
            {
                if(Vector3.Dot(filter.transform.TransformDirection(normals[i]),Vector3.up)<.4f)continue;
                float key=Mathf.Round(uv[i].y*10000)/10000;
                if(!rows.ContainsKey(key))rows[key]=new();rows[key].Add(filter.transform.TransformPoint(vertices[i]));
            }
            var points=rows.Values.Select(v=>v.Distinct().Aggregate(Vector3.zero,(a,b)=>a+b)/v.Distinct().Count()).ToArray();
            if(points.Length<2)continue;
            sectors.Add(new RadicalHighRoadNetwork.Sector{name=filter.name,points=points});
        }
        network.sectors=sectors.ToArray();File.WriteAllText(Reports+"/road-sectors.txt",string.Join("\n",sectors.Select(s=>s.name+" samples="+s.points.Length+" start="+s.points[0]+" end="+s.points[s.points.Length-1])));
    }
    [MenuItem("Surge Engine/Radical Highway/Expansion/Build encounters and storm")]
    public static void Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.name!="radicalHigh"||GameObject.Find("RadicalHigh Encounters"))return;
        EditorSceneManager.SaveScene(scene,Reports+"/radicalHigh.before-encounters.unity",true);
        var root=new GameObject("RadicalHigh Encounters");Undo.RegisterCreatedObjectUndo(root,"Integrate supplied encounters");
        var network=root.AddComponent<RadicalHighRoadNetwork>();Roads(network);
        var director=root.AddComponent<RadicalHighEncounterDirector>();director.roads=network;director.impacts=Object.FindAnyObjectByType<RadicalHighImpactPool>();
        foreach(var effect in director.impacts.GetComponentsInChildren<ParticleSystem>(true))Sound(effect.gameObject,Audio+"Arcade Impact.wav",.2f,false);
        director.policePrefab=Car(true).GetComponent<RadicalHighTrafficAgent>();director.civilPrefab=Car(false).GetComponent<RadicalHighTrafficAgent>();director.hazardPrefab=Hazard().GetComponent<RadicalHighArcadeHazard>();
        var traffic=GameObject.Find("RadicalHigh Traffic");int index=0;
        foreach(var old in traffic.GetComponentsInChildren<RadicalHighDestructible>().ToArray())
        {
            var replacement=(GameObject)PrefabUtility.InstantiatePrefab(index++%3==0?director.policePrefab.gameObject:director.civilPrefab.gameObject);
            replacement.transform.SetParent(traffic.transform,false);replacement.transform.SetPositionAndRotation(old.transform.position,old.transform.rotation);
            replacement.GetComponent<RadicalHighTrafficAgent>().enabled=false;replacement.GetComponent<RadicalHighDestructible>().SetImpactPool(director.impacts);
            PrefabUtility.RecordPrefabInstancePropertyModifications(replacement.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(replacement.GetComponent<RadicalHighTrafficAgent>());PrefabUtility.RecordPrefabInstancePropertyModifications(replacement.GetComponent<RadicalHighDestructible>());
            Object.DestroyImmediate(old.gameObject);
        }
        var buildingTop=GameObject.Find("RadicalHigh Supplied City").GetComponentsInChildren<BoxCollider>().Max(c=>c.bounds.max.y);
        var origin=GameObject.Find("Radical_Highway_Master").transform.position;
        var blimp=new GameObject("SPEED Blimp");blimp.transform.SetParent(root.transform,false);Visual(blimp,Props+"got_ring_blimp/dirigible.fbx",38);blimp.AddComponent<RadicalHighBlimp>();blimp.transform.position=origin+new Vector3(0,buildingTop+30,0);
        var oldHelis=GameObject.Find("RadicalHigh Helicopters");
        foreach(var old in oldHelis.GetComponentsInChildren<RadicalHighHelicopterMotion>().ToArray())
        {
            var replacement=new GameObject(old.name.Contains("Attack")?"Military Homing Helicopter":"Military Ambient Helicopter");
            if(!old.name.Contains("Attack"))replacement.name+=" "+index++;
            var visual=Visual(replacement,"Assets/Source/Models/Props/helicopter_military/military.fbx",13);Combine(visual,replacement.name.Replace(' ','_'));
            var rotors=visual.GetComponentsInChildren<MeshFilter>().Where(f=>f.name.Contains("AH1WRot")).ToArray();
            var rotor=new GameObject("Main Rotor").transform;rotor.SetParent(replacement.transform,false);
            if(rotors.Length>0){rotor.position=RadicalHighExpansionBuilder.BoundsOf(rotors.First().gameObject).center;foreach(var part in rotors)part.transform.SetParent(rotor,true);}
            Sound(replacement,"Assets/Source/Models/Props/helicopter_military/Helicoptero  Efecto de sonido.mp3",.15f,true);
            Lamp(replacement.transform,"Navigation Red",new Vector3(-1,1,0),Color.red);Lamp(replacement.transform,"Navigation Green",new Vector3(1,1,0),Color.green);
            if(old.name.Contains("Attack"))
            {
                Damage(replacement,new Vector3(3,2,7));replacement.GetComponent<RadicalHighDestructible>().SetImpactPool(director.impacts);
                var air=replacement.AddComponent<RadicalHighAirEncounter>();air.director=director;air.mainRotor=rotor;
            }
            else replacement.AddComponent<RadicalHighHelicopterMotion>().Configure(rotor,null,15);
            var prefab=PrefabUtility.SaveAsPrefabAsset(replacement,Prefabs+replacement.name+".prefab");Object.DestroyImmediate(replacement);
            replacement=(GameObject)PrefabUtility.InstantiatePrefab(prefab);replacement.transform.SetParent(oldHelis.transform,false);replacement.transform.SetPositionAndRotation(old.transform.position,old.transform.rotation);
            if(replacement.TryGetComponent<RadicalHighAirEncounter>(out var encounter)){encounter.director=director;PrefabUtility.RecordPrefabInstancePropertyModifications(encounter);}
            if(replacement.TryGetComponent<RadicalHighDestructible>(out var damage)){damage.SetImpactPool(director.impacts);PrefabUtility.RecordPrefabInstancePropertyModifications(damage);}
            PrefabUtility.RecordPrefabInstancePropertyModifications(replacement.transform);Object.DestroyImmediate(old.gameObject);
        }
        var jet=new GameObject("Su-30 Arcade Flyover");jet.transform.SetParent(root.transform,false);var jetVisual=Visual(jet,Props+"su-30mk2_with_kh-59m/Caza1.fbx",22);Combine(jetVisual,"Su30");
        var jetAI=jet.AddComponent<RadicalHighAirEncounter>();jetAI.director=director;jetAI.jet=true;jetAI.safeAltitude=buildingTop+70;jetAI.engine=Sound(jet,Audio+"Jet Pass.wav",.15f,true);jet.transform.position=origin+new Vector3(100,jetAI.safeAltitude,120);
        Storm(root);
        var asphalt=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Materials/Stages/RadicalHigh/City_Asfalto.mat");
        if(asphalt){asphalt.SetFloat("_Smoothness",.72f);asphalt.SetFloat("_Metallic",.12f);asphalt.SetColor("_BaseColor",new Color(.025f,.035f,.055f));HDMaterial.ValidateMaterial(asphalt);EditorUtility.SetDirty(asphalt);}
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Reports+"/encounters-built.txt","Supplied Nissan and Lexus prefabs; original generic instances replaced. Three police and two civilian slots, four warned arcade hazards, military helicopter models, Su-30 flyover, SPEED blimp, local rain and configurable lightning. Existing roads, cameras and music retained.\n");
    }
    private static void Storm(GameObject parent)
    {
        var root=new GameObject("Local Storm");root.transform.SetParent(parent.transform,false);var storm=root.AddComponent<RadicalHighStorm>();
        var rain=new GameObject("Rain");rain.transform.SetParent(root.transform,false);rain.transform.localPosition=Vector3.up*14;storm.rain=rain.AddComponent<ParticleSystem>();
        var main=storm.rain.main;main.startLifetime=.65f;main.startSpeed=35;main.startSize=.025f;main.maxParticles=900;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startColor=new Color(.35f,.55f,.8f,.45f);
        var shape=storm.rain.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(32,2,32);shape.rotation=new Vector3(90,0,0);
        var renderer=rain.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=3;renderer.velocityScale=.04f;renderer.sharedMaterial=Glow("Rain Drops",new Color(.12f,.2f,.3f));renderer.shadowCastingMode=ShadowCastingMode.Off;
        var splash=new GameObject("Ground Splashes");splash.transform.SetParent(root.transform,false);storm.splashes=splash.AddComponent<ParticleSystem>();
        main=storm.splashes.main;main.startLifetime=.18f;main.startSpeed=1.2f;main.startSize=.07f;main.maxParticles=80;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=1;
        var emission=storm.splashes.emission;emission.rateOverTime=0;splash.GetComponent<ParticleSystemRenderer>().sharedMaterial=renderer.sharedMaterial;
        var flash=new GameObject("Storm Flash");flash.transform.SetParent(root.transform,false);storm.lightning=flash.AddComponent<Light>();storm.lightning.type=LightType.Directional;storm.lightning.color=new Color(.55f,.65f,1);storm.lightning.intensity=0;storm.lightning.shadows=LightShadows.None;flash.AddComponent<HDAdditionalLightData>();
        var audio=Sound(root,Audio+"Rain Ambience.wav",.12f,true);audio.spatialBlend=0;storm.thunder=Sound(root,Audio+"Distant Thunder.wav",.2f,false);storm.thunder.spatialBlend=0;
    }
}
