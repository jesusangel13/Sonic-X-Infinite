using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SirLancelotShadow;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.GoalRing;
[InitializeOnLoad] public static class LancelotBossAudit {
 public const string Report="Backups/LancelotBoss_20261020_before_combat";
 static LancelotBossAudit(){EditorApplication.update+=Requested;}
 static void Requested(){if(File.Exists(Report+"/audit.request")&&!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling){File.Delete(Report+"/audit.request");Run();}}
 [MenuItem("Sir Lancelot/Combate/Inspeccionar recursos")]
 public static void Run(){
  var s=new StringBuilder();
  EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/radicalHigh.unity");
  foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(r=>r.name.Contains("S39")||r.name.Contains("S38")||r.name.Contains("S40")))s.AppendLine("ROAD "+r.name+" "+r.bounds);
  foreach(var g in Object.FindObjectsByType<GoalRing>(FindObjectsInactive.Include,FindObjectsSortMode.None))s.AppendLine("GOAL "+g.name+" pos="+g.transform.position);
  foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None))s.AppendLine("CAM "+c.name+" "+c.transform.position);
  foreach(var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(a.clip)s.AppendLine("AUDIO "+a.name+" "+AssetDatabase.GetAssetPath(a.clip)+" loop="+a.loop);
  var p=PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Characters/SirLancelotShadow/Prefabs/SirLancelotShadow.prefab")) as GameObject;
  var appearance=p.GetComponent<LancelotAppearance>();
  foreach(var t in p.GetComponentsInChildren<Transform>(true).Where(t=>t.name.ToLower().Contains("spine")||t.name.ToLower().Contains("hand")||t.name.ToLower().Contains("sword")))s.AppendLine("BONE "+t.name+" parent="+t.parent.name+" local="+t.localPosition+" rotation="+t.localEulerAngles+" scale="+t.lossyScale);
  foreach(var e in AssetDatabase.LoadAssetAtPath<LancelotAnimationLibrary>("Assets/Source/Characters/SirLancelotShadow/Animation/LancelotAnimationLibrary.asset").entries)s.AppendLine("CLIP "+e.label+" "+e.clip.length+" loop="+e.clip.isLooping);
  foreach(var id in AssetDatabase.FindAssets("t:AudioClip")){var path=AssetDatabase.GUIDToAssetPath(id);if(new[]{"boost","sword","spear","defeat","gameover","death","wing","energy","impact","ring"}.Any(k=>path.ToLower().Contains(k)))s.AppendLine("SFX "+path);}
  File.WriteAllText(Report+"/boss-audit.txt",s.ToString());
  Object.DestroyImmediate(p);
  if(Application.isBatchMode)EditorApplication.Exit(0);
 }
}
