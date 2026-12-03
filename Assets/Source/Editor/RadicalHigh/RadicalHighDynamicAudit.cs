using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDynamicAudit
{
 static RadicalHighDynamicAudit(){EditorApplication.delayCall+=Run;}
 static void Run()
 {
  string folder=RadicalHighDynamicSetup.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/audit.request"))return;File.Delete(folder+"/audit.request");var text=new StringBuilder();
  var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();var road=director.roads.sectors.First(r=>r.name.StartsWith("S01_"));road.Prepare();
  // Keep the optional rail corridor clear; the roadside barrier remains before its entrance.
  foreach(var s in Object.FindObjectsByType<RadicalHighDestructionSequence>().Where(s=>s.kind==RadicalHighDestructionSequence.DestructionKind.Barricade))
  {
   int n=director.roads.Nearest(s.transform.position,out float along,out _);if(director.roads.sectors[n].name.StartsWith("S01_")&&along>50){var p=road.Sample(30,out var h);s.transform.SetPositionAndRotation(p+Vector3.Cross(Vector3.up,h).normalized*4.5f,Quaternion.LookRotation(h));PrefabUtility.RecordPrefabInstancePropertyModifications(s.transform);}
   text.AppendLine("Barrier "+s.name+" fragments="+s.fragments.Length+" health="+new SerializedObject(s.GetComponent<RadicalHighDestructible>()).FindProperty("health").intValue);
  }
  var transforms=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None);text.AppendLine("Missing scene scripts="+transforms.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)));text.AppendLine("Invalid mesh colliders="+Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Include,FindObjectsSortMode.None).Count(c=>!c.sharedMesh));
  foreach(var d in Object.FindObjectsByType<RadicalHighDestructible>())text.AppendLine("Damage object "+d.name+" sequence="+(d.GetComponent<RadicalHighDestructionSequence>()?d.GetComponent<RadicalHighDestructionSequence>().kind.ToString():"LEGACY"));
  var groups=GameObject.Find("Native Ring Triplets").transform.Cast<Transform>().ToArray();text.AppendLine("Native ring groups="+groups.Length+" wrong group sizes="+groups.Count(g=>g.childCount!=3));
  text.AppendLine("Street lamps="+transforms.Count(t=>t.name.StartsWith("Supplied Street Lamp "))+" utility cables="+transforms.Count(t=>t.name.StartsWith("Suspended Utility Cable ")));
  foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet)){var d=a.GetComponent<RadicalHighDestructible>();text.AppendLine("Helicopter "+a.name+" authored hits="+new SerializedObject(d).FindProperty("health").intValue+" targets="+a.GetComponent<RadicalHighDestructionSequence>().buildingTargets.Length);}
  EditorSceneManager.MarkSceneDirty(director.gameObject.scene);EditorSceneManager.SaveScene(director.gameObject.scene);
  // Consolidate only the project's related editor utilities, through AssetDatabase.
  string target="Assets/Source/Editor/RadicalHigh";if(!AssetDatabase.IsValidFolder(target))AssetDatabase.CreateFolder("Assets/Source/Editor","RadicalHigh");
  foreach(var file in Directory.GetFiles("Assets/Source/Editor","RadicalHigh*.cs"))
  {
   string from=file.Replace('\\','/'),to=target+"/"+Path.GetFileName(file);var guid=AssetDatabase.AssetPathToGUID(from);string error=AssetDatabase.MoveAsset(from,to);text.AppendLine("MOVE "+from+" -> "+to+" guid="+guid+" preserved="+(guid==AssetDatabase.AssetPathToGUID(to))+" error="+error);
  }
  File.WriteAllText(folder+"/asset-audit.txt",text.ToString());AssetDatabase.SaveAssets();
 }
}
