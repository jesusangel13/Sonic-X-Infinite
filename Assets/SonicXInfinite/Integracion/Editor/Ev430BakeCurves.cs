using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
[InitializeOnLoad] public static class Ev430BakeCurves {
 const string F=Ev430ImportSetup.Folder,Q=Ev430ImportSetup.Requests;
 static Ev430BakeCurves(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Q+"ev430_curves.request"))return;File.Delete(Q+"ev430_curves.request");try{Build();File.WriteAllText(Q+"ev430_curves.done","OK");}catch(Exception e){File.WriteAllText(Q+"ev430_curves.done",e.ToString());Debug.LogException(e);}}
 public static Ev430CurveSet Build(){
  var clip=AssetDatabase.LoadAllAssetsAtPath(Ev430ImportSetup.Model).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__preview__"));
  var data=AssetDatabase.LoadAssetAtPath<Ev430CurveSet>(F+"Datos/Curvas_originales.asset");if(!data){data=ScriptableObject.CreateInstance<Ev430CurveSet>();AssetDatabase.CreateAsset(data,F+"Datos/Curvas_originales.asset");}
  var rows=new Dictionary<string,Ev430TransformCurves>();var props=new List<Ev430PropertyCurve>();
  bool Dynamic(AnimationCurve c){var keys=c.keys;return keys.Any(k=>k.value!=keys[0].value);}
  foreach(var binding in AnimationUtility.GetCurveBindings(clip)){
   var curve=AnimationUtility.GetEditorCurve(clip,binding);if(curve==null||curve.length==0)continue;
   var originalKeys=curve.keys;if(originalKeys.All(k=>k.value==originalKeys[0].value))curve=AnimationCurve.Constant(0,clip.length,originalKeys[0].value);
   if(binding.type==typeof(Transform)){
    if(!rows.TryGetValue(binding.path,out var row)){row=new Ev430TransformCurves{path=binding.path};rows.Add(binding.path,row);}
    switch(binding.propertyName){case "m_LocalPosition.x":row.px=curve;break;case "m_LocalPosition.y":row.py=curve;break;case "m_LocalPosition.z":row.pz=curve;break;case "m_LocalRotation.x":row.qx=curve;break;case "m_LocalRotation.y":row.qy=curve;break;case "m_LocalRotation.z":row.qz=curve;break;case "m_LocalRotation.w":row.qw=curve;break;case "m_LocalScale.x":row.sx=curve;break;case "m_LocalScale.y":row.sy=curve;break;case "m_LocalScale.z":row.sz=curve;break;default:File.AppendAllText(Q+"unhandled-curves.txt",binding.path+" "+binding.propertyName+"\n");break;}
    row.animated|=Dynamic(curve);
   }else props.Add(new Ev430PropertyCurve{path=binding.path,type=binding.type.Name,property=binding.propertyName,curve=curve,animated=Dynamic(curve)});
  }
  data.originalClip=clip;data.transforms=rows.Values.ToArray();data.properties=props.ToArray();data.duration=clip.length;data.sourceOffset=0;
  EditorUtility.SetDirty(data);AssetDatabase.SaveAssets();
  var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Ev430ImportSetup.Model));model.hideFlags=HideFlags.HideAndDontSave;foreach(var a in model.GetComponentsInChildren<Animator>(true))a.enabled=false;
  foreach(var cam in model.GetComponentsInChildren<Camera>(true))cam.enabled=false;
  var rig=model.AddComponent<Ev430CurveRig>();rig.data=data;
  var report=new System.Text.StringBuilder($"Transforms={rows.Count}; dynamic={rows.Values.Count(r=>r.animated)}; properties={props.Count}\n");
  foreach(float time in new[]{0f,1f/30,80f/30,81f/30,435f/30,436f/30}){
   rig.Evaluate(time,true);
   foreach(var c in model.GetComponentsInChildren<Camera>(true).Where(c=>c.name=="Camera_01_Original"))report.AppendLine($"CAM t={time} pos={c.transform.position} forward={c.transform.forward} up={c.transform.up} sensor={c.sensorSize} focal={c.focalLength} fov={c.fieldOfView}");
   var car=model.GetComponentsInChildren<MeshRenderer>(true).First(r=>r.name=="ev_obj_taxi.005");var points=car.GetComponent<MeshFilter>().sharedMesh.vertices.Select(v=>car.transform.TransformPoint(v));
   File.WriteAllText(Q+"taxi_"+Mathf.RoundToInt(time*30)+".json","["+string.Join(",",points.Select(v=>"["+v.x.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+","+v.y.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+","+v.z.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+"]"))+"]");
  }
  foreach(var material in model.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())report.AppendLine($"MAT {material.name} texture={(material.mainTexture?material.mainTexture.name:"NONE")} path={(material.mainTexture?AssetDatabase.GetAssetPath(material.mainTexture):"")}");
  UnityEngine.Object.DestroyImmediate(model);File.WriteAllText(Q+"ev430_curves_audit.txt",report.ToString());return data;
 }
}

