using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.Enemy.AeroCannon;
using SurgeEngine.Source.Code.Core.StateMachine.Components;

[InitializeOnLoad]
public static class RadicalGameplayPassTools
{
    const string Log="Logs/RadicalGameplay_20261130/";
    const string Root="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/";
    static RadicalGameplayPassTools(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&File.Exists(Log+"focus.request")){File.Delete(Log+"focus.request");var target=GameObject.Find("Gancho del pilar 1");if(target)Selection.activeGameObject=target;if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(-4.4f,-15.75f,494.45f),Quaternion.Euler(20,-30,0),22);File.WriteAllText(Log+"visual_assets.json",JsonConvert.SerializeObject(UnityEngine.Object.FindObjectsByType<AeroCannon>().Where(e=>e.name.StartsWith("GUN Hunter")).Select(e=>new{e.name,position=e.transform.position.ToString("F3"),materials=e.GetComponentsInChildren<Renderer>().Where(r=>r.enabled&&r is SkinnedMeshRenderer).SelectMany(r=>r.sharedMaterials).Select(m=>new{m.name,shader=m.shader.name,texture=m.HasProperty("_BaseColorMap")&&m.GetTexture("_BaseColorMap")?m.GetTexture("_BaseColorMap").name:"none"})}),Formatting.Indented));return;}
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&File.Exists(Log+"landing.request")){File.Delete(Log+"landing.request");var ring=GameObject.Find("Radical Highway — recorrido y objetos").GetComponentsInChildren<RadicalNativeDashRing>().OrderBy(r=>r.name).Last();var data=new SerializedObject(ring);data.FindProperty("speed").floatValue=8;data.FindProperty("keepVelocityDistance").floatValue=0;data.ApplyModifiedPropertiesWithoutUndo();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());return;}
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&File.Exists(Log+"audit.request")){File.Delete(Log+"audit.request");File.WriteAllText(Log+"surfaces.json",JsonConvert.SerializeObject(new{pivot=SceneView.lastActiveSceneView?SceneView.lastActiveSceneView.pivot.ToString():"none",meshes=UnityEngine.Object.FindObjectsByType<MeshRenderer>().Where(r=>r.enabled&&r.bounds.center.z>380&&r.bounds.center.z<700&&Mathf.Abs(r.bounds.center.x)<85&&r.bounds.center.y>-60&&r.bounds.center.y<120).Select(r=>new{r.name,center=r.bounds.center.ToString("F3"),size=r.bounds.size.ToString("F3"),materials=r.sharedMaterials.Select(m=>m?m.name:"")})},Formatting.Indented));return;}
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Log+"setup.request"))return;
        File.Delete(Log+"setup.request");try{Setup();}catch(Exception e){File.WriteAllText(Log+"setup_error.txt",e.ToString());Debug.LogException(e);}
    }
    static Vector3 V(JToken a)=>new Vector3((float)a[0],(float)a[1],(float)a[2]);
    static Vector3 P(JToken a){var p=V(a);p.x=-p.x;return p;}
    static bool Ground(Collider[] roads,Vector3 above,out RaycastHit result,float distance=40)
    {
        result=default;bool found=false;
        foreach(var road in roads)if(road.Raycast(new Ray(above,Vector3.down),out var hit,distance)&&hit.normal.y>.3f&&(!found||hit.distance<result.distance)){found=true;result=hit;}
        return found;
    }
    static void Setup()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/radicalHigh.unity"||scene.isDirty)throw new Exception("Save the main Radical Highway scene first.");
        var roots=scene.GetRootGameObjects();var all=roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        var roadRoot=all.Single(t=>t&&t.name=="w06a10 — colisiones de carretera");var roads=roadRoot.GetComponentsInChildren<Collider>();
        var group=roots.FirstOrDefault(g=>g.name=="Radical Highway — recorrido y objetos");if(!group)group=new GameObject("Radical Highway — recorrido y objetos");
        var sweep=group.GetComponent<RadicalStompGroundSweep>();if(!sweep)sweep=group.AddComponent<RadicalStompGroundSweep>();sweep.roads=roads;
        var anim=group.GetComponent<RadicalArrowUvAnimation>();if(!anim)anim=group.AddComponent<RadicalArrowUvAnimation>();
        anim.targets=UnityEngine.Object.FindObjectsByType<Renderer>().Where(r=>r.sharedMaterials.Any(m=>m&&m.name.Contains("arrow_a_sy1"))).ToArray();
        foreach(var material in anim.targets.SelectMany(r=>r.sharedMaterials).Where(m=>m&&m.name.Contains("arrow_a_sy1_Neon")).Distinct())
        {material.SetColor("_EmissiveColor",Color.white*65);material.SetFloat("_EmissiveExposureWeight",.15f);EditorUtility.SetDirty(material);}
        Physics.SyncTransforms();
        var rows=JArray.Parse(File.ReadAllText(Log+"parameters.json"));
        // Bridge the actual gap to the native upper-route anchor, keeping each target within Sonic's 20m homing range.
        var nativeRing=rows.First(r=>(string)r["type"]=="DashRing"&&(float)r["position"][2]>180&&(float)r["position"][2]<190);
        var upper=all.Single(t=>t&&t.name=="RH1_00349_w06a10_s15_course00").GetComponent<Renderer>().bounds;
        var end=all.Single(t=>t&&t.name=="RH1_00635_w06a10_s15_place_near@w06_ds_roadend_a_20m_ins__0001").GetComponent<Renderer>().bounds;
        bool landingGround=Ground(roads,new Vector3(upper.center.x,upper.max.y+8,upper.max.z-6),out var floor,20);
        if(!landingGround)throw new Exception("Upper bridge platform has no supported road.");
        // Sonic-compatible ascent around the outside edge; it never homes through the deck underside.
        float side=upper.max.x+4,front=upper.max.z+4;
        var points=new List<Vector3>{new Vector3(upper.max.x-1,Mathf.Lerp(end.max.y,upper.max.y,.35f),upper.max.z+6),new Vector3(upper.max.x+10,upper.max.y-1,upper.max.z-1),new Vector3(upper.center.x+5,upper.max.y+6,upper.max.z-2),floor.point+Vector3.up*2};
        foreach(var stale in group.transform.Cast<Transform>().Where(t=>t.name.StartsWith("Enlace Homing ")).ToArray())UnityEngine.Object.DestroyImmediate(stale.gameObject);
        var ringPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/DashRing.prefab");
        for(int i=0;i<points.Count;i++)
        {
            string name="Enlace Homing "+i;var old=group.transform.Find(name);if(old)UnityEngine.Object.DestroyImmediate(old.gameObject);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(ringPrefab,scene);go.name=name;go.transform.SetParent(group.transform,false);
            Vector3 direction=i+1<points.Count?(points[i+1]-points[i]).normalized:Vector3.down;
            go.transform.SetPositionAndRotation(points[i],Quaternion.LookRotation(-direction,Mathf.Abs(direction.y)>.95f?Vector3.forward:Vector3.up));
            var originalRing=go.GetComponent<DashRing>();string ringData=EditorJsonUtility.ToJson(originalRing);UnityEngine.Object.DestroyImmediate(originalRing);var ring=go.AddComponent<RadicalNativeDashRing>();EditorJsonUtility.FromJsonOverwrite(ringData,ring);var so=new SerializedObject(ring);so.FindProperty("speed").floatValue=i==points.Count-1?8:(float)nativeRing["parameters"]["Speed"];so.FindProperty("keepVelocityDistance").floatValue=i==points.Count-1?0:4;so.FindProperty("outOfControl").floatValue=.1f;so.ApplyModifiedPropertiesWithoutUndo();
            var targetGo=new GameObject("Objetivo Homing");targetGo.transform.SetParent(go.transform,false);int layer=LayerMask.NameToLayer("Homing");targetGo.layer=layer<0?10:layer;
            targetGo.AddComponent<SphereCollider>().isTrigger=true;var target=targetGo.AddComponent<HomingTarget>();target.SetDistanceThreshold(.8f);
            go.AddComponent<RadicalHomingDashRing>().target=target;
        }
        var boxPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/ObjectPhysics/WoodBox.prefab");int boxes=0;
        foreach(var pos in new[]{new Vector3(-5,50,151),new Vector3(5,50,151),new Vector3(5,50,154)})
        {
            string name="Caja del acceso "+boxes++;if(group.transform.Find(name))continue;
            if(!Ground(roads,pos,out var hit,20))continue;
            var box=(GameObject)PrefabUtility.InstantiatePrefab(boxPrefab,scene);box.name=name;box.transform.SetParent(group.transform,false);box.transform.position=hit.point;
            var colliders=box.GetComponentsInChildren<Collider>().Where(c=>!c.isTrigger).ToArray();if(colliders.Length>0){Physics.SyncTransforms();float bottom=colliders.Min(c=>c.bounds.min.y);box.transform.position+=Vector3.up*(hit.point.y-bottom+.02f);}
        }
        BuildPillarRoute(group.transform,roads,all,boxPrefab,scene);
        int enemies=BuildGunHunters(group.transform,rows,scene);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"setup.json",JsonConvert.SerializeObject(new{scene=scene.path,roads=roads.Length,arrowRenderers=anim.targets.Length,homingPoints=points.Select(p=>p.ToString("F3")),landingGround,boxes,enemies,enemyAI="Existing Surge AeroCannon AI and projectiles with original GunHunter model/idle/shot clips; an adaptation, not original GunHunter gameplay code."},Formatting.Indented));
    }
    static void BuildPillarRoute(Transform group,Collider[] roads,Transform[] all,GameObject boxPrefab,Scene scene)
    {
        var lower=all.Single(t=>t&&t.name=="RH1_00362_w06a10_s15_course14").GetComponent<Renderer>().bounds;
        var upper=all.Single(t=>t&&t.name=="RH1_00363_w06a10_s15_course15").GetComponent<Renderer>().bounds;
        if(!Ground(roads,upper.center+Vector3.up*12,out var landing,30))throw new Exception("No supported landing on the pictured pillar platform.");
        if(!Ground(roads,new Vector3(0,lower.max.y+8,lower.min.z+5),out var takeoff,30))throw new Exception("No supported takeoff on pillar platform.");
        var points=new[]{new Vector3(-4,takeoff.point.y+6.5f,upper.min.z-1.5f),new Vector3(upper.min.x+2,upper.max.y+1,upper.min.z-4),new Vector3(upper.center.x,upper.max.y+3,upper.min.z+6),landing.point+Vector3.up*2};
        var template=group.Find("Enlace Homing 0").gameObject;
        foreach(var old in group.Cast<Transform>().Where(t=>t.name.StartsWith("Gancho del pilar ")).ToArray())UnityEngine.Object.DestroyImmediate(old.gameObject);
        for(int i=0;i<points.Length;i++)
        {
            var go=UnityEngine.Object.Instantiate(template,group);go.name="Gancho del pilar "+i;
            var direction=i+1<points.Length?(points[i+1]-points[i]).normalized:Vector3.down;
            go.transform.SetPositionAndRotation(points[i],Quaternion.LookRotation(-direction,Mathf.Abs(direction.y)>.95f?Vector3.forward:Vector3.up));
            var settings=new SerializedObject(go.GetComponent<RadicalNativeDashRing>());settings.FindProperty("speed").floatValue=i==points.Length-1?8:45;settings.FindProperty("keepVelocityDistance").floatValue=i==points.Length-1?0:4;settings.ApplyModifiedPropertiesWithoutUndo();
        }
        int boxes=0;
        foreach(var offset in new[]{new Vector3(-3,0,3),new Vector3(3,0,3),new Vector3(3,0,5.7f)})
        {
            string name="Caja del pilar "+boxes++;if(group.Find(name))continue;
            if(!Ground(roads,landing.point+offset+Vector3.up*8,out var hit,15))continue;
            var box=(GameObject)PrefabUtility.InstantiatePrefab(boxPrefab,scene);box.name=name;box.transform.SetParent(group,false);box.transform.position=hit.point;Physics.SyncTransforms();var cols=box.GetComponentsInChildren<Collider>().Where(c=>!c.isTrigger).ToArray();if(cols.Length>0)box.transform.position+=Vector3.up*(hit.point.y-cols.Min(c=>c.bounds.min.y)+.02f);
        }
        File.WriteAllText(Log+"pillar_route.json",JsonConvert.SerializeObject(new{takeoff=(takeoff.point+Vector3.up*1.1f).ToString("F3"),points=points.Select(p=>p.ToString("F3")),landing=landing.point.ToString("F3"),boxes=group.Cast<Transform>().Count(t=>t.name.StartsWith("Caja del pilar "))},Formatting.Indented));
    }
    static int BuildGunHunters(Transform parent,JArray rows,Scene scene)
    {
        const string folder=Root+"Models/GunHunter/";
        foreach(string name in new[]{"idle_loop","shot_l"})
        {
            var importer=(ModelImporter)AssetImporter.GetAtPath(folder+name+".fbx");if(!importer)throw new Exception("GunHunter FBX unavailable.");
            importer.animationType=ModelImporterAnimationType.Generic;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.importAnimation=true;importer.animationCompression=ModelImporterAnimationCompression.Off;
            var clips=importer.defaultClipAnimations;foreach(var clip in clips){clip.name=name;clip.loopTime=name=="idle_loop";}importer.clipAnimations=clips;importer.SaveAndReimport();
        }
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"idle_loop.fbx");
        string controllerPath=folder+"GunHunter.controller";var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if(!controller){controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);var machine=controller.layers[0].stateMachine;foreach(var pair in new[]{("Idle","idle_loop"),("Shoot","shot_l")}){var state=machine.AddState(pair.Item1);state.motion=AssetDatabase.LoadAllAssetsAtPath(folder+pair.Item2+".fbx").OfType<AnimationClip>().First(c=>!c.name.StartsWith("__"));if(pair.Item1=="Idle")machine.defaultState=state;}}
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Enemies/AeroCannon.prefab");int count=0;
        foreach(var row in rows.Where(r=>(string)r["type"]=="GunHunter"&&!(bool)r["parameters"]["eventDriven"]))
        {
            string name="GUN Hunter "+(string)row["id"];count++;var previous=parent.Find(name);if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);go.name=name;go.transform.SetParent(parent,false);
            var rotation=V(row["rotation"])*Mathf.Rad2Deg;go.transform.SetPositionAndRotation(P(row["position"]),Quaternion.Euler(rotation.x,-rotation.y,-rotation.z));
            foreach(var renderer in go.GetComponentsInChildren<Renderer>())if(renderer is not ParticleSystemRenderer)renderer.enabled=false;
            foreach(var oldAnimator in go.GetComponentsInChildren<Animator>())oldAnimator.enabled=false;
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(model,scene);visual.name="GunHunter original";visual.transform.SetParent(go.transform,false);foreach(var part in visual.GetComponentsInChildren<Transform>(true))part.gameObject.SetActive(true);
            var animator=visual.GetComponentInChildren<Animator>();if(!animator)animator=visual.AddComponent<Animator>();animator.runtimeAnimatorController=controller;animator.avatar=AssetDatabase.LoadAllAssetsAtPath(folder+"idle_loop.fbx").OfType<Avatar>().FirstOrDefault();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;animator.applyRootMotion=false;
            var stateAnimator=go.GetComponentInChildren<StateAnimator>();var data=new SerializedObject(stateAnimator);data.FindProperty("animator").objectReferenceValue=animator;data.ApplyModifiedPropertiesWithoutUndo();
            foreach(var renderer in visual.GetComponentsInChildren<Renderer>())
            {
                var mats=renderer.sharedMaterials;for(int i=0;i<mats.Length;i++)
                {
                    string matName=mats[i].name;string path=folder+matName+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(!mat){mat=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(mat,path);var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"Textures/"+matName+"_abd.png");mat.SetTexture("_BaseColorMap",texture);mat.SetColor("_BaseColor",texture?Color.white:new Color(.12f,.3f,.18f));mat.SetFloat("_Metallic",.15f);mat.SetFloat("_Smoothness",.35f);if(matName.Contains("grass"))mat.SetColor("_EmissiveColor",new Color(.1f,2,.4f));}mats[i]=mat;
                }renderer.sharedMaterials=mats;renderer.enabled=true;
            }
            var bodyBounds=visual.GetComponentsInChildren<Renderer>().First().bounds;float lift=Mathf.Clamp(bodyBounds.size.y*.5f,.75f,2);
            var originalPosition=visual.transform.position;go.transform.position+=Vector3.up*lift;visual.transform.position=originalPosition;
            var enemy=go.GetComponent<AeroCannon>();var settings=new SerializedObject(enemy);settings.FindProperty("viewDistance").floatValue=30;settings.FindProperty("idleTime").floatValue=(float)row["parameters"]["attackParam"]["attackInterval"];settings.FindProperty("prepareTime").floatValue=(float)row["parameters"]["attackParam"]["attackChargeTime"];settings.ApplyModifiedPropertiesWithoutUndo();
            var muzzle=visual.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="Muzzle");if(muzzle)enemy.shootPoint=muzzle;else enemy.shootPoint.position=go.transform.position+Vector3.up*.2f+go.transform.forward*.5f;
        }
        return count;
    }
}











