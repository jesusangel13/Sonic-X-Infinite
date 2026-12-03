using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class LancelotRaceAudit {
 public const string Reports="Backups/LancelotRace_20261020_before_race";
 public const string Root="Assets/Source/Characters/SirLancelotShadow/Race";
 static LancelotRaceAudit(){EditorApplication.update+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||!File.Exists(Reports+"/audit.request"))return;File.Delete(Reports+"/audit.request");Run();}
 public static void Run(){
  var active=SceneManager.GetActiveScene();
  if(active.path!=LancelotBossSetup.Scene){if(active.isDirty)EditorSceneManager.SaveScene(active,Reports+"/"+active.name+"_unsaved_before_race.unity",true);EditorSceneManager.OpenScene(LancelotBossSetup.Scene);}
  var s=new StringBuilder();var view=SceneView.lastActiveSceneView;var roads=Object.FindAnyObjectByType<RadicalHighRoadNetwork>();
  if(view){s.AppendLine("VIEW pivot="+view.pivot+" cam="+view.camera.transform.position+" dir="+view.camera.transform.forward+" size="+view.size);foreach(var y in new[]{.35f,.5f,.7f}){var ray=view.camera.ViewportPointToRay(new Vector3(.5f,y,0));if(Physics.Raycast(ray,out var h,30000,1,QueryTriggerInteraction.Ignore)){s.AppendLine("VIEW_HIT "+y+" "+h.collider.name+" "+h.point);if(roads){int n=roads.Nearest(h.point,out float d,out float e);s.AppendLine("NEAREST "+n+" "+roads.sectors[n].name+" along="+d+" error="+e);}}}}
  if(roads)for(int i=0;i<roads.sectors.Length;i++){var r=roads.sectors[i];r.Prepare();s.AppendLine("SECTOR "+i+" "+r.name+" length="+r.Length+" first="+r.points.First()+" last="+r.points.Last()+" next="+roads.Connected(i,true));}
  foreach(var p in Object.FindObjectsByType<DashPanel>()){var so=new SerializedObject(p);s.AppendLine("PANEL "+p.name+" "+p.transform.position+" speed="+so.FindProperty("speed").floatValue);}
  string fbx=Root+"/SpinDash/spindash.fbx";
  foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(fbx))if(asset is AnimationClip clip){s.AppendLine("CLIP "+clip.name+" duration="+clip.length+" frames="+clip.frameRate);foreach(var b in AnimationUtility.GetCurveBindings(clip).Where(b=>b.path.Contains("Sphere")||b.path.Contains("shadow")||b.path.Count(c=>c=='/')<2))s.AppendLine("BIND "+b.path+" "+b.propertyName);}
  var model=AssetDatabase.LoadAssetAtPath<GameObject>(fbx);if(model)foreach(var t in model.GetComponentsInChildren<Transform>(true))s.AppendLine("FBX "+t.name+" parent="+(t.parent?t.parent.name:"")+" pos="+t.localPosition+" scale="+t.localScale+" renderer="+t.GetComponent<Renderer>());
  File.WriteAllText(Reports+"/race-audit.txt",s.ToString());
 }
}
