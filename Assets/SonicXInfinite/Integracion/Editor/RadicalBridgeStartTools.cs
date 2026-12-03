using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Core.Character.States;
using SonicXInfinite.Integracion;
[InitializeOnLoad]
public static class RadicalBridgeStartTools
{
    const string Log="Logs/RadicalReplacement_20261124/BridgeStart/";
    static RadicalBridgeStartTools(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Log+"setup.request"))return;
        File.Delete(Log+"setup.request");
        try{Setup();}catch(Exception e){File.WriteAllText(Log+"setup_error.txt",e.ToString());Debug.LogException(e);}
    }
    static Vector3 V(JToken p)=>new Vector3((float)p[0],(float)p[1],(float)p[2]);
    static Vector3 P(JToken p)=>new Vector3(-(float)p[0],(float)p[1],(float)p[2]);
    static void Setup()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.path!="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity")throw new Exception("Save the Act 1 integration scene first.");
        var rows=JArray.Parse(File.ReadAllText("Logs/RadicalReplacement_20261124/native_gameplay_parameters.json"));var lookup=rows.ToDictionary(x=>(string)x["id"]);
        var source=rows.First(x=>(string)x["type"]=="Path"&&(int)x["parameters"]["setParameter"]["pathUID"]==120);
        var points=source["parameters"]["setParameter"]["nodeList"].Values<string>().Select(id=>P(lookup[id]["position"])).ToArray();
        if(points.Length!=19)throw new Exception("Unexpected native bridge cable path.");
        var root=scene.GetRootGameObjects().First(g=>g.name=="Radical Highway — jugabilidad nativa");
        var transform=root.transform.Find("Inicio — cable original del puente");
        if(!transform){var go=new GameObject("Inicio — cable original del puente");go.transform.SetParent(root.transform,false);transform=go.transform;}
        var bridgeMeshes=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>(true)).Where(f=>f.name.Contains("w06_ds_bridge_a_ins")&&f.sharedMesh).ToArray();
        var probes=new System.Collections.Generic.List<MeshCollider>();var surfaceOffsets=new System.Collections.Generic.List<object>();
        try
        {
            foreach(var mesh in bridgeMeshes){var probe=new GameObject("Temporary bridge surface query");probe.transform.SetParent(mesh.transform,false);var collider=probe.AddComponent<MeshCollider>();collider.sharedMesh=mesh.sharedMesh;probes.Add(collider);}
            Physics.SyncTransforms();
            for(int n=0;n<points.Length;n++)
            {
                var tangent=(points[Mathf.Min(n+1,points.Length-1)]-points[Mathf.Max(0,n-1)]).normalized;var upVector=Vector3.ProjectOnPlane(Vector3.up,tangent).normalized;
                var ray=new Ray(points[n]+upVector*8,-upVector);
                var hits=probes.Select(c=>{bool hit=c.Raycast(ray,out var value,16);return(hit,value);}).Where(x=>x.hit).OrderBy(x=>x.value.distance).ToArray();
                surfaceOffsets.Add(new{node=n,point=points[n].ToString("F3"),offset=hits.Length>0?Vector3.Dot(hits[0].value.point-points[n],upVector):float.NaN});
            }
        }
        finally{foreach(var probe in probes)if(probe)UnityEngine.Object.DestroyImmediate(probe.gameObject);}
        File.WriteAllText(Log+"wire_surface.json",JsonConvert.SerializeObject(surfaceOffsets,Formatting.Indented));
        var container=transform.GetComponent<SplineContainer>();if(!container)container=transform.gameObject.AddComponent<SplineContainer>();
        var spline=new Spline();foreach(var point in points)spline.Add(new BezierKnot((float3)point),TangentMode.AutoSmooth);container.Spline=spline;
        var rail=transform.GetComponent<Rail>();if(!rail)rail=transform.gameObject.AddComponent<Rail>();
        var so=new SerializedObject(rail);so.FindProperty("container").objectReferenceValue=container;so.FindProperty("radius").floatValue=.4f;so.ApplyModifiedPropertiesWithoutUndo();
        // Reuse the collision geometry generation from the existing Rail component in Awake.
        var col=transform.GetComponent<MeshCollider>();col.sharedMesh=null;col.isTrigger=false;
        var start=root.GetComponent<RadicalBridgeRailStart>();if(!start)start=root.AddComponent<RadicalBridgeRailStart>();start.rail=rail;
        var cameraTransform=transform.Find("Cámara del descenso");if(!cameraTransform){var go=new GameObject("Cámara del descenso");go.transform.SetParent(transform,false);cameraTransform=go.transform;}
        var intro=cameraTransform.GetComponent<RadicalNativePathCamera>();if(!intro)intro=cameraTransform.gameObject.AddComponent<RadicalNativePathCamera>();
        intro.nativePath="SetPath_0120";intro.points=points;intro.distance=7;intro.fieldOfView=55;intro.azimuth=-70;intro.elevation=35;intro.height=.6f;intro.smoothing=.045f;
        var activation=cameraTransform.Find("Activación de cámara");if(!activation){var go=new GameObject("Activación de cámara");go.transform.SetParent(cameraTransform,false);activation=go.transform;}
        var volume=activation.GetComponent<ChangeVolumeCamera>();if(!volume)volume=activation.gameObject.AddComponent<ChangeVolumeCamera>();
        var bounds=activation.GetComponent<BoxCollider>();if(!bounds)bounds=activation.gameObject.AddComponent<BoxCollider>();bounds.isTrigger=true;bounds.size=Vector3.one*.01f;bounds.enabled=false;
        var volumeData=new SerializedObject(volume);volumeData.FindProperty("target").objectReferenceValue=intro;volumeData.FindProperty("priority").intValue=1000;volumeData.FindProperty("easeTimeEnter").floatValue=.25f;volumeData.FindProperty("easeTimeLeave").floatValue=.5f;volumeData.ApplyModifiedPropertiesWithoutUndo();start.introCamera=volume;
        var spawn=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CharacterSpawn>(true)).Single();
        var heading=(points[1]-points[0]).normalized;var up=Vector3.ProjectOnPlane(Vector3.up,heading).normalized;
        spawn.transform.SetPositionAndRotation(points[0]+up*.4f,Quaternion.LookRotation(heading,up));
        var spawnData=new SerializedObject(spawn);var data=spawnData.FindProperty("startData");data.FindPropertyRelative("startType").enumValueIndex=(int)StartType.None;spawnData.ApplyModifiedPropertiesWithoutUndo();
        var boardsRoot=root.transform.Find("Tableros de salto nativos");
        if(!boardsRoot){var go=new GameObject("Tableros de salto nativos");go.transform.SetParent(root.transform,false);boardsRoot=go.transform;}
        var boardReport=new System.Collections.Generic.List<object>();
        foreach(var row in rows.Where(x=>(string)x["type"]=="JumpBoard"||(string)x["type"]=="JumpBoardW6"))
        {
            string id=(string)row["id"];var boardTransform=boardsRoot.Find(id);GameObject go;
            if(boardTransform)go=boardTransform.gameObject;
            else
            {
                go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/JumpPanel_30M.prefab"),scene);go.name=id;go.transform.SetParent(boardsRoot,false);
            }
            var native=V(row["rotation"])*Mathf.Rad2Deg;var rotation=Quaternion.Euler(native.x,-native.y,-native.z);
            var p=row["parameters"];bool regular=(string)row["type"]=="JumpBoard";
            var boardHeading=Vector3.ProjectOnPlane(rotation*Vector3.forward,Vector3.up).normalized;
            if(boardHeading.sqrMagnitude<.01f)boardHeading=Vector3.forward;
            if(regular)boardHeading=(boardHeading*(float)p["distance"]+Vector3.Cross(Vector3.up,boardHeading)*(float)p["distanceX"]).normalized;
            go.transform.SetPositionAndRotation(P(row["position"]),Quaternion.LookRotation(-boardHeading,Vector3.up));
            var old=go.GetComponent<JumpPanelBase>();var adapter=old as RadicalNativeJumpBoard;
            if(!adapter){string settings=EditorJsonUtility.ToJson(old);UnityEngine.Object.DestroyImmediate(old);adapter=go.AddComponent<RadicalNativeJumpBoard>();EditorJsonUtility.FromJsonOverwrite(settings,adapter);}
            var adapterData=new SerializedObject(adapter);
            adapterData.FindProperty("collision").objectReferenceValue=go.GetComponentsInChildren<Collider>(true).First(c=>!c.isTrigger&&c.name=="CollisionBox");
            adapterData.ApplyModifiedPropertiesWithoutUndo();
            if(regular)
            {
                adapter.targetDistance=Mathf.Sqrt(Mathf.Pow((float)p["distance"],2)+Mathf.Pow((float)p["distanceX"],2));adapter.targetHeight=(float)p["height"];
                adapter.launches=new[]{new RadicalNativeJumpBoard.LaunchInfo{speed=(float)p["impulseSpeedOn"],elevation=30,outOfControl=(float)p["outOfControl"]}};
            }
            else adapter.launches=p["launchInfos"].Select(l=>new RadicalNativeJumpBoard.LaunchInfo{threshold=(float)l["threathold"],speed=(float)l["firstSpeed"],elevation=(float)l["elevation"],outOfControl=(float)l["outOfControl"]}).ToArray();
            go.SetActive(true);EditorUtility.SetDirty(adapter);
            boardReport.Add(new{id,name=(string)row["name"],position=go.transform.position.ToString("F3"),launches=adapter.launches,targetDistance=adapter.targetDistance,targetHeight=adapter.targetHeight});
        }
        File.WriteAllText(Log+"jump_boards.json",JsonConvert.SerializeObject(boardReport,Formatting.Indented));
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"setup.json",JsonConvert.SerializeObject(new{scene=scene.path,sourcePath=120,points=points.Select(p=>p.ToString("F3")),spawn=spawn.transform.position.ToString("F3"),state="Existing FStateGrind",speed="Existing Sonic BoostConfig.StartSpeed",visibleRail="Existing red bridge cable; no duplicate visual mesh"},Formatting.Indented));
        Selection.activeGameObject=transform.gameObject;
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAtDirect(points[points.Length/2],Quaternion.LookRotation(new Vector3(.6f,-.25f,1)),45);
    }
}




