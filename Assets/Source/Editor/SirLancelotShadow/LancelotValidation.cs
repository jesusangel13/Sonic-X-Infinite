using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SirLancelotShadow;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class LancelotValidation {
 const string B=ShadowBaseline.Backup;
 static bool armed,started;
 static LancelotPreviewPanel panel;
 static double began,clipStart;
 static int index=-1,samples;
 static bool captured;
 static Vector3 rootPosition,visualPosition;
 static Quaternion[] firstRotations;
 static float maxPoseDelta;
 static Transform[] bones;
 static StringBuilder report;
 static List<string> errors=new List<string>();
 static LancelotValidation(){EditorApplication.delayCall+=()=>EditorApplication.delayCall+=Requested;EditorApplication.playModeStateChanged+=State;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(B+"/validate.request"))return;File.Delete(B+"/validate.request");
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=LancelotSetup.ScenePath)EditorSceneManager.OpenScene(LancelotSetup.ScenePath);
  report=new StringBuilder("Sir Lancelot validation in Unity Play Mode\n");errors.Clear();
  try{Assets();armed=true;started=false;EditorApplication.isPlaying=true;}catch(Exception e){File.WriteAllText(B+"/validation-failure.txt",e.ToString());Debug.LogException(e);}
 }
 static void Check(bool result,string name){report.AppendLine((result?"PASS ":"FAIL ")+name);if(!result)errors.Add(name);}
 static void Assets(){
  var lib=AssetDatabase.LoadAssetAtPath<LancelotAnimationLibrary>(LancelotSetup.Root+"/Animation/LancelotAnimationLibrary.asset");
  Check(lib&&lib.entries.Length==11,"11 actual animation entries");
  var main=AssetDatabase.LoadAssetAtPath<GameObject>(LancelotSetup.Root+"/Prefabs/SirLancelotShadow.prefab");var a=main.GetComponent<LancelotAppearance>();
  Check(a.animator.avatar&&a.animator.avatar.isValid&&!a.animator.avatar.isHuman,"valid shared Generic Avatar");Check(!a.animator.applyRootMotion,"Root Motion disabled");
  foreach(var e in lib.entries){var bindings=AnimationUtility.GetCurveBindings(e.clip);var missing=bindings.Where(b=>b.path.Length>0&&!a.animator.transform.Find(b.path)).Select(b=>b.path).Distinct().ToArray();Check(bindings.Length>0&&missing.Length==0,e.label+" bindings="+bindings.Length+" missing="+string.Join(",",missing));}
  foreach(var p in Directory.GetFiles(LancelotSetup.Root+"/Prefabs","*.prefab")){
   var go=AssetDatabase.LoadAssetAtPath<GameObject>(p);var app=go.GetComponent<LancelotAppearance>();
   Check(go.GetComponentsInChildren<Animator>(true).Length==1,Path.GetFileName(p)+" one Animator");
   Check(go.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).All(m=>m&&m.shader&&m.shader.name=="HDRP/Lit"&&(m.name=="PreviewFloor"||m.GetTexture("_BaseColorMap"))),Path.GetFileName(p)+" HDRP textures");
   Check(app.sword.transform.parent.name=="mixamorig:RightHand",Path.GetFileName(p)+" sword hand binding");
  }
 }
 static void State(PlayModeStateChange state){
  if(!armed)return;
  if(state==PlayModeStateChange.EnteredPlayMode){began=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;Application.logMessageReceived+=Log;var view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();}
  if(state==PlayModeStateChange.EnteredEditMode){EditorApplication.update-=Tick;Application.logMessageReceived-=Log;armed=false;File.WriteAllText(B+"/play-validation.txt",report.ToString());Debug.Log("SHADOW PLAY VALIDATION COMPLETE errors="+errors.Count);}
 }
 static void Log(string condition,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(condition);}
 static void Tick(){try{
  double now=EditorApplication.timeSinceStartup;if(now-began<2)return;
  if(!started){
   panel=Object.FindFirstObjectByType<LancelotPreviewPanel>();if(!panel)throw new Exception("Viewer missing in test scene");
   panel.repeat=false;panel.pause=false;panel.playbackSpeed=1;
   rootPosition=panel.character.transform.position;visualPosition=panel.character.animator.transform.position;
   bones=panel.character.animator.GetComponentsInChildren<Transform>(true);
   foreach(var config in new[]{(false,false),(false,true),(true,false),(true,true)}){
    panel.character.SetAppearance(config.Item1,config.Item2);
    Check(panel.character.HasWings==config.Item1&&panel.character.wingRenderers.All(r=>r.enabled==config.Item1)&&panel.character.sword.activeSelf==config.Item2,"appearance wings="+config.Item1+" sword="+config.Item2);
    Check(Vector3.Distance(rootPosition,panel.character.transform.position)<.00001f&&Vector3.Distance(visualPosition,panel.character.animator.transform.position)<.00001f,"appearance preserves position");
   }
   started=true;Next(now);return;
  }
  var entry=panel.library.entries[index];double elapsed=now-clipStart;
  if(elapsed>.23){
   var a=panel.character.animator;var s=a.GetCurrentAnimatorStateInfo(0);
   if(samples==0){Check(s.IsName(entry.statePath),entry.label+" entered through Animator transition");firstRotations=bones.Select(b=>b.localRotation).ToArray();}
   for(int i=0;i<bones.Length;i++)maxPoseDelta=Mathf.Max(maxPoseDelta,Quaternion.Angle(firstRotations[i],bones[i].localRotation));
   samples++;
   if(!captured&&elapsed>Math.Min(.8,entry.clip.length*.6)){
    captured=true;var name=entry.label.Replace(' ','_');ScreenCapture.CaptureScreenshot(Path.GetFullPath(B+"/Play_"+name+".png"));
    foreach(var sk in panel.character.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
     var mesh=new Mesh();sk.BakeMesh(mesh);var vertices=mesh.vertices;bool finite=vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z));
     Check(finite&&vertices.Length==sk.sharedMesh.vertexCount,entry.label+" skin "+sk.name+" finite vertices="+vertices.Length);
     report.AppendLine("RENDERER BOUNDS "+entry.label+" "+sk.name+" "+sk.bounds);Object.Destroy(mesh);
    }
   }
  }
  if(elapsed>entry.clip.length+.42f){
   Check(samples>4&&maxPoseDelta>.01f,entry.label+" moving bones maxAngle="+maxPoseDelta+" sampledFrames="+samples);
   Check(Vector3.Distance(rootPosition,panel.character.transform.position)<.0001f&&Vector3.Distance(visualPosition,panel.character.animator.transform.position)<.0001f,entry.label+" stable character origin");
   Check(panel.character.sword.transform.parent.name=="mixamorig:RightHand",entry.label+" sword remains hand child");
   if(index+1<panel.library.entries.Length)Next(now);else Finish();
  }
 }catch(Exception e){errors.Add(e.ToString());Finish();}}
 static void Next(double now){index++;samples=0;maxPoseDelta=0;captured=false;clipStart=now;panel.Play(index);report.AppendLine("START "+panel.library.entries[index].label);File.WriteAllText(B+"/play-validation-progress.txt",report.ToString());}
 static void Finish(){report.AppendLine("ERRORS "+errors.Count+"\n"+string.Join("\n",errors));File.WriteAllText(B+"/play-validation.txt",report.ToString());EditorApplication.update-=Tick;Application.logMessageReceived-=Log;EditorApplication.isPlaying=false;}
}
