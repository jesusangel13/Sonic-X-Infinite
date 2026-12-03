using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Newtonsoft.Json.Linq;

// Commands are opt-in and restricted to this project's Radical Highway integration.
[InitializeOnLoad]
public static class RadicalReplacementTools
{
    const string Output = "Logs/RadicalReplacement_20261124/";
    const string Stage = "Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    const string Model = "Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighwayAct1/RadicalHighwayAct1_Evaluado.fbx";
    static RadicalReplacementTools() { EditorApplication.update += Tick; }
    static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Output + "inspect.request")) return;
        string command;
        try { command = File.ReadAllText(Output + "inspect.request").Trim(); File.Delete(Output + "inspect.request"); } catch (IOException) { return; }
        try
        {
            if (Path.GetFullPath(Application.dataPath).Replace('\\','/') != "D:/SurgeEngine-main/SurgeEngine-main/Assets") throw new Exception("Unexpected project.");
            if (command == "audit") Audit();
            if (command == "integrate") Integrate();
            if (command == "prepare") PreparePreview();
            if (command == "open") { if(SceneManager.GetActiveScene().isDirty) throw new Exception("Current scene has unsaved changes."); EditorSceneManager.OpenScene(Stage); }
        }
        catch (Exception e) { File.WriteAllText(Output + "error.txt", e.ToString()); Debug.LogException(e); }
    }
    static void PreparePreview()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!=Stage)throw new Exception("Only the Act 1 integration scene can be prepared.");
        var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        var world=all.First(t=>t.name.StartsWith("Shadow Generations w06a10"));
        int quarantined=0,occluders=0;
        foreach(var renderer in world.GetComponentsInChildren<MeshRenderer>(true))
        {
            if(renderer.name.Contains("Mot_w06_ds_airship") && renderer.bounds.size.magnitude>1000){renderer.enabled=false;quarantined++;}
            // Original engine culling meshes are data, not visible white scenery.
            if(renderer.name.Contains("_occluder")){renderer.enabled=false;occluders++;}
        }
        // Reuse this level's existing nighttime volume, without editing the shared profile.
        var original=EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/radicalHigh.unity",OpenSceneMode.Additive);
        try
        {
            var source=original.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Volume>(true)).FirstOrDefault(v=>v.isGlobal && v.sharedProfile);
            var destination=all.SelectMany(t=>t.GetComponents<Volume>()).FirstOrDefault(v=>v.isGlobal);
            if(source && destination){destination.sharedProfile=source.sharedProfile;destination.weight=1;EditorUtility.SetDirty(destination);}
            var sun=original.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Light>(true)).FirstOrDefault(l=>l.type==LightType.Directional);
            var target=all.SelectMany(t=>t.GetComponents<Light>()).FirstOrDefault(l=>l.type==LightType.Directional);
            if(sun && target){target.color=sun.color;target.intensity=sun.intensity;target.transform.rotation=sun.transform.rotation;}
        }
        finally {EditorSceneManager.CloseScene(original,true);SceneManager.SetActiveScene(scene);}
        var bridge=world.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name.Contains("bridgeroad_b_ins")).OrderBy(r=>r.bounds.center.sqrMagnitude).First();
        var start=bridge.bounds.center;
        var colliders=all.SelectMany(t=>t.GetComponents<MeshCollider>()).ToArray();
        var ray=new Ray(start+Vector3.up*20,Vector3.down);
        var hits=colliders.Select(c=>{bool found=c.Raycast(ray,out var h,60);return(found,h);}).Where(x=>x.found && x.h.normal.y>.7f).OrderBy(x=>x.h.distance).ToArray();
        if(hits.Length==0)throw new Exception("No verified road surface at the selected bridge.");
        var spawn=all.First(t=>t.GetComponent<SurgeEngine.Source.Code.Gameplay.CommonObjects.CharacterSpawn>());
        spawn.position=hits[0].h.point+Vector3.up*.65f;spawn.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.forward,hits[0].h.normal),hits[0].h.normal);
        EditorUtility.SetDirty(spawn);
        Selection.activeGameObject=bridge.gameObject;
        if(SceneView.lastActiveSceneView){SceneView.lastActiveSceneView.orthographic=false;SceneView.lastActiveSceneView.LookAtDirect(start,Quaternion.LookRotation(new Vector3(0,-.25f,1)),35);}
        File.WriteAllText(Output+"preview.json",JsonConvert.SerializeObject(new {scene=scene.path,spawn=spawn.position.ToString("F3"),surface=hits[0].h.collider.name,normal=hits[0].h.normal.ToString("F3"),hiddenCullingDataMeshes=occluders,temporarilyHiddenInvalidAirships=quarantined,lightingProfile=all.SelectMany(t=>t.GetComponents<Volume>()).Where(v=>v.isGlobal&&v.sharedProfile).Select(v=>AssetDatabase.GetAssetPath(v.sharedProfile))},Formatting.Indented));
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    static void Integrate()
    {
        var current=SceneManager.GetActiveScene();
        if(current.isDirty && current.path!=Stage) throw new Exception("Current scene has unsaved changes.");
        var scene=current.path==Stage ? current : EditorSceneManager.OpenScene(Stage);
        var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        // The prepared scene already contains the FBX. Never instantiate a second city.
        var world=all.FirstOrDefault(t=>t.name.StartsWith("Shadow Generations w06a10")) ?? all.FirstOrDefault(t=>t.name=="RadicalHighwayAct1_Evaluado");
        if(!world) throw new Exception("Prepared Radical Highway world missing.");
        var geometry=world.parent;
        var existing=all.FirstOrDefault(t=>t.name=="w06a10 — colisiones de carretera");
        if(!existing)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Colliders/w06a10_colisiones.fbx");
            if(!asset) throw new Exception("Native collision FBX not imported yet.");
            var go=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);go.name="w06a10 — colisiones de carretera";go.transform.SetParent(geometry,false);existing=go.transform;
        }
        // Surge's ground-query mask includes Default, not the layer named Collision.
        // Keep the controller configuration unchanged and put terrain on its expected layer.
        var collisionLayer=LayerMask.NameToLayer("Default");
        foreach(var mf in existing.GetComponentsInChildren<MeshFilter>(true))
        {
            if(!mf.sharedMesh || mf.sharedMesh.vertexCount<3) continue;
            var c=mf.GetComponent<MeshCollider>();if(!c)c=mf.gameObject.AddComponent<MeshCollider>();c.sharedMesh=mf.sharedMesh;c.convex=false;
            if(collisionLayer>=0) mf.gameObject.layer=collisionLayer;
            var renderer=mf.GetComponent<MeshRenderer>();if(renderer) renderer.enabled=false;
        }
        // Reuse the materials/textures already imported, keeping their GUIDs.
        const string root="Assets/SonicXInfinite/Integracion/";
        var manifest=JObject.Parse(File.ReadAllText(root+"Informes/RadicalHighway_exportacion.json"));
        var lookup=new System.Collections.Generic.Dictionary<string,Material>();
        var canonical=new System.Collections.Generic.Dictionary<string,Material>();
        foreach(var entry in manifest["materials"])
        {
            string name=(string)entry["name"],basePath=(string)entry["baseColor"],normalPath=(string)entry["normal"];
            string key=(basePath??name)+"|"+normalPath;
            if(!canonical.TryGetValue(key,out var material))
            {
                string safe=string.Concat(name.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));
                material=AssetDatabase.LoadAssetAtPath<Material>(root+"Materiales/RadicalHighwayAct1/"+safe+".mat");
                if(!material) continue;
                material.SetColor("_BaseColor",Color.white);material.SetFloat("_Metallic",0);material.SetFloat("_Smoothness",.28f);
                if(!string.IsNullOrEmpty(basePath)) material.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(root+basePath));
                if(!string.IsNullOrEmpty(normalPath))
                {
                    var importer=AssetImporter.GetAtPath(root+normalPath) as TextureImporter;
                    if(importer && importer.textureType!=TextureImporterType.NormalMap){importer.textureType=TextureImporterType.NormalMap;importer.SaveAndReimport();}
                    material.SetTexture("_NormalMap",AssetDatabase.LoadAssetAtPath<Texture2D>(root+normalPath));material.EnableKeyword("_NORMALMAP_TANGENT_SPACE");
                }
                if(!string.IsNullOrEmpty(basePath))
                {
                    string emission=basePath.Replace("_abd.png","_ems.png");
                    if(emission!=basePath && File.Exists(root+emission))
                    {
                        material.SetTexture("_EmissiveColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(root+emission));
                        material.SetColor("_EmissiveColor",Color.white*.8f);material.SetColor("_EmissiveColorLDR",Color.white);material.SetFloat("_UseEmissiveIntensity",0);material.EnableKeyword("_EMISSIVE_COLOR_MAP");
                    }
                }
                HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);canonical[key]=material;
            }
            lookup[name]=material;
        }
        foreach(var renderer in world.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>m&&lookup.TryGetValue(m.name,out var replacement)?replacement:m).ToArray();
        }
        Physics.SyncTransforms();
        File.WriteAllText(Output+"integration.json",JsonConvert.SerializeObject(new {
            scene=scene.path, renderers=world.GetComponentsInChildren<MeshRenderer>(true).Length,
            colliders=existing.GetComponentsInChildren<MeshCollider>(true).Length, sharedMaterials=canonical.Count,
            worldPosition=world.position.ToString("F3"),worldScale=world.lossyScale.ToString("F3"),
            collisionBounds=existing.GetComponentsInChildren<MeshCollider>(true).Select(c=>new {c.name,center=c.bounds.center.ToString("F3"),size=c.bounds.size.ToString("F3")})
        },Formatting.Indented));
        Selection.activeGameObject=world.gameObject;
        if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.FrameSelected();
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    static string PathOf(Transform t) { return t.parent ? PathOf(t.parent) + "/" + t.name : t.name; }
    static object SceneData(Scene scene)
    {
        var roots = scene.GetRootGameObjects();
        var transforms = roots.SelectMany(x => x.GetComponentsInChildren<Transform>(true)).ToArray();
        return new {
            scene = scene.path, dirty = scene.isDirty,
            roots = roots.Select(x => new { x.name, x.activeSelf, position = x.transform.position.ToString("F3"), renderers=x.GetComponentsInChildren<Renderer>(true).Length, colliders=x.GetComponentsInChildren<Collider>(true).Length }),
            behaviours = transforms.SelectMany(x => x.GetComponents<MonoBehaviour>()).Where(x => x).Select(x => new { path=PathOf(x.transform), type=x.GetType().FullName, x.enabled }),
            landmarks = transforms.Where(x => x.name.IndexOf("spawn",StringComparison.OrdinalIgnoreCase)>=0 || x.name.IndexOf("checkpoint",StringComparison.OrdinalIgnoreCase)>=0 || x.name.IndexOf("goal",StringComparison.OrdinalIgnoreCase)>=0).Select(x=>new { path=PathOf(x), position=x.position.ToString("F3"), forward=x.forward.ToString("F3") }),
            cameras=transforms.SelectMany(x=>x.GetComponents<Camera>()).Select(x=>new {path=PathOf(x.transform), x.enabled, x.fieldOfView}),
            meshes=transforms.SelectMany(x=>x.GetComponents<MeshRenderer>()).GroupBy(x=>x.transform.parent ? x.transform.parent.name : x.name).Select(g=>new {group=g.Key,count=g.Count()})
        };
    }
    static void Audit()
    {
        Directory.CreateDirectory(Output);
        var active=SceneManager.GetActiveScene();
        File.WriteAllText(Output+"active_scene.json", JsonConvert.SerializeObject(SceneData(active), Formatting.Indented));
        Scene staged=SceneManager.GetSceneByPath(Stage); bool opened=!staged.isLoaded;
        if(opened) staged=EditorSceneManager.OpenScene(Stage, OpenSceneMode.Additive);
        try { File.WriteAllText(Output+"staged_scene.json", JsonConvert.SerializeObject(SceneData(staged), Formatting.Indented)); }
        finally { if(opened) EditorSceneManager.CloseScene(staged,true); SceneManager.SetActiveScene(active); }
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        if(!model) throw new Exception("Prepared FBX missing.");
        var renderers=model.GetComponentsInChildren<MeshRenderer>(true);
        File.WriteAllText(Output+"model.json",JsonConvert.SerializeObject(new {
            model=Model, clips=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Select(x=>new {x.name,x.length,x.frameRate}),
            meshes=renderers.Select(x=>new {path=PathOf(x.transform), position=x.transform.position.ToString("F3"), localScale=x.transform.localScale.ToString("F3"), boundsCenter=x.bounds.center.ToString("F3"), boundsSize=x.bounds.size.ToString("F3"), vertices=x.GetComponent<MeshFilter>()?.sharedMesh?.vertexCount,materials=x.sharedMaterials.Select(m=>m ? m.name : "MISSING")})
        },Formatting.Indented));
    }
}
