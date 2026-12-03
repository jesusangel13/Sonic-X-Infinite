using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class RadicalNativeGameplayTools
{
    const string Log="Logs/RadicalReplacement_20261124/";
    const string Stage="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    const string Root="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/";
    static RadicalNativeGameplayTools(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Log+"gameplay.request"))return;
        string command;try{command=File.ReadAllText(Log+"gameplay.request").Trim();File.Delete(Log+"gameplay.request");}catch(IOException){return;}
        try
        {
            if(Application.dataPath.Replace('\\','/')!="D:/SurgeEngine-main/SurgeEngine-main/Assets"||SceneManager.GetActiveScene().path!=Stage)throw new Exception("Wrong project/scene.");
            if(SceneManager.GetActiveScene().isDirty)throw new Exception("Save the integration scene first.");
            if(command=="apply")Apply();
            if(command=="environment")Environment();
            if(command=="audit")Audit();
        }catch(Exception e){File.WriteAllText(Log+"gameplay_error.txt",e.ToString());Debug.LogException(e);}
    }
    static Transform Group(Transform parent,string name)
    {
        var found=parent?parent.Find(name):SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g=>g.name==name)?.transform;
        if(found)return found;
        var go=new GameObject(name);if(parent)go.transform.SetParent(parent,false);return go.transform;
    }
    static Vector3 V(JToken t)=>new Vector3((float)t[0],(float)t[1],(float)t[2]);
    static Vector3 Position(JToken t){var v=V(t);return new Vector3(-v.x,v.y,v.z);}
    static Quaternion Rotation(JToken t){var v=V(t)*Mathf.Rad2Deg;return Quaternion.Euler(v.x,-v.y,-v.z);}
    static void Float(SerializedObject so,string field,float value){var p=so.FindProperty(field);if(p==null)throw new Exception(field);p.floatValue=value;}
    static void Save(){var scene=SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
    static void Apply()
    {
        var rows=JArray.Parse(File.ReadAllText(Log+"native_gameplay_parameters.json"));
        var lookup=rows.ToDictionary(r=>(string)r["id"]);
        var paths=JArray.Parse(File.ReadAllText(Log+"native_paths.json")).ToDictionary(r=>(string)r["name"],r=>r["positions"].Select(Position).ToArray());
        foreach(var path in rows.Where(r=>(string)r["type"]=="Path"||(string)r["type"]=="PathLine"))
        {
            var p=path["parameters"]["setParameter"];string key="SetPath_"+((int)p["pathUID"]).ToString("D4");
            if((string)path["type"]=="PathLine")paths[key]=new[]{Position(path["position"]),Position(path["position"])+Rotation(path["rotation"])*Vector3.forward*(float)p["distance"]};
            else
            {
                var nodes=p["nodeList"].Values<string>().Where(lookup.ContainsKey).Select(id=>Position(lookup[id]["position"])).ToArray();
                if(nodes.Length>1)paths[key]=nodes;
            }
        }
        var root=Group(null,"Radical Highway — jugabilidad nativa");var springs=Group(root,"Trampolines");var cameras=Group(root,"Cámaras");
        var springReport=new List<object>();var cameraReport=new List<object>();var skipped=new List<object>();
        foreach(var r in rows.Where(r=>(string)r["type"]=="Spring"||(string)r["type"]=="WideSpring"))
        {
            var p=r["parameters"];bool wide=(string)r["type"]=="WideSpring";
            float speed=(float)p["firstSpeed"],keep=(float)p["keepVelocityDistance"],control=(float)p["outOfControl"];
            if(speed<=0||speed>300||keep<0||control<0)throw new Exception("Invalid native spring parameters: "+r["name"]);
            string name=(string)r["id"];var tr=springs.Find(name);GameObject go;
            if(tr)go=tr.gameObject;
            else
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/"+(wide?"WideSpring":"Spring")+".prefab");
                if(!prefab)throw new Exception("Missing Surge spring prefab");
                go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,SceneManager.GetActiveScene());go.name=name;go.transform.SetParent(springs,false);
            }
            go.transform.SetPositionAndRotation(Position(r["position"]),Rotation(r["rotation"]));
            var spring=go.GetComponent<Spring>();
            if(wide&&!(spring is RadicalNativeWideSpring))
            {
                // Replace only this instance's behaviour; source prefab stays untouched.
                string settings=EditorJsonUtility.ToJson(spring);UnityEngine.Object.DestroyImmediate(spring);
                spring=go.AddComponent<RadicalNativeWideSpring>();EditorJsonUtility.FromJsonOverwrite(settings,spring);
            }
            if(!wide&&!(spring is RadicalNativeSpring))
            {
                string settings=EditorJsonUtility.ToJson(spring);UnityEngine.Object.DestroyImmediate(spring);
                spring=go.AddComponent<RadicalNativeSpring>();EditorJsonUtility.FromJsonOverwrite(settings,spring);
            }
            var so=new SerializedObject(spring);Float(so,"speed",speed);Float(so,"keepVelocityDistance",keep);Float(so,"outOfControl",control);so.ApplyModifiedPropertiesWithoutUndo();
            if(wide)
            {
                var originalBox=go.GetComponent<BoxCollider>();originalBox.enabled=false;
                var approach=Group(go.transform,"Activación antes del borde");
                var heading=Vector3.ProjectOnPlane(go.transform.forward,Vector3.up).normalized;
                var point=go.transform.position-heading*keep*.5f;
                float ground=point.y;
                if(Physics.Raycast(point+Vector3.up*12,Vector3.down,out var hit,25,1,QueryTriggerInteraction.Ignore))ground=hit.point.y;
                approach.SetPositionAndRotation(new Vector3(point.x,ground+.9f,point.z),Quaternion.LookRotation(heading));
                var trigger=approach.GetComponent<BoxCollider>();if(!trigger)trigger=approach.gameObject.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=new Vector3(originalBox.size.x,1.8f,2);
                var relay=approach.GetComponent<RadicalSpringApproach>();if(!relay)relay=approach.gameObject.AddComponent<RadicalSpringApproach>();relay.spring=spring;
            }
            bool conditional=(bool?)p["isEventOn"]==true||(bool?)p["isWaitAppear"]==true;
            go.SetActive(true);
            foreach(var renderer in go.GetComponentsInChildren<Renderer>(true))renderer.gameObject.isStatic=false;
            springReport.Add(new {id=name,name=(string)r["name"],wide,speed,keep,control,conditional,active=go.activeSelf,position=go.transform.position.ToString("F3"),direction=spring.Direction.ToString("F3"),sound=so.FindProperty("sound").FindPropertyRelative("Path")?.stringValue});
        }
        foreach(var r in rows.Where(r=>(string)r["type"]=="CameraVolume"))
        {
            var p=r["parameters"];string targetId=(string)p["target"];
            if((int)p["state"]!=0){skipped.Add(new{name=(string)r["name"],reason="Native event-controlled camera, initially off"});continue;}
            if(!lookup.TryGetValue(targetId,out var target)){skipped.Add(new{name=(string)r["name"],reason="Native camera type not decoded"});continue;}
            string kind=(string)target["type"];
            if(kind!="CameraFollow"&&kind!="CameraPan"&&kind!="CameraRailForwardView"&&kind!="CameraRailSideView"){skipped.Add(new{name=(string)r["name"],reason="Path-dependent camera requires native path conversion",type=kind});continue;}
            var v=p["volume"];
            bool shaped=(int)v["ShapeType"]==4||!string.IsNullOrEmpty((string)v["pathName"]);
            if(shaped&&!paths.ContainsKey((string)v["pathName"])) {skipped.Add(new{name=(string)r["name"],reason="Native volume path not yet reconstructed"});continue;}
            if(!shaped&&(int)v["ShapeType"]!=0){skipped.Add(new{name=(string)r["name"],reason="Non-box native volume"});continue;}
            if(kind.StartsWith("CameraRail")&&!paths.ContainsKey((string)target["parameters"]["pathName"])) {skipped.Add(new{name=(string)r["name"],reason="Native camera path not reconstructed"});continue;}
            string id=(string)r["id"];var zone=Group(cameras,id);zone.SetPositionAndRotation(Position(r["position"]),Rotation(r["rotation"]));
            var box=zone.GetComponent<BoxCollider>();if(!box)box=zone.gameObject.AddComponent<BoxCollider>();box.isTrigger=true;
            box.size=new Vector3((float)v["CollisionWidth"],(float)v["CollisionHeight"],(float)v["CollisionDepth"]);
            var center=Position(v["CollisionOffset"]);int bp=(int)v["basePoint"];
            if(bp==1)center.z+=box.size.z*.5f;if(bp==2)center.x-=box.size.x*.5f;if(bp==3)center.y+=box.size.y*.5f;box.center=center;
            var eye=Group(zone,"Encuadre");eye.SetPositionAndRotation(Position(target["position"]),Rotation(target["rotation"]));
            var cp=target["parameters"];ObjCameraBase camera;
            if(kind=="CameraFollow")
            {
                var follow=eye.GetComponent<ObjCameraParallel>();if(!follow)follow=eye.gameObject.AddComponent<ObjCameraParallel>();camera=follow;
                eye.rotation=Quaternion.Euler((float)cp["Pitch"],180-(float)cp["Yaw"],0);
                var data=new SerializedObject(camera);var d=data.FindProperty("data");
                if(d==null)throw new Exception("Missing native camera data");
                d.FindPropertyRelative("distance").floatValue=(float)cp["Distance"];
                d.FindPropertyRelative("yOffset").floatValue=(float)cp["gravityOffset"]+V(cp["targetOffset"]).y;
                d.FindPropertyRelative("fov").floatValue=(float)cp["Fovy"];
                d.FindPropertyRelative("isCollision").boolValue=true;data.ApplyModifiedPropertiesWithoutUndo();
            }
            else if(kind.StartsWith("CameraRail"))
            {
                var rail=eye.GetComponent<RadicalNativePathCamera>();if(!rail)rail=eye.gameObject.AddComponent<RadicalNativePathCamera>();camera=rail;
                rail.nativePath=(string)cp["pathName"];rail.points=paths[rail.nativePath];
                rail.distance=(float)cp["distance"];rail.fieldOfView=(float)cp["fovy"];
                rail.pathOffset=(float?)cp["pathOffset"]??0;rail.elevation=(float?)cp["elevationOffsetDeg"]??(float?)cp["elevation"]??10;
                rail.azimuth=(float?)cp["azimuthOffsetDeg"]??(float?)cp["azimuth"]??0;
                rail.height=(float?)cp["gravityOffset"]??.5f;rail.reverse=(bool?)cp["reversePathFront"]??false;
                if(kind=="CameraRailSideView")rail.azimuth+=90;
                EditorUtility.SetDirty(rail);
            }
            else
            {
                camera=eye.GetComponent<ObjCameraPan>();if(!camera)camera=eye.gameObject.AddComponent<ObjCameraPan>();
                var data=new SerializedObject(camera);data.FindProperty("data").FindPropertyRelative("fov").floatValue=(float)cp["fovy"];data.ApplyModifiedPropertiesWithoutUndo();
            }
            var volume=zone.GetComponent<ChangeVolumeCamera>();if(!volume)volume=zone.gameObject.AddComponent<ChangeVolumeCamera>();
            var vol=new SerializedObject(volume);vol.FindProperty("target").objectReferenceValue=camera;
            Float(vol,"easeTimeEnter",Mathf.Max(.25f,(float)p["easeTimeEnter"]));Float(vol,"easeTimeLeave",Mathf.Max(.25f,(float)p["easeTimeLeave"]));
            vol.FindProperty("priority").intValue=(int)p["priority"];vol.ApplyModifiedPropertiesWithoutUndo();
            if(shaped)
            {
                box.enabled=false;var pathZone=zone.GetComponent<RadicalNativeCameraPathZone>();if(!pathZone)pathZone=zone.gameObject.AddComponent<RadicalNativeCameraPathZone>();
                pathZone.volume=volume;pathZone.points=paths[(string)v["pathName"]];pathZone.width=(float)v["CollisionWidth"];pathZone.height=(float)v["CollisionHeight"];
                float pathLength=0;for(int i=1;i<pathZone.points.Length;i++)pathLength+=Vector3.Distance(pathZone.points[i-1],pathZone.points[i]);
                pathZone.placementRadius=pathLength+Mathf.Max(pathZone.width,pathZone.height);
            }
            cameraReport.Add(new{id,name=(string)r["name"],type=kind,priority=(int)p["priority"],position=zone.position.ToString("F3"),size=box.size.ToString("F3"),target=targetId});
        }
        Save();File.WriteAllText(Log+"native_gameplay_integration.json",JsonConvert.SerializeObject(new{scene=Stage,springs=springReport,cameras=cameraReport,pending=skipped},Formatting.Indented));Audit();
    }
    static void Environment()
    {
        var volume=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Volume>(true)).First(v=>v.isGlobal&&v.sharedProfile);
        string path=Root+"Lighting/RadicalHighway_Act1_Atmosfera.asset";Directory.CreateDirectory(Path.GetDirectoryName(path));
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if(!profile)
        {
            profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);
            foreach(var original in volume.sharedProfile.components){var clone=UnityEngine.Object.Instantiate(original);clone.name=original.name;profile.components.Add(clone);AssetDatabase.AddObjectToAsset(clone,profile);}
        }
        T Get<T>() where T:VolumeComponent {if(profile.TryGet<T>(out var component))return component;component=profile.Add<T>(true);AssetDatabase.AddObjectToAsset(component,profile);return component;}
        var visual=Get<VisualEnvironment>();visual.skyType.Override((int)SkyType.Gradient);visual.cloudType.Override(1);visual.windSpeed.Override(22);visual.windOrientation.Override(120);
        var sky=Get<GradientSky>();sky.active=true;sky.top.Override(new Color(.012f,.018f,.055f));sky.middle.Override(new Color(.16f,.045f,.18f));sky.bottom.Override(new Color(.018f,.012f,.04f));sky.gradientDiffusion.Override(.8f);
        var clouds=Get<CloudLayer>();clouds.active=true;clouds.opacity.Override(.5f);clouds.layerA.distortionMode.Override(CloudDistortionMode.Procedural);clouds.layerA.tint.Override(new Color(.3f,.22f,.4f));
        var fog=Get<Fog>();fog.active=true;fog.enabled.Override(true);fog.meanFreePath.Override(1800);fog.baseHeight.Override(-300);fog.maximumHeight.Override(700);fog.tint.Override(new Color(.4f,.3f,.6f));fog.enableVolumetricFog.Override(false);
        var bloom=Get<Bloom>();bloom.active=true;bloom.intensity.Override(.15f);
        foreach(var component in profile.components)EditorUtility.SetDirty(component);
        EditorUtility.SetDirty(profile);volume.sharedProfile=profile;EditorUtility.SetDirty(volume);Save();
        File.WriteAllText(Log+"atmosphere_integration.json",JsonConvert.SerializeObject(new{scene=Stage,profile=path,sky="HDRP gradient adaptation, navy/purple night",clouds="Existing cloud texture, HDRP procedural drift",fogMeanFreePath=1800,volumetricFog=false,bloom=.15f},Formatting.Indented));
    }
    static void Audit()
    {
        var all=SceneManager.GetActiveScene().GetRootGameObjects();
        var world=all.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).First(t=>t.name.StartsWith("Shadow Generations w06a10"));
        var city=world.GetComponent<RadicalCityBuildingMotion>();
        var animated=city?city.targets.Select(t=>t.transform).ToHashSet():new HashSet<Transform>();
        var buildings=world.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name.Contains("w06_ds_bldg")&&!r.name.Contains("Mot_")).ToArray();
        File.WriteAllText(Log+"buildings_coverage.json",JsonConvert.SerializeObject(new{totalStaticBuildingPieces=buildings.Length,animatedStaticPieces=buildings.Count(r=>animated.Contains(r.transform)),uncovered=buildings.Where(r=>!animated.Contains(r.transform)).Select(r=>r.name),staticFlags=buildings.Count(r=>r.gameObject.isStatic),springInstances=all.SelectMany(g=>g.GetComponentsInChildren<Spring>(true)).Count(),approachZones=all.SelectMany(g=>g.GetComponentsInChildren<RadicalSpringApproach>(true)).Count(),cameraVolumes=all.SelectMany(g=>g.GetComponentsInChildren<ChangeVolumeCamera>(true)).Count(),cameraComponents=all.SelectMany(g=>g.GetComponentsInChildren<Camera>(true)).Count(),amplitude=city?city.amplitude:0,motionScaleRange=city?city.targets.Select(t=>t.amplitudeScale).ToArray():Array.Empty<float>()},Formatting.Indented));
    }
}
