using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using SonicXInfinite.Wyvern;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class WyvernOriginalSceneTools
{
    const string Root="Assets/SonicXInfinite/Bosses/Wyvern/Cinematics/",Log="Logs/WyvernScenes_20261201/";
    static WyvernOriginalSceneTools(){EditorApplication.update+=Tick;}
    static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;if(File.Exists(Log+"inspect.request")&&!EditorApplication.isPlayingOrWillChangePlaymode){File.Delete(Log+"inspect.request");try{Inspect();}catch(Exception e){File.WriteAllText(Log+"error.txt",e.ToString());Debug.LogException(e);}}}
    public static AnimationClip Clip(string path)=>AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__"));
    public static GameObject Actor(string path,Transform parent){var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent);foreach(var a in go.GetComponentsInChildren<Animator>(true))a.enabled=false;foreach(var a in go.GetComponentsInChildren<Animation>(true))a.enabled=false;foreach(var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))r.updateWhenOffscreen=true;return go;}
    public static GameObject BindingTarget(GameObject model,AnimationClip clip){var bindings=AnimationUtility.GetCurveBindings(clip).Where(x=>x.type==typeof(Transform)).ToArray();return model.GetComponentsInChildren<Transform>(true).Select(t=>new{t,score=bindings.Count(c=>c.path==""||t.Find(c.path))}).OrderByDescending(x=>x.score).First().t.gameObject;}
    static void Import(){foreach(string path in Directory.GetFiles(Root,"*.fbx",SearchOption.AllDirectories)){var p=path.Replace('\\','/');var mi=(ModelImporter)AssetImporter.GetAtPath(p);if(mi==null)continue;if(mi.animationType!=ModelImporterAnimationType.Legacy||mi.importCameras!=p.Contains("/Cameras/")){mi.animationType=ModelImporterAnimationType.Legacy;mi.importAnimation=true;mi.importCameras=p.Contains("/Cameras/");mi.optimizeGameObjects=false;mi.animationCompression=ModelImporterAnimationCompression.Off;mi.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;mi.SaveAndReimport();}}}
    public static void Inspect()
    {
        AssetDatabase.Refresh();Import();var root=new GameObject("Validación temporal de escena nativa");var report=new List<string>();
        try{
            var boss=Actor(WyvernArenaBuilder.Root+"Models/Wyvern_Completo.fbx",root.transform);var bodyClip=Clip(Root+"AnimationsMatched/Wyvern_bo2140.fbx");var target=BindingTarget(boss,bodyClip);var cameras=Actor(Root+"Cameras/bo2140_Cameras.fbx",root.transform);var cameraClip=Clip(Root+"Cameras/bo2140_Cameras.fbx");report.Add("Matched model bind rig. Body "+bodyClip.length+"s, target="+target.name+" / camera clip="+cameraClip.length);report.Add("Body bindings="+AnimationUtility.GetCurveBindings(bodyClip).Length+" camera bindings="+AnimationUtility.GetCurveBindings(cameraClip).Length);
            foreach(var camera in cameras.GetComponentsInChildren<Camera>(true))camera.enabled=false;
            var skin=boss.GetComponentInChildren<SkinnedMeshRenderer>();var baked=new Mesh();
            foreach(float time in new[]{.5f,2f,4.7f,5.2f,7f,10f,12.5f,14f,18f}){bodyClip.SampleAnimation(target,time);cameraClip.SampleAnimation(cameras,time);skin.BakeMesh(baked);var cam=cameras.GetComponentsInChildren<Camera>(true)[Mathf.Clamp(time<1.333f?0:time<4.5f?1:time<5?2:time<6?3:time<9?4:time<12?5:time<13.5f?6:time<16?7:8,0,8)];int visible=0,total=0;foreach(var v in baked.vertices.Where((v,i)=>i%20==0)){var p=cam.WorldToViewportPoint(skin.transform.TransformPoint(v));if(p.z>cam.nearClipPlane&&p.x>=0&&p.x<=1&&p.y>=0&&p.y<=1)visible++;total++;}report.Add("t="+time+" cam="+cam.name+" FOV="+cam.fieldOfView+" visible="+visible+"/"+total+" camPos="+cam.transform.position+" mesh="+skin.bounds);}
            Object.DestroyImmediate(baked);File.WriteAllLines(Log+"native_alignment.txt",report);
        }finally{Object.DestroyImmediate(root);}
    }
}
