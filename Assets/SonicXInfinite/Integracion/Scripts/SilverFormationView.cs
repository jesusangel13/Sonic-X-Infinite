using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
namespace SonicXInfinite.Integracion {
 [DefaultExecutionOrder(1100),DisallowMultipleComponent]
 public sealed class SilverFormationView:MonoBehaviour {
  public SilverChaseBattle battle;public Camera sideCamera;
  [Header("Encuadre cercano de Sonic")]
  public float distance=7,height=3,rearOffset=4,lookAhead=3,fieldOfView=55;
  public float blendSeconds=.65f,smoothing=8,maximumSeparation=28,reentrySeparation=23;
  [Range(.04f,.2f)]public float minimumSonicHeight=.08f;
  public bool Active=>sideCamera&&sideCamera.enabled;public float Blend=>blend;
  public Vector3 SonicViewport{get;private set;}public Vector3 SilverViewport{get;private set;}
  public float SonicScreenHeight{get;private set;}public float FollowDistance{get;private set;}
  Camera gameplay;CharacterBase player;SkinnedMeshRenderer[] characterMeshes;float blend,impactBlend;int side=1;bool previousEnabled;Vector3 heading;readonly RaycastHit[] hits=new RaycastHit[32];
  Vector3 Safe(Vector3 focus,Vector3 position){var delta=position-focus;float length=delta.magnitude;if(length<.01f)return position;int count=Physics.SphereCastNonAlloc(focus,.22f,delta/length,hits,length,~0,QueryTriggerInteraction.Ignore);float limit=length;for(int i=0;i<count;i++){var c=hits[i].collider;if(!c||c.gameObject.layer==31||c.GetComponentInParent<CharacterBase>()||c.GetComponentInParent<SilverBoostBreakable>()||c.transform.IsChildOf(battle.transform))continue;limit=Mathf.Min(limit,Mathf.Max(1,hits[i].distance-.3f));}return focus+delta/length*limit;}
  float MeshHeight(){float value=.8f;foreach(var mesh in characterMeshes)if(mesh&&mesh.enabled)value=Mathf.Max(value,mesh.bounds.size.y);return Mathf.Clamp(value,.6f,1.8f);}
  float ProjectedHeight(){float extent=MeshHeight()*.5f;var a=sideCamera.WorldToViewportPoint(player.transform.position+Vector3.up*extent);var b=sideCamera.WorldToViewportPoint(player.transform.position-Vector3.up*extent);return Mathf.Abs(a.y-b.y);}
  void LateUpdate(){
   if(!battle||!sideCamera)return;if(!player){player=SilverChaseBattle.GameplayPlayer();if(player)characterMeshes=player.GetComponentsInChildren<SkinnedMeshRenderer>();}
   if(!player||player.Life.IsDead||battle.PresentationActive){Restore();return;}
   bool formation=battle.State==SilverChaseBattle.BattleState.Platforms||battle.State==SilverChaseBattle.BattleState.Vulnerable;
   bool impact=battle.State==SilverChaseBattle.BattleState.Hit&&battle.DamagePhase!="GroundRecovery";
   float separation=Vector3.Distance(player.transform.position,battle.transform.position);
   bool wanted=(formation||impact)&&Stage.Instance&&Stage.Instance.Data.State==StageState.Playing&&separation<(gameplay?maximumSeparation:reentrySeparation);
   if(!gameplay){if(!wanted)return;gameplay=player.Camera.GetCamera();if(!gameplay||gameplay==sideCamera){gameplay=null;return;}previousEnabled=gameplay.enabled;sideCamera.CopyFrom(gameplay);sideCamera.cullingMask&=~(1<<31);var src=gameplay.GetComponent<HDAdditionalCameraData>();var dst=sideCamera.GetComponent<HDAdditionalCameraData>();if(src&&dst){dst.antialiasing=src.antialiasing;dst.volumeLayerMask=src.volumeLayerMask;}battle.RoadAhead(5,out heading);heading=Vector3.ProjectOnPlane(heading,Vector3.up).normalized;var right=Vector3.Cross(Vector3.up,heading);var focus=player.transform.position+Vector3.up*.5f;side=(Safe(focus,focus+right*distance)-focus).sqrMagnitude>=(Safe(focus,focus-right*distance)-focus).sqrMagnitude?1:-1;}
   blend=Mathf.MoveTowards(blend,wanted?1:0,Time.unscaledDeltaTime/Mathf.Max(.15f,blendSeconds));if(blend<=0){Restore();return;}
   battle.RoadAhead(6,out var tangent);tangent=Vector3.ProjectOnPlane(tangent,Vector3.up).normalized;heading=Vector3.Slerp(heading,tangent,1-Mathf.Exp(-smoothing*Time.deltaTime)).normalized;
   impactBlend=Mathf.MoveTowards(impactBlend,impact?1:0,Time.deltaTime/.35f);
   var axis=Vector3.Cross(Vector3.up,heading)*side;var target=player.transform.position+heading*Mathf.Lerp(lookAhead,7,impactBlend)+Vector3.up*.5f;
   var desired=Safe(target,player.transform.position+axis*distance*Mathf.Lerp(1,.45f,impactBlend)-heading*Mathf.Lerp(rearOffset,6,impactBlend)+Vector3.up*height);
   sideCamera.transform.SetPositionAndRotation(desired,Quaternion.LookRotation(target-desired,Vector3.up));sideCamera.fieldOfView=fieldOfView;
   // Distant cars never force the camera to shrink Sonic to fit the whole formation.
   float screen=ProjectedHeight();if(screen<minimumSonicHeight)desired=Safe(target,Vector3.Lerp(player.transform.position+Vector3.up*.6f,desired,Mathf.Clamp(screen/minimumSonicHeight,.55f,1)));
   float ease=blend*blend*(3-2*blend);var pos=Safe(target,Vector3.Lerp(gameplay.transform.position,desired,ease));var rotation=Quaternion.LookRotation(target-desired,Vector3.up);
   sideCamera.transform.SetPositionAndRotation(pos,Quaternion.Slerp(gameplay.transform.rotation,rotation,ease));sideCamera.fieldOfView=Mathf.Lerp(gameplay.fieldOfView,fieldOfView,ease);gameplay.enabled=false;sideCamera.enabled=true;
   SonicViewport=sideCamera.WorldToViewportPoint(player.transform.position);SilverViewport=sideCamera.WorldToViewportPoint(battle.transform.position);SonicScreenHeight=ProjectedHeight();FollowDistance=Vector3.Distance(sideCamera.transform.position,player.transform.position);
  }
  void Restore(){if(sideCamera)sideCamera.enabled=false;if(gameplay)gameplay.enabled=previousEnabled;gameplay=null;blend=0;impactBlend=0;}
  void OnDisable(){Restore();}
 }
}
