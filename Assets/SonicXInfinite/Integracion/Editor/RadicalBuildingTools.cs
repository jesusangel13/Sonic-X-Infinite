using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class RadicalBuildingTools
{
    const string Log="Logs/RadicalReplacement_20261124/";
    const string ScenePath="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    const string AssetsPath="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Animations/Buildings/";
    static RadicalBuildingTools(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Log+"buildings.request"))return;
        string command;try{command=File.ReadAllText(Log+"buildings.request").Trim();File.Delete(Log+"buildings.request");}catch(IOException){return;}
        try {if(command=="apply")Apply();if(command=="objects")Apply(true);if(command=="lights")FinishObjectMaterials();if(command=="focus")Focus();if(command=="all")ApplyAllCityBuildings();}catch(Exception e){File.WriteAllText(Log+"building_unity_error.txt",e.ToString());Debug.LogException(e);}
    }
    static void ApplyAllCityBuildings()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath||scene.isDirty)throw new Exception("Save the Act 1 integration scene and exit Play Mode first.");
        var world=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).First(t=>t.name.StartsWith("Shadow Generations w06a10"));
        var renderers=world.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name.Contains("w06_ds_bldg")&&!r.name.Contains("Mot_")).ToArray();
        if(renderers.Length==0)throw new Exception("No static city buildings found.");
        if(renderers.Any(r=>r.GetComponentsInChildren<Collider>().Length>0))throw new Exception("A building includes gameplay collision; inspect before moving it.");
        var reference=JObject.Parse(File.ReadAllText(AssetsPath+"CityAmbientMotion.json"));
        var component=world.GetComponent<RadicalCityBuildingMotion>();if(!component)component=world.gameObject.AddComponent<RadicalCityBuildingMotion>();
        component.amplitude=(float)reference["originalAmplitude"];component.duration=(float)reference["duration"];component.normalizedOriginalCurve=reference["samples"].Values<float>().ToArray();
        var oldEntries=component.targets.Where(t=>t.transform).ToDictionary(t=>t.transform);
        var bodies=renderers.Where(r=>!r.name.Contains("billboard")&&!r.name.Contains("_shadow")).ToArray();
        var targets=new List<RadicalCityBuildingMotion.Target>();var report=new List<object>();
        foreach(var renderer in renderers)
        {
            // Billboards follow the same upper/lower direction as their closest facade.
            var owner=renderer;
            if(renderer.name.Contains("billboard"))owner=bodies.OrderBy(r=>r.bounds.SqrDistance(renderer.bounds.center)).First();
            float direction=owner.bounds.center.y>=40 ? 1 : -1;
            var transform=renderer.transform;
            Vector3 rest=oldEntries.TryGetValue(transform,out var prior)?prior.restLocalPosition:transform.localPosition;
            var localDirection=transform.parent.InverseTransformDirection(Vector3.up)*direction;
            transform.gameObject.isStatic=false;
            float travel=Mathf.Clamp(owner.bounds.size.y*.08f,8,component.amplitude);
            targets.Add(new RadicalCityBuildingMotion.Target{transform=transform,restLocalPosition=rest,localDirection=localDirection,amplitudeScale=travel/component.amplitude});
            report.Add(new {renderer.name,upper=direction>0,billboard=renderer.name.Contains("billboard"),rest=rest.ToString("F3")});
        }
        component.targets=targets.ToArray();EditorUtility.SetDirty(component);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"all_city_buildings.json",JsonConvert.SerializeObject(new {scene=scene.path,adaptation=true,referenceClip=(string)reference["sourceClip"],referenceBone=(string)reference["sourceBone"],amplitude=component.amplitude,duration=component.duration,targets=report},Formatting.Indented));
        Selection.activeGameObject=world.gameObject;
    }
    static void Focus()
    {
        if(SceneManager.GetActiveScene().path!=ScenePath)throw new Exception("Act 1 integration scene required.");
        var group=UnityEngine.Object.FindAnyObjectByType<RadicalBuildingAnimation>();
        var building=group.buildings.First(b=>b.clip.name=="Mot_w06_ds_bldg_a_ins");
        var skin=building.animator.GetComponentInChildren<SkinnedMeshRenderer>();
        Selection.activeGameObject=building.animator.gameObject;
        if(SceneView.lastActiveSceneView){SceneView.lastActiveSceneView.orthographic=false;SceneView.lastActiveSceneView.LookAtDirect(skin.bounds.center,Quaternion.LookRotation(new Vector3(.4f,-.15f,1)),skin.bounds.extents.magnitude*.8f);}
    }
    static void FinishObjectMaterials()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath||scene.isDirty)throw new Exception("Save the integration scene first.");
        var group=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RadicalBuildingAnimation>(true)).First(g=>g.name=="Radical Highway — objetos animados");
        const string path="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Materials/Searchlight_HDRP_Adaptado.mat";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(Shader.Find("HDRP/Unlit"));AssetDatabase.CreateAsset(mat,path);}
        mat.SetColor("_UnlitColor",new Color(.65f,.75f,1f,.035f));
        mat.SetFloat("_SurfaceType",1);mat.SetFloat("_BlendMode",0);mat.SetFloat("_ZWrite",0);mat.SetFloat("_DoubleSidedEnable",1);
        UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(mat);EditorUtility.SetDirty(mat);
        int count=0;
        foreach(var skin in group.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var mats=skin.sharedMaterials;bool changed=false;
            for(int i=0;i<mats.Length;i++)if(mats[i]&&(mats[i].name.Contains("search_light01")||mats[i]==mat)){mats[i]=mat;changed=true;count++;}
            if(changed){skin.sharedMaterials=mats;EditorUtility.SetDirty(skin);}
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"object_material_adaptation.json",JsonConvert.SerializeObject(new{scene=scene.path,searchlightSlots=count,material=path,status="HDRP transparent approximation; native SearchLight shader is procedural and not included"},Formatting.Indented));
        var first=group.buildings.First(b=>b.clip.name=="Mot_w06_ds_airship_a_ins");
        Selection.activeGameObject=first.animator.gameObject;
        var skinBounds=first.animator.GetComponentInChildren<SkinnedMeshRenderer>().bounds;
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAtDirect(skinBounds.center,Quaternion.LookRotation(new Vector3(.3f,-.1f,1)),skinBounds.extents.magnitude*.9f);
    }
    static void Apply(bool objects=false)
    {
        string label=objects?"object":"building";
        string animationPath=objects?AssetsPath.Replace("/Buildings/","/Objects/"):AssetsPath;
        string groupName=objects?"Radical Highway — objetos animados":"Radical Highway — edificios animados";
        if(Application.dataPath.Replace('\\','/')!="D:/SurgeEngine-main/SurgeEngine-main/Assets")throw new Exception("Wrong project.");
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath)throw new Exception("Open the existing Act 1 integration scene first.");
        if(scene.isDirty&&!scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RadicalBuildingAnimation>(true)).Any())throw new Exception("Current scene has unsaved changes.");
        var exports=JArray.Parse(File.ReadAllText(Log+label+"_animation_exports.json"));
        var validated=JArray.Parse(File.ReadAllText(Log+label+"_fbx_validation.json"));
        var models=new Dictionary<string,GameObject>();var clips=new Dictionary<string,AnimationClip>();
        foreach(var entry in exports)
        {
            string name=(string)entry["name"];
            var proof=validated.FirstOrDefault(v=>(string)v["name"]==name);
            if((string)entry["status"]!="EXPORTED_NOT_YET_UNITY_TESTED"||proof==null||(string)proof["status"]!="REIMPORTED")throw new Exception("Unvalidated building export: "+name);
            string path=animationPath+name+".fbx";var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=true;importer.optimizeGameObjects=false;
            importer.importCameras=false;importer.importLights=false;importer.animationCompression=ModelImporterAnimationCompression.Off;
            var takes=importer.defaultClipAnimations;if(takes.Length!=1)throw new Exception("Expected one native clip: "+name);
            takes[0].name=name;takes[0].loopTime=true;takes[0].loopPose=false;
            importer.clipAnimations=takes;importer.SaveAndReimport();
            models[name]=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            clips[name]=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__preview__"));
            if(Mathf.Abs(clips[name].length-(float)entry["duration"])>.04f)throw new Exception("Duration mismatch: "+name);
        }
        var roots=scene.GetRootGameObjects();
        var world=roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).First(t=>t.name.StartsWith("Shadow Generations w06a10"));
        var statics=world.GetComponentsInChildren<MeshRenderer>(true).ToDictionary(r=>r.name);
        var instances=JArray.Parse(File.ReadAllText(Log+label+"_instances.json"));
        foreach(var entry in instances)if(!statics.ContainsKey((string)entry["staticName"])||!models.ContainsKey((string)entry["model"]))throw new Exception("Unmatched native building instance: "+entry);
        var materialList=statics.Values.SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct().ToArray();
        var materialByName=materialList.GroupBy(m=>System.Text.RegularExpressions.Regex.Replace(m.name,@"\.\d{3}$","")).ToDictionary(g=>g.Key,g=>g.First());
        var materialManifest=JObject.Parse(File.ReadAllText("Assets/SonicXInfinite/Integracion/Informes/RadicalHighway_exportacion.json"))["materials"];
        foreach(var source in materialManifest)
        {
            string key=System.Text.RegularExpressions.Regex.Replace((string)source["name"],@"\.\d{3}$","");
            if(materialByName.ContainsKey(key))continue;
            var alias=materialManifest.FirstOrDefault(m=>(string)m["baseColor"]==(string)source["baseColor"]&&(string)m["normal"]==(string)source["normal"]&&materialByName.ContainsKey(System.Text.RegularExpressions.Regex.Replace((string)m["name"],@"\.\d{3}$","")));
            if(alias!=null)materialByName[key]=materialByName[System.Text.RegularExpressions.Regex.Replace((string)alias["name"],@"\.\d{3}$","")];
        }
        var group=world.parent.Find(groupName);
        if(!group){var g=new GameObject(groupName);g.transform.SetParent(world.parent,false);group=g.transform;}
        var player=group.GetComponent<RadicalBuildingAnimation>();if(!player)player=group.gameObject.AddComponent<RadicalBuildingAnimation>();
        var entries=new List<RadicalBuildingAnimation.Building>();var report=new List<object>();
        Matrix4x4 basis=Matrix4x4.zero;basis.m00=-1;basis.m12=1;basis.m21=-1;basis.m33=1;
        foreach(var entry in instances)
        {
            string oldName=(string)entry["staticName"],modelName=(string)entry["model"];var old=statics[oldName];
            var placement=group.Find(oldName);
            if(!placement){var g=new GameObject(oldName);g.transform.SetParent(group,false);placement=g.transform;}
            Matrix4x4 native=Matrix4x4.zero;
            for(int r=0;r<4;r++)for(int c=0;c<4;c++)native[r,c]=(float)entry["matrix"][r][c];
            Matrix4x4 converted=basis*native*basis.inverse;
            placement.localPosition=converted.GetColumn(3);placement.localRotation=converted.rotation;placement.localScale=converted.lossyScale;
            GameObject instance=placement.childCount>0?placement.GetChild(0).gameObject:(GameObject)PrefabUtility.InstantiatePrefab(models[modelName],scene);
            if(instance.transform.parent!=placement)instance.transform.SetParent(placement,false);
            var animator=instance.GetComponent<Animator>();if(!animator)animator=instance.AddComponent<Animator>();
            animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
            foreach(var skin in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var materials=skin.sharedMaterials;
                for(int slot=0;slot<materials.Length;slot++)
                {
                    string key=materials[slot]?System.Text.RegularExpressions.Regex.Replace(materials[slot].name,@"\.\d{3}$",""):"";
                    if(!materialByName.TryGetValue(key,out var replacement))throw new Exception("Missing existing building material: "+key);
                    materials[slot]=replacement;
                }
                skin.sharedMaterials=materials;skin.updateWhenOffscreen=false;
            }
            clips[modelName].SampleAnimation(instance,0);
            old.enabled=false;
            entries.Add(new RadicalBuildingAnimation.Building{animator=animator,clip=clips[modelName]});
            var skinBounds=instance.GetComponentsInChildren<SkinnedMeshRenderer>(true).First().bounds;
            report.Add(new {oldName,modelName,oldCenter=old.bounds.center.ToString("F3"),animatedCenter=skinBounds.center.ToString("F3"),position=placement.position.ToString("F3"),skinSize=skinBounds.size.ToString("F3")});
        }
        player.buildings=entries.ToArray();EditorUtility.SetDirty(player);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+label+"_unity_integration.json",JsonConvert.SerializeObject(new {scene=scene.path,clips=clips.Select(c=>new {name=c.Key,length=c.Value.length,fps=c.Value.frameRate}),instances=report},Formatting.Indented));
        Selection.activeGameObject=group.gameObject;
    }
}
