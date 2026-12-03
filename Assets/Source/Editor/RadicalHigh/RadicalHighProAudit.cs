using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
[InitializeOnLoad]
public static class RadicalHighProAudit
{
 public const string Folder="Backups/RadicalHigh_20261020_before_cyberpunk_spanish";
 static RadicalHighProAudit(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/audit.request"))return;File.Delete(Folder+"/audit.request");try{
 var scene=SceneManager.GetActiveScene();EditorSceneManager.SaveScene(scene,Folder+"/radicalHigh.saved-current.unity",true);
 var b=new StringBuilder();b.AppendLine("SCENE "+scene.path);
 foreach(var camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None))b.AppendLine("CAMERA "+camera.name+" "+EditorJsonUtility.ToJson(camera)+" TRANSFORM "+EditorJsonUtility.ToJson(camera.transform));
 var roads=UnityEngine.Object.FindAnyObjectByType<RadicalHighRoadNetwork>();foreach(var road in roads.sectors)road.Prepare();foreach(var s in roads.sectors)b.AppendLine("ROAD "+s.name+" "+JsonUtility.ToJson(s));
 foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(t=>t.name.Contains("Tower")||t.name.Contains("Asia")||t.name.Contains("Optional"))) {var r=t.GetComponentsInChildren<Renderer>();if(r.Length>0){var bounds=r[0].bounds;foreach(var rr in r)bounds.Encapsulate(rr.bounds);b.AppendLine("BUILDING "+t.name+" position="+t.position.ToString("F2")+" bounds="+bounds+" meshes="+string.Join(",",t.GetComponentsInChildren<MeshFilter>().Select(f=>AssetDatabase.GetAssetPath(f.sharedMesh)).Distinct()));}}
 File.WriteAllText(Folder+"/scene-before.txt",b.ToString());
 b.Clear();foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Source/")&&(p.EndsWith(".prefab")||p.EndsWith(".unity")||p.EndsWith(".asset")))){
 if(!File.Exists(path))continue;var text=File.ReadAllText(path);foreach(var line in text.Split('\n').Where(l=>l.Contains("m_text:")||l.Contains("DisplayName:")||l.Contains("sceneName:")))b.AppendLine(path+" "+line.Trim());}
 File.WriteAllText(Folder+"/ui-before.txt",b.ToString());Debug.Log("PRO AUDIT COMPLETE");
 }catch(Exception e){File.WriteAllText(Folder+"/audit-error.txt",e.ToString());Debug.LogException(e);}}
}

