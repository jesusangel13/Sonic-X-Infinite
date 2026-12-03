using UnityEngine;
namespace SonicXInfinite.Integracion {
 [DefaultExecutionOrder(900)] public sealed class SilverCinematicOutline:MonoBehaviour {
  public SilverIntro3D sequence;public Renderer original,hull,coat;
  void LateUpdate(){if(!hull)return;float frame=sequence?sequence.CurrentFrame:0;bool visible=sequence&&sequence.IsRunning&&!sequence.IsBlack&&original&&original.enabled&&((frame>=91&&frame<219)||(frame>=421&&frame<444));hull.enabled=visible;if(coat)coat.enabled=visible;}
  void OnDisable(){if(hull)hull.enabled=false;if(coat)coat.enabled=false;}
 }
}
