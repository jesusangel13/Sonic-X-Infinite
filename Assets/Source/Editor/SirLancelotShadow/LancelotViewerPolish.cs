using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SirLancelotShadow;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor.Animations;
[InitializeOnLoad]public static class LancelotViewerPolish {
 static LancelotViewerPolish(){EditorApplication.delayCall+=Run;}
 static void Run(){var req=ShadowBaseline.Backup+"/polish.request";if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(req))return;File.Delete(req);
  if(SceneManager.GetActiveScene().path!=LancelotSetup.ScenePath)EditorSceneManager.OpenScene(LancelotSetup.ScenePath);
  var p=Object.FindFirstObjectByType<LancelotPreviewPanel>();p.previewCamera=Object.FindFirstObjectByType<Camera>();
  p.previewCamera.rect=new Rect(.3f,0,.7f,1);p.previewCamera.fieldOfView=29;
  var center=p.character.transform.position+Vector3.up*.85f;p.previewCamera.transform.position=center+Quaternion.Euler(-12,25,0)*Vector3.forward*5.3f;p.previewCamera.transform.LookAt(center);
  foreach(var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type==LightType.Directional){light.lightUnit=LightUnit.Lux;light.intensity=light.name.Contains("key")?18000:8000;}
  var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(LancelotSetup.Root+"/Scenes/PreviewLighting.asset");
  T Component<T>()where T:VolumeComponent{if(profile.TryGet<T>(out var found))return found;var v=profile.Add<T>();AssetDatabase.AddObjectToAsset(v,profile);return v;}
  var exposure=Component<Exposure>();exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(9.2f);
  var env=Component<VisualEnvironment>();env.skyType.Override((int)SkyType.Gradient);
  var sky=Component<GradientSky>();sky.top.Override(new Color(.08f,.12f,.2f));sky.middle.Override(new Color(.25f,.3f,.4f));sky.bottom.Override(new Color(.05f,.07f,.1f));sky.exposure.Override(1);
  foreach(var c in profile.components)EditorUtility.SetDirty(c);EditorUtility.SetDirty(profile);
  // Standalone clip assets keep the controller independent of duplicate FBX meshes.
  var library=p.library;System.IO.Directory.CreateDirectory(LancelotSetup.Root+"/Animation/Clips");
  var replacements=new System.Collections.Generic.Dictionary<Motion,Motion>();
  foreach(var e in library.entries){var path=LancelotSetup.Root+"/Animation/Clips/"+e.label+".anim";var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(!clip){clip=Object.Instantiate(e.clip);clip.name=e.label;AssetDatabase.CreateAsset(clip,path);}replacements[e.clip]=clip;e.clip=clip;}
  var controller=(AnimatorController)p.character.animator.runtimeAnimatorController;
  void Remap(AnimatorStateMachine sm){foreach(var s in sm.states)if(s.state.motion&&replacements.TryGetValue(s.state.motion,out var c)){s.state.motion=c;EditorUtility.SetDirty(s.state);}foreach(var child in sm.stateMachines)Remap(child.stateMachine);}
  Remap(controller.layers[0].stateMachine);EditorUtility.SetDirty(controller);EditorUtility.SetDirty(library);
  EditorUtility.SetDirty(p);EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("SHADOW VIEWER POLISH SAVED");
 }
}
