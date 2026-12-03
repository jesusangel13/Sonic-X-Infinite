using System;
using UnityEngine;
namespace SonicXInfinite.Integracion {
 [Serializable] public class Ev430TransformCurves {
  public string path;public AnimationCurve px,py,pz,qx,qy,qz,qw,sx,sy,sz;public bool animated;
 }
 [Serializable] public class Ev430PropertyCurve {public string path,property,type;public AnimationCurve curve;public bool animated;}
 [PreferBinarySerialization] public sealed class Ev430CurveSet:ScriptableObject {
  public AnimationClip originalClip;public float duration,sourceOffset;public Ev430TransformCurves[] transforms;public Ev430PropertyCurve[] properties;
 }
 [Serializable] public class Ev430Cut {public float frame;public string camera;}
 [Serializable] public class Ev430Key {public float frame;public bool hidden;}
 [Serializable] public class Ev430Visibility {public string name;public Ev430Key[] keys;}
 [Serializable] public class Ev430CameraInfo {public string name;public float fov;}
 [Serializable] public class Ev430MaterialInfo {public string name,diffuse,normal,emission;public float[] color;public float metallic,roughness;public bool alphaClip;}
 [Serializable] public class Ev430Montage {public float fps,duration;public Ev430Cut[] cuts;public Ev430Visibility[] visibility;public Ev430CameraInfo[] cameras;public Ev430MaterialInfo[] materials;}

}
