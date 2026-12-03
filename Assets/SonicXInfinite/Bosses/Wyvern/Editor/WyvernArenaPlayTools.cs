using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using SonicXInfinite.Wyvern;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class WyvernArenaPlayTools
{
    static double statusAfter;
    static WyvernArenaPlayTools(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        string root=WyvernArenaBuilder.Log;if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(EditorApplication.timeSinceStartup>statusAfter){statusAfter=EditorApplication.timeSinceStartup+2;var b=Object.FindFirstObjectByType<WyvernBattleManager>();File.WriteAllText(root+"editor_status.txt","Play="+EditorApplication.isPlaying+" Pause="+EditorApplication.isPaused+" State="+(b?b.State.ToString():"sin arena")+" HP="+(b?b.boss.Health:0)+" Rings="+(b?b.Rings:0)+" test="+(b&&b.GetComponent<WyvernArenaVerification>()));}
        if(File.Exists(root+"play.request")&&!EditorApplication.isPlayingOrWillChangePlaymode){File.Delete(root+"play.request");EditorSceneManager.OpenScene(WyvernArenaBuilder.ScenePath);typeof(EditorApplication).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)?.Invoke(null,null);EditorApplication.isPlaying=true;}
        if(File.Exists(root+"verify.request")&&EditorApplication.isPlaying){File.Delete(root+"verify.request");var b=Object.FindFirstObjectByType<WyvernBattleManager>();if(b){var test=b.gameObject.AddComponent<WyvernArenaVerification>();test.b=b;}}
        if(File.Exists(root+"stop.request")){File.Delete(root+"stop.request");if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;}
        if(File.Exists(root+"capture.request")&&EditorApplication.isPlaying){File.Delete(root+"capture.request");ScreenCapture.CaptureScreenshot(root+"Arena_Play.png");}
        if(File.Exists(root+"lighting.request")&&EditorApplication.isPlaying){File.Delete(root+"lighting.request");var camera=Camera.main;var hd=UnityEngine.Rendering.HighDefinition.HDCamera.GetOrCreate(camera);var e=hd.volumeStack.GetComponent<UnityEngine.Rendering.HighDefinition.Exposure>();File.WriteAllText(root+"lighting_diagnostic.txt","Camera "+camera.name+" Exposure enabled "+hd.frameSettings.IsEnabled(UnityEngine.Rendering.HighDefinition.FrameSettingsField.ExposureControl)+" postprocess "+hd.frameSettings.IsEnabled(UnityEngine.Rendering.HighDefinition.FrameSettingsField.Postprocess)+" exposure value "+e.fixedExposure.value+" mode "+e.mode.value+"\n"+string.Join("\n",Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsSortMode.None).Select(v=>v.name+" priority "+v.priority+" layer "+v.gameObject.layer)));}
        if(File.Exists(root+"inspect.request")&&EditorApplication.isPlaying){File.Delete(root+"inspect.request");var b=Object.FindFirstObjectByType<WyvernBattleManager>();var text=new System.Text.StringBuilder();foreach(var a in new[]{b.visuals.Animator,b.boss.animator}){text.AppendLine(a.name+" avatar "+(a.avatar?a.avatar.isValid.ToString():"null")+" speed "+a.speed+" state "+a.GetCurrentAnimatorStateInfo(0).normalizedTime);foreach(var t in a.GetComponentsInChildren<Transform>())text.AppendLine("BONE "+AnimationUtility.CalculateTransformPath(t,a.transform));foreach(var c in a.GetCurrentAnimatorClipInfo(0)){text.AppendLine("CLIP "+c.clip.name+" length "+c.clip.length+" loop "+c.clip.isLooping);foreach(var curve in AnimationUtility.GetCurveBindings(c.clip))text.AppendLine(curve.path+" : "+curve.propertyName);}}File.WriteAllText(root+"animation_diagnostic.txt",text.ToString());}
    }
}

