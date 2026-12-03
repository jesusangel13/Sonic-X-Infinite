using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;

[InitializeOnLoad]
public static class LoopCameraSetup
{
    static LoopCameraSetup(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(LoopCameraAudit.Folder+"/setup.request"))return;
        File.Delete(LoopCameraAudit.Folder+"/setup.request");
        try{Build();}catch(Exception e){File.WriteAllText(LoopCameraAudit.Folder+"/setup-result.txt",e.ToString());Debug.LogException(e);}
    }
    static Transform Marker(string name,Transform parent,Vector3 position,Quaternion rotation)
    {var t=new GameObject(name).transform;t.SetParent(parent,true);t.SetPositionAndRotation(position,rotation);return t;}
    static void Build()
    {
        EditorSceneManager.OpenScene(LoopCameraAudit.Scene);
        if(GameObject.Find("Radical Highway — Loop Cameras"))
        {
            foreach(var pan in UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None))
            {
                var box=pan.volume.GetComponent<BoxCollider>();if(!box)box=pan.volume.gameObject.AddComponent<BoxCollider>();
                box.isTrigger=true;box.enabled=false;
            }
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());return;
        }
        var meshes=UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(m=>m.name.Contains("_Loop_")&&m.name.EndsWith("_Asfalto")&&!m.name.StartsWith("COL_")).OrderBy(m=>m.name).ToArray();
        var root=new GameObject("Radical Highway — Loop Cameras").transform;
        var log=new StringBuilder();Physics.SyncTransforms();
        foreach(var mesh in meshes)
        {
            var vertices=mesh.sharedMesh.vertices;
            var first=mesh.transform.TransformPoint(vertices[0]);var second=mesh.transform.TransformPoint(vertices[1]);
            var bounds=mesh.GetComponent<Renderer>().bounds;
            var direction=bounds.size.x>bounds.size.z?Vector3.right*Mathf.Sign(second.x-first.x):Vector3.forward*Mathf.Sign(second.z-first.z);
            var side=Vector3.Cross(direction,Vector3.up);
            var entry=first+side*6;entry.y=Mathf.Round(entry.y);
            float radius=Mathf.Round((bounds.max.y-entry.y)*.5f);
            var tr=Marker(mesh.name.Replace("_Asfalto"," — Cámara"),root,entry,Quaternion.identity);
            var pan=tr.gameObject.AddComponent<RadicalLoopCamera>();pan.radius=radius;
            pan.entrance=Marker("Entrada — dirección válida",tr,entry,Quaternion.LookRotation(direction));
            pan.exit=Marker("Salida",tr,entry+side*22+direction*32,Quaternion.LookRotation(direction));
            pan.cameraAnchor=Marker("Centro de encuadre",tr,entry+side*11,Quaternion.identity);
            pan.approachDistance=Mathf.Max(48,radius*1.8f);pan.exitDistance=32;
            // Search authored, static viewpoints against the real colliders; no road is edited.
            int bestBlocked=int.MaxValue;float bestScore=float.MaxValue;
            for(int s=-1;s<=1;s+=2)foreach(float yaw in new[]{-.35f,0,.35f})foreach(float distance in new[]{radius*1.65f,radius*2.1f,radius*2.6f})foreach(float height in new[]{radius*.5f,radius*.85f})
            {
                var view=(side*s+direction*yaw).normalized;var eye=pan.cameraAnchor.position+view*distance+Vector3.up*height;
                if(Physics.CheckSphere(eye,.65f,1,QueryTriggerInteraction.Ignore))continue;
                int blocked=0;
                for(int i=0;i<24;i++)
                {
                    float t=i/23f,a=t*Mathf.PI*2;
                    var target=entry+direction*(radius*Mathf.Sin(a))+Vector3.up*(radius*(1-Mathf.Cos(a)))+side*(22*t*t*(3-2*t));
                    var inward=direction*(-Mathf.Sin(a))+Vector3.up*Mathf.Cos(a);
                    target+=inward*1.3f;
                    if(Physics.Linecast(eye,target,out var hit,1,QueryTriggerInteraction.Ignore)&&Vector3.Distance(hit.point,target)>1.8f)blocked++;
                }
                float score=blocked*10000+distance+Mathf.Abs(yaw)*10;
                if(score>=bestScore)continue;
                bestScore=score;bestBlocked=blocked;pan.followDistance=distance;pan.viewDirection=view;pan.cameraHeight=height;
            }
            var so=new SerializedObject(pan);var data=so.FindProperty("data");data.FindPropertyRelative("fov").floatValue=55;
            data.FindPropertyRelative("easeTimeEnter").floatValue=1;data.FindPropertyRelative("easeTimeLeave").floatValue=1.1f;so.ApplyModifiedPropertiesWithoutUndo();
            var volumeObject=new GameObject("Native camera volume registration");volumeObject.transform.SetParent(tr,false);
            var dormantBox=volumeObject.AddComponent<BoxCollider>();dormantBox.isTrigger=true;dormantBox.enabled=false;
            var volume=volumeObject.AddComponent<ChangeVolumeCamera>();var vs=new SerializedObject(volume);
            vs.FindProperty("target").objectReferenceValue=pan;vs.FindProperty("priority").intValue=20;
            vs.FindProperty("easeTimeEnter").floatValue=1;vs.FindProperty("easeTimeLeave").floatValue=1.1f;vs.ApplyModifiedPropertiesWithoutUndo();pan.volume=volume;
            var zone=new GameObject("Zona de entrada y recorrido",typeof(BoxCollider),typeof(RadicalLoopCameraZone));zone.transform.SetParent(tr,false);
            var box=zone.GetComponent<BoxCollider>();box.isTrigger=true;
            var broad=bounds; broad.Encapsulate(entry-direction*(pan.approachDistance+8));broad.Encapsulate(entry+direction*(radius+40)+side*22);
            broad.Expand(new Vector3(12,18,12));box.center=broad.center-entry;box.size=broad.size;
            pan.traversalZone=box;zone.GetComponent<RadicalLoopCameraZone>().cameraPan=pan;
            log.AppendLine(mesh.name+" entry="+entry+" heading="+direction+" radius="+radius+" distance="+pan.followDistance+" eye="+(pan.cameraAnchor.position+pan.viewDirection*pan.followDistance+Vector3.up*pan.cameraHeight)+" blockedSamples="+bestBlocked+"/24");
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        File.WriteAllText(LoopCameraAudit.Folder+"/setup-result.txt",log.ToString());
    }
}
