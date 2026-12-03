using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
[InitializeOnLoad] public static class ShadowUnityAudit {
 public const string Root="Assets/Source/Characters/SirLancelotShadow";
 static ShadowUnityAudit(){EditorApplication.delayCall+=Run;}
 static void Run(){var request=ShadowBaseline.Backup+"/audit.request";if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request))return;File.Delete(request);
  try{var b=new StringBuilder();foreach(var path in Directory.GetFiles(Root,"*.fbx",SearchOption.AllDirectories)){
   var p=path.Replace('\\','/');var go=AssetDatabase.LoadAssetAtPath<GameObject>(p);var m=(ModelImporter)AssetImporter.GetAtPath(p);
   if(!m){b.AppendLine("PENDING IMPORT "+p);continue;}
   b.AppendLine("MODEL "+p+" importScale="+m.globalScale+" fileScale="+m.fileScale+" rig="+m.animationType+" root="+m.motionNodeName);
   if(!go){b.AppendLine("MISSING");continue;}
   b.AppendLine("AVATAR "+string.Join(";",AssetDatabase.LoadAllAssetsAtPath(p).OfType<Avatar>().Select(a=>a.name+" valid="+a.isValid+" human="+a.isHuman)));
   foreach(var r in go.GetComponentsInChildren<Renderer>(true).Where(x=>!x.name.StartsWith("cs_")))b.AppendLine("MESH "+r.name+" bounds="+r.bounds+" mats="+string.Join(",",r.sharedMaterials.Select(x=>x?x.name:"null")));
   foreach(var c in AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().Where(x=>!x.name.StartsWith("__preview__")))b.AppendLine("CLIP "+c.name+" seconds="+c.length+" fps="+c.frameRate+" bindings="+AnimationUtility.GetCurveBindings(c).Length+" first="+string.Join(";",AnimationUtility.GetCurveBindings(c).Take(3).Select(x=>x.path+":"+x.propertyName)));
   if(p.Contains("Prepared/SirLancelot_reference"))foreach(var t in go.GetComponentsInChildren<Transform>(true))b.AppendLine("HIER "+AnimationUtility.CalculateTransformPath(t,go.transform)+" p="+t.localPosition+" r="+t.localEulerAngles+" s="+t.localScale);
  }File.WriteAllText(ShadowBaseline.Backup+"/unity-import-audit.txt",b.ToString());Debug.Log("SHADOW UNITY AUDIT COMPLETE");}catch(Exception e){File.WriteAllText(ShadowBaseline.Backup+"/unity-audit-error.txt",e.ToString());Debug.LogException(e);}
 }
}
