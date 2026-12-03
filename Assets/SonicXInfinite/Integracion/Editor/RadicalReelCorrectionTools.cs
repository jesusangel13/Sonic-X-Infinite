using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;


[InitializeOnLoad]
public static class RadicalReelCorrectionTools
{
    const string Log="Logs/RadicalCorreccion_20261130/",Root="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/";
    static RadicalReelCorrectionTools(){EditorApplication.update+=Tick;}
    static Vector3 V(JToken t)=>new Vector3((float)t[0],(float)t[1],(float)t[2]);
    static Vector3 P(JToken t){var v=V(t);v.x=-v.x;return v;}
    static Quaternion R(JToken t){var v=V(t)*Mathf.Rad2Deg;return Quaternion.Euler(v.x,-v.y,-v.z);}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Log+"apply.request"))return;
        File.Delete(Log+"apply.request");try{Apply();}catch(Exception e){File.WriteAllText(Log+"error.txt",e.ToString());Debug.LogException(e);}
    }
    static Transform Group(string name,Transform parent=null){var old=parent?parent.Find(name):SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g=>g.name==name)?.transform;if(old)return old;var t=new GameObject(name).transform;if(parent)t.SetParent(parent,false);return t;}
    static void Set(SerializedObject s,string field,float value){s.FindProperty(field).floatValue=value;}
    static Material Material(string name,string texture)
    {
        string path=Root+"Models/UpReel/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(m,path);}
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Models/UpReel/"+texture);m.SetTexture("_BaseColorMap",tex);m.SetColor("_BaseColor",Color.white);m.SetFloat("_Metallic",.1f);m.SetFloat("_Smoothness",.35f);EditorUtility.SetDirty(m);return m;
    }
    static void Apply()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/radicalHigh.unity"||scene.isDirty)throw new Exception("Save the correct scene before applying.");
        AssetDatabase.Refresh();
        var rows=JArray.Parse(File.ReadAllText("Logs/RadicalGameplay_20261130/parameters.json"));
        var extra=JArray.Parse(File.ReadAllText(Log+"parameters.json"));
        int removed=0;var old=GameObject.Find("Radical Highway — recorrido y objetos");
        if(old)foreach(Transform t in old.transform.Cast<Transform>().Where(t=>t.name.StartsWith("Enlace Homing ")||t.name.StartsWith("Gancho del pilar ")).ToArray()){UnityEngine.Object.DestroyImmediate(t.gameObject);removed++;}
        var root=Group("Radical Highway — agarraderas y anillos originales");
        var bodyMat=Material("UpReelBody","w06_ds_obj_upreel01_kk1_abd.png");
        var cableMat=Material("UpReelCable","w06_ds_obj_upreel_inswire_kk1_abd.png");
        foreach(var row in rows.Where(r=>(string)r["type"]=="UpReelRadi"))
        {
            var g=Group((string)row["name"],root);g.SetPositionAndRotation(P(row["position"]),R(row["rotation"]));
            var reel=g.GetComponent<RadicalUpReel>();if(!reel)reel=g.gameObject.AddComponent<RadicalUpReel>();
            var p=row["parameters"];reel.length=(float)p["length"];reel.firstSpeed=(float)p["firstSpeed"];reel.maxSpeed=(float)p["upSpeedMax"];
            reel.exitDirection=g.forward;var car=Group("Agarradera móvil",g);car.position=g.position-Vector3.up*reel.length;car.rotation=g.rotation;reel.carriage=car;
            foreach(string part in new[]{"body","handle"})
            {
                var model=g.Find(part);if(!model)model=car.Find(part);if(!model){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/UpReel/"+part+".fbx");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);model=go.transform;model.SetParent(car,false);model.name=part;}
                model.SetParent(part=="body"?g:car,false);
                foreach(var r in model.GetComponentsInChildren<Renderer>(true)){r.sharedMaterials=r.sharedMaterials.Select(_=>bodyMat).ToArray();r.gameObject.isStatic=false;}
            }
            var target=Group("Objetivo de la agarradera",car);target.localPosition=Vector3.down*.15f;target.gameObject.layer=LayerMask.NameToLayer("Homing");
            var sphere=target.GetComponent<SphereCollider>();if(!sphere)sphere=target.gameObject.AddComponent<SphereCollider>();sphere.radius=.6f;sphere.isTrigger=true;
            var ht=target.GetComponent<HomingTarget>();if(!ht)ht=target.gameObject.AddComponent<HomingTarget>();ht.SetDistanceThreshold(.8f);reel.target=ht;
            var wire=Group("Cable",g);var line=wire.GetComponent<LineRenderer>();if(!line)line=wire.gameObject.AddComponent<LineRenderer>();line.useWorldSpace=true;line.positionCount=2;line.widthMultiplier=.035f;line.sharedMaterial=cableMat;line.SetPosition(0,g.position);line.SetPosition(1,car.position);reel.cable=line;
        }
        var rings=Group("Anillos GEDIT",root);int addedRings=0;
        foreach(var row in rows.Where(r=>(string)r["type"]=="Ring"&&(int?)r["parameters"]?["visibility"]==0))
        {
            string id=(string)row["id"];if(rings.Find(id))continue;
            var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Ring.prefab"),scene);
            go.name=id;go.transform.SetParent(rings,false);go.transform.SetPositionAndRotation(P(row["position"]),R(row["rotation"]));addedRings++;
        }
        var panels=Group("Aceleradores GEDIT",root);int addedPanels=0;
        foreach(var row in extra.Where(r=>(string)r["type"]=="DashPanel"))
        {
            string id=(string)row["id"];if(panels.Find(id))continue;var p=row["parameters"];
            var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/DashPanel.prefab"),scene);go.name=id;go.transform.SetParent(panels,false);go.transform.SetPositionAndRotation(P(row["position"]),R(row["rotation"]));
            var s=new SerializedObject(go.GetComponent<DashPanel>());Set(s,"speed",(float)p["speed"]);Set(s,"outOfControl",Mathf.Min(.15f,(float)p["ocTime"]));s.FindProperty("isStartVelocityConstant").boolValue=true;s.FindProperty("isUseDelayCamera").boolValue=false;s.ApplyModifiedPropertiesWithoutUndo();addedPanels++;
        }
        // The first loop shown in the reference: two lanes, same vertical loop plane.
        var previousZone=root.Find("Cámara exterior — looping del puente");if(previousZone)UnityEngine.Object.DestroyImmediate(previousZone.gameObject);
        var previousLeft=root.Find("Cámara exterior — looping izquierdo");if(previousLeft)UnityEngine.Object.DestroyImmediate(previousLeft.gameObject);
        var zone=Group("Cámara exterior — looping del puente",root);zone.position=new Vector3(0,-20,371);
        var eye=Group("Encuadre lateral",zone);var camera=eye.GetComponent<RadicalLoopCamera>();if(!camera)camera=eye.gameObject.AddComponent<RadicalLoopCamera>();
        camera.entrance=Group("Entrada",zone);camera.entrance.SetPositionAndRotation(new Vector3(7.5f,-40,365),Quaternion.identity);
        camera.exit=Group("Salida",zone);camera.exit.SetPositionAndRotation(new Vector3(0,-33.8f,386),Quaternion.identity);
        camera.cameraAnchor=Group("Centro",zone);camera.cameraAnchor.position=new Vector3(0,-20,371);
        camera.radius=19;camera.approachDistance=6;camera.corridorWidth=7;camera.lateralShift=0;camera.exitHeightAllowance=0;camera.exitIgnoresLateralShift=true;camera.followDistance=38;camera.cameraHeight=8;camera.verticalFollow=0;camera.insideViewOffset=8;camera.viewDirection=Vector3.right;camera.smoothing=.12f;
        var paths=JArray.Parse(File.ReadAllText("Logs/RadicalReplacement_20261124/native_paths.json"));
        var samples=paths.Where(p=>(string)p["name"]=="objpath_003"||(string)p["name"]=="objpath_004").SelectMany(p=>p["positions"].Where((v,i)=>i%5==0).Select(P)).ToArray();
        int blockedBest=int.MaxValue;float bestScore=float.PositiveInfinity;
        foreach(float side in new[]{1f,-1f})foreach(float yaw in new[]{-.65f,0,.65f})foreach(float distance in new[]{28f,36f,44f})foreach(float height in new[]{0f,2f,4f})
        {
            var view=new Vector3(side,0,yaw).normalized;int blocked=0;
            foreach(var sample in samples)
            {
                var inward=new Vector3(0,-18.04f-sample.y,370.73f-sample.z).normalized;
                if(sample.z<345||sample.z>395)inward=Vector3.up;
                var focus=sample+inward*1.8f;var from=camera.cameraAnchor.position+view*distance+Vector3.up*(height);
                if(Physics.Linecast(from,focus,out var hit,1,QueryTriggerInteraction.Ignore)&&Vector3.Distance(hit.point,focus)>1.8f)blocked++;
            }
            float score=blocked*1000+distance+Mathf.Abs(yaw)*3+height*.1f;
            if(score>=bestScore)continue;bestScore=score;blockedBest=blocked;camera.followDistance=distance;camera.viewDirection=view;camera.cameraHeight=height;
        }
        File.WriteAllText(Log+"camera_selection.json",JsonConvert.SerializeObject(new{blocked=blockedBest,samples=samples.Length,camera.followDistance,camera.cameraHeight,view=camera.viewDirection.ToString()},Formatting.Indented));
        var cs=new SerializedObject(camera);cs.FindProperty("data").FindPropertyRelative("fov").floatValue=50;cs.ApplyModifiedPropertiesWithoutUndo();
        var register=Group("Registro de cámara",zone);var inactiveBox=register.GetComponent<BoxCollider>();if(!inactiveBox)inactiveBox=register.gameObject.AddComponent<BoxCollider>();inactiveBox.enabled=false;inactiveBox.isTrigger=true;
        var volume=register.GetComponent<ChangeVolumeCamera>();if(!volume)volume=register.gameObject.AddComponent<ChangeVolumeCamera>();var vs=new SerializedObject(volume);vs.FindProperty("target").objectReferenceValue=camera;Set(vs,"easeTimeEnter",.6f);Set(vs,"easeTimeLeave",.65f);vs.FindProperty("priority").intValue=90;vs.ApplyModifiedPropertiesWithoutUndo();camera.volume=volume;
        var activation=Group("Zona de recorrido",zone);var box=activation.GetComponent<BoxCollider>();if(!box)box=activation.gameObject.AddComponent<BoxCollider>();box.isTrigger=true;box.size=new Vector3(32,65,90);box.center=new Vector3(0,0,2);camera.traversalZone=box;
        var relay=activation.GetComponent<RadicalLoopCameraZone>();if(!relay)relay=activation.gameObject.AddComponent<RadicalLoopCameraZone>();relay.cameraPan=camera;
        camera.viewDirection=Vector3.right;camera.followDistance=18;
        var updateFov=new SerializedObject(camera);updateFov.FindProperty("data").FindPropertyRelative("fov").floatValue=65;updateFov.ApplyModifiedPropertiesWithoutUndo();
        var left=UnityEngine.Object.Instantiate(zone.gameObject,root);left.name="Cámara exterior — looping izquierdo";
        var leftPan=left.GetComponentInChildren<RadicalLoopCamera>();leftPan.entrance.position=new Vector3(-7.5f,-40,365);leftPan.exit.position=new Vector3(-7.5f,-33.8f,386);leftPan.viewDirection=Vector3.left;FitVisualCamera(camera,leftPan,paths);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"applied.json",JsonConvert.SerializeObject(new{scene=scene.path,removed,reels=root.GetComponentsInChildren<RadicalUpReel>().Select(r=>new{r.name,length=r.length,position=r.transform.position.ToString(),bounds=r.carriage.GetComponentsInChildren<Renderer>().Select(x=>new{x.name,center=x.bounds.center.ToString(),size=x.bounds.size.ToString()})}),addedRings,addedPanels,loop=zone.position.ToString()},Formatting.Indented));
        Selection.activeGameObject=root.Find("UpReelRadi5").gameObject;if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(-3,5,511),Quaternion.Euler(15,-30,0),26);
    }
    static void FitVisualCamera(RadicalLoopCamera right,RadicalLoopCamera left,JArray paths)
    {
        var temporary=new GameObject("Temporary camera mesh queries");temporary.hideFlags=HideFlags.HideAndDontSave;
        try
        {
            var meshes=UnityEngine.Object.FindObjectsByType<MeshFilter>().Where(m=>m.sharedMesh&&m.name.StartsWith("RH1_")&&m.TryGetComponent<Renderer>(out var renderer)&&renderer.enabled&&renderer.bounds.SqrDistance(new Vector3(0,-20,371))<45*45).ToArray();
            var queries=new System.Collections.Generic.List<MeshCollider>();
            foreach(var mesh in meshes)
            {
                var go=new GameObject(mesh.name);go.hideFlags=HideFlags.HideAndDontSave;go.transform.SetParent(temporary.transform,false);go.transform.SetPositionAndRotation(mesh.transform.position,mesh.transform.rotation);go.transform.localScale=mesh.transform.lossyScale;
                var collider=go.AddComponent<MeshCollider>();collider.sharedMesh=mesh.sharedMesh;queries.Add(collider);
            }
            Physics.SyncTransforms();var report=new System.Collections.Generic.List<object>();
            foreach(var pan in new[]{right,left})
            {
                bool isRight=pan==right;string path=isRight?"objpath_004":"objpath_003";
                var samples=paths.Single(p=>(string)p["name"]==path)["positions"].Where((p,i)=>i>=35&&i<=110&&i%5==0).Select(P).ToArray();
                int bestBlocked=int.MaxValue;float best=float.PositiveInfinity;
                foreach(float yaw in new[]{0f})foreach(float distance in new[]{26f})foreach(float inside in new[]{0f})foreach(float height in new[]{0f,2f,4f})
                {
                    var view=new Vector3(isRight?1:-1,0,yaw).normalized;int blocked=0;
                    foreach(var point in samples)
                    {
                        var normal=new Vector3(0,-18.04f-point.y,370.73f-point.z).normalized;var focus=point+normal*1.5f;
                        var eye=pan.cameraAnchor.position+view*distance+Vector3.up*height+Vector3.ProjectOnPlane(normal,view).normalized*inside;
                        var ray=new Ray(eye,(focus-eye).normalized);float length=Vector3.Distance(eye,focus);
                        if(queries.Any(c=>c.Raycast(ray,out var hit,length-.4f)))blocked++;
                    }
                    float score=blocked*10000+Mathf.Abs(distance-30)*.1f+Mathf.Abs(yaw)*2+inside*.05f;
                    if(score>=best)continue;best=score;bestBlocked=blocked;pan.followDistance=distance;pan.cameraHeight=height;pan.viewDirection=view;pan.insideViewOffset=inside;
                }
                var settings=new SerializedObject(pan);settings.FindProperty("data").FindPropertyRelative("fov").floatValue=pan.followDistance<24?65:55;settings.ApplyModifiedPropertiesWithoutUndo();
                var fill=new GameObject("Luz suave de lectura de Sonic");fill.transform.SetParent(pan.transform,false);
                var light=fill.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(.65f,.8f,1);light.lightUnit=UnityEngine.Rendering.LightUnit.Candela;light.intensity=250;light.range=8;light.shadows=LightShadows.None;light.enabled=false;
                fill.AddComponent<UnityEngine.Rendering.HighDefinition.HDAdditionalLightData>();
                var visibility=pan.gameObject.AddComponent<RadicalLoopVisibilityLight>();visibility.owner=pan;visibility.fixture=light;
                report.Add(new{lane=isRight?"right":"left",visualMeshes=queries.Count,blocked=bestBlocked,samples=samples.Length,pan.followDistance,pan.cameraHeight,pan.insideViewOffset,view=pan.viewDirection.ToString(),pan.FieldOfView});
            }
            File.WriteAllText(Log+"visual_camera_selection.json",JsonConvert.SerializeObject(report,Formatting.Indented));
        }
        finally{UnityEngine.Object.DestroyImmediate(temporary);}
    }
}















