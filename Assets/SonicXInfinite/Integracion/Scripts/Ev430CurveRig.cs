using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent] public sealed class Ev430CurveRig:MonoBehaviour,ITimeControl {
  public Ev430CurveSet data;Transform[] targets;Component[] properties;bool initialized;
  void Initialize(){if(initialized)return;initialized=true;targets=new Transform[data.transforms.Length];for(int i=0;i<targets.Length;i++)targets[i]=string.IsNullOrEmpty(data.transforms[i].path)?transform:transform.Find(data.transforms[i].path);
   properties=new Component[data.properties.Length];for(int i=0;i<properties.Length;i++){var row=data.properties[i];var t=string.IsNullOrEmpty(row.path)?transform:transform.Find(row.path);if(t)properties[i]=row.type=="Camera"?(Component)t.GetComponent<Camera>():row.type=="SkinnedMeshRenderer"?t.GetComponent<SkinnedMeshRenderer>():null;}
  }
  static float Value(AnimationCurve c,float t,float fallback)=>c!=null&&c.length>0?c.Evaluate(t):fallback;
  public void Evaluate(float time,bool force=false){Initialize();float t=Mathf.Clamp(time+data.sourceOffset,0,data.duration);
   for(int i=0;i<targets.Length;i++){var tr=targets[i];var row=data.transforms[i];if(!tr||(!force&&!row.animated))continue;
    var p=tr.localPosition;var q=tr.localRotation;var s=tr.localScale;
    p=new Vector3(Value(row.px,t,p.x),Value(row.py,t,p.y),Value(row.pz,t,p.z));q=new Quaternion(Value(row.qx,t,q.x),Value(row.qy,t,q.y),Value(row.qz,t,q.z),Value(row.qw,t,q.w));s=new Vector3(Value(row.sx,t,s.x),Value(row.sy,t,s.y),Value(row.sz,t,s.z));
    tr.SetLocalPositionAndRotation(p,Quaternion.Normalize(q));tr.localScale=s;
   }
   for(int i=0;i<properties.Length;i++){var target=properties[i];var row=data.properties[i];if(!target||(!force&&!row.animated))continue;float v=row.curve.Evaluate(t);
    if(target is Camera c){switch(row.property){case "m_FocalLength":c.focalLength=v;break;case "m_FocusDistance":c.focusDistance=v;break;case "field of view":case "m_FieldOfView":c.fieldOfView=v;break;case "m_LensShift.x":var shift=c.lensShift;shift.x=v;c.lensShift=shift;break;case "m_LensShift.y":shift=c.lensShift;shift.y=v;c.lensShift=shift;break;}}
    else if(target is SkinnedMeshRenderer sk&&row.property.StartsWith("blendShape.")){int index=sk.sharedMesh.GetBlendShapeIndex(row.property.Substring(11));if(index>=0)sk.SetBlendShapeWeight(index,v);}
   }
  }
  public void SetTime(double time)=>Evaluate((float)time);
  public void OnControlTimeStart(){Evaluate(0,true);}
  public void OnControlTimeStop(){}
 }
}
