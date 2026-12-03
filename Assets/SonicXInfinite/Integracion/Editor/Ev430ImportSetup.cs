using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad] public static class Ev430ImportSetup {
 public const string Folder="Assets/SonicXInfinite/Integracion/Cinematicas/ev430/";
 public const string Model=Folder+"Modelo/ev430.fbx";
 public const string Requests="Logs/SilverIntro3D_20261113/";
 static Ev430ImportSetup(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Requests+"ev430_import.request"))return;File.Delete(Requests+"ev430_import.request");try{Run();File.WriteAllText(Requests+"ev430_import.done","OK");}catch(Exception e){File.WriteAllText(Requests+"ev430_import.done",e.ToString());Debug.LogException(e);}}
 static void Run(){
  if(Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/SurgeEngine-main/SurgeEngine-main/Assets")throw new Exception("Proyecto equivocado.");
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new Exception("La escena actual no es jefe.");
  if(scene.isDirty)EditorSceneManager.SaveScene(scene);
  Directory.CreateDirectory(Requests+"Before3D");if(!File.Exists(Requests+"Before3D/jefe.before.unity"))File.Copy(scene.path,Requests+"Before3D/jefe.before.unity");
  var imp=(ModelImporter)AssetImporter.GetAtPath(Model);if(imp==null){AssetDatabase.ImportAsset(Model,ImportAssetOptions.ForceSynchronousImport);imp=(ModelImporter)AssetImporter.GetAtPath(Model);}
  imp.animationType=ModelImporterAnimationType.Generic;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.optimizeGameObjects=false;imp.importAnimation=true;imp.importCameras=true;imp.importLights=false;imp.animationCompression=ModelImporterAnimationCompression.Off;imp.resampleCurves=true;imp.isReadable=true;
  imp.importBlendShapes=true;imp.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;imp.importNormals=ModelImporterNormals.Import;imp.SaveAndReimport();
  var root=AssetDatabase.LoadAssetAtPath<GameObject>(Model);var clips=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
  var report=new System.Text.StringBuilder($"Project={Application.dataPath}\nScale={imp.globalScale} fileScale={imp.fileScale}\n");
  foreach(var take in imp.defaultClipAnimations)report.AppendLine($"TAKE {take.name} {take.firstFrame}..{take.lastFrame}");
  foreach(var clip in clips){var bindings=AnimationUtility.GetCurveBindings(clip);float min=float.PositiveInfinity,max=0;foreach(var bind in bindings){var curve=AnimationUtility.GetEditorCurve(clip,bind);if(curve.length>0){min=Mathf.Min(min,curve.keys[0].time);max=Mathf.Max(max,curve.keys[^1].time);}}report.AppendLine($"CLIP {clip.name}; length={clip.length}; fps={clip.frameRate}; firstKey={min}; lastKey={max}; curves={bindings.Length}");foreach(var b in bindings.Where(b=>b.path.Contains("Camera_01")).Take(8))report.AppendLine("CAM_BIND "+b.path+" "+b.propertyName);}
  foreach(var c in root.GetComponentsInChildren<Camera>(true))report.AppendLine($"CAM {c.name}; localPos={c.transform.localPosition}; localEuler={c.transform.localEulerAngles}; FOV={c.fieldOfView}; near={c.nearClipPlane}; far={c.farClipPlane}");
  foreach(var r in root.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.Contains("chr_Sonic")||r.name.Contains("chr_Silver")))report.AppendLine($"ACTOR {r.name} type={r.GetType().Name}; materials={string.Join(",",r.sharedMaterials.Select(m=>m?m.name:"none"))}");
  report.AppendLine("Renderers="+root.GetComponentsInChildren<Renderer>(true).Length);
  File.WriteAllText(Requests+"ev430_import_audit.txt",report.ToString());
 }
}

