using System;
using UnityEngine;
using UnityEngine.Playables;
namespace SonicXInfinite.Integracion {
 public sealed partial class SilverChaseBattle {
  [Header("Silver: teletransporte")]
  [Min(8)]public float teleportInterval=18;
  public float teleportHoverHeight=2.8f;
  public event Action<Vector3,bool> TeleportFlash;
  public int Teleports {get;private set;}
  public bool HiddenForTeleport=>teleportHidden;
  float nextTeleportAt;bool teleportHidden;BattleState teleportResume;Vector3 teleportPoint,teleportForward;
  readonly Collider[] placementHits=new Collider[24];
  [Header("Silver: impacto y rodadura")]
  public float knockbackSpeed=22,rollDeceleration=7,fallSeconds=.65f;
  public float KnockdownDistance {get;private set;}
  public string DamagePhase=>State!=BattleState.Hit?"None":elapsed<fallSeconds?"Knockback":elapsed<3.8f?"Tumble":"GroundRecovery";
  float rollSpeed;Vector3 rollPoint,rollTangent,lastFloor;int rollSegment;
  float CurrentClipLength=>clip.IsValid()?clip.GetAnimationClip().length:.5f;
  public bool CutterAttack=>!OpeningAttack&&RemainingHits>1&&wave%3==1;
  [Range(.1f,.8f)]public float cutterReleaseNormalized=.3f;
  public Material cutterMaterial;
  public event Action GroundImpact;
  void ResetMotion(){teleportHidden=false;Teleports=0;nextTeleportAt=Time.time+teleportInterval+16;KnockdownDistance=0;SetBodyVisible(true);}
  void SetBodyVisible(bool visible){teleportHidden=!visible;if(bodyRenderers!=null)foreach(var r in bodyRenderers)if(r)r.forceRenderingOff=!visible;}
  bool RoadFloor(Vector3 point,out Vector3 floor){floor=point;if(!sonic)return false;if(!Physics.Raycast(point+Vector3.up*4,Vector3.down,out var hit,9,sonic.Config.castLayer,QueryTriggerInteraction.Ignore)||hit.normal.y<.5f||Mathf.Abs(hit.point.y-point.y)>1.5f)return false;floor=hit.point+Vector3.up*.035f;return true;}
  bool WarpDestination(){
   foreach(float ahead in new[]{16f,20f,12f,24f,28f}){
    var road=RoadAhead(ahead,out var direction);if(!RoadFloor(road,out var floor))continue;
    var point=floor+Vector3.up*teleportHoverHeight;int count=Physics.OverlapCapsuleNonAlloc(point+Vector3.up*.3f,point+Vector3.up*1.3f,.55f,placementHits,sonic.Config.castLayer,QueryTriggerInteraction.Ignore);bool blocked=false;
    for(int i=0;i<count;i++){var c=placementHits[i];if(c&&!c.transform.IsChildOf(transform)&&!c.transform.IsChildOf(sonic.transform)){blocked=true;break;}}
    if(blocked)continue;var camera=sonic.Camera.GetCamera();var viewport=camera.WorldToViewportPoint(point);if(viewport.z<=0)continue;
    teleportPoint=point;teleportForward=direction;return true;
   }return false;
  }
  void StartTeleport(BattleState resume){teleportResume=resume;if(!WarpDestination()){nextTeleportAt=Time.time+3;SetBodyVisible(true);Change(resume);return;}Change(BattleState.TeleportStart);}
  void TickTeleportStart(){
   if(!teleportHidden&&ActionTime>=CurrentClipLength*.42f){teleportHidden=true;SetBodyVisible(false);}
   if(elapsed<CurrentClipLength)return;
   // Revalidate just before moving: Sonic continues running during the gesture.
   if(!WarpDestination()){SetBodyVisible(true);nextTeleportAt=Time.time+3;Change(teleportResume);return;}
   transform.SetPositionAndRotation(teleportPoint,Quaternion.LookRotation(-teleportForward,Vector3.up));Teleports++;Change(BattleState.TeleportEnd);
  }
  void StartRoadKnockdown(){
   hitStart=transform.position;GroundedAfterHit=false;groundFound=false;recoveryStarted=false;KnockdownDistance=0;rollSpeed=knockbackSpeed;if(body)body.transform.localPosition=bodyRestPosition;
   if(!SilverRoadQuery.Project(chaseRun,hitStart,out rollSegment,out rollPoint,out rollTangent)){rollPoint=hitStart;rollTangent=forward;rollSegment=0;}
   groundFound=RoadFloor(rollPoint,out lastFloor);hitLanding=lastFloor;
   foreach(var action in actions)if(action&&action.name.EndsWith("sv_damage_warp",StringComparison.Ordinal))damageDuration=action.length;
  }
  void TickRoadKnockdown(){
   float dt=Time.deltaTime;if(elapsed>fallSeconds)rollSpeed=Mathf.MoveTowards(rollSpeed,0,rollDeceleration*dt);
   float travel=rollSpeed*dt;var previous=rollPoint;SilverRoadQuery.Advance(chaseRun,ref rollSegment,ref rollPoint,travel,out rollTangent);
   if(RoadFloor(rollPoint,out var floor)){
    var delta=floor-lastFloor;bool wall=delta.sqrMagnitude>.0001f&&Physics.Raycast(lastFloor+Vector3.up*.65f,delta.normalized,out var obstruction,delta.magnitude,sonic.Config.castLayer,QueryTriggerInteraction.Ignore)&&Mathf.Abs(obstruction.normal.y)<.4f;
    if(wall||Mathf.Abs(floor.y-lastFloor.y)>1.5f){rollPoint=previous;floor=lastFloor;rollSpeed=0;}else KnockdownDistance+=Vector3.Distance(floor,lastFloor);
    hitLanding=floor;lastFloor=floor;groundFound=true;
   }else{rollPoint=previous;rollSpeed=0;}
   float u=Mathf.Clamp01(elapsed/Mathf.Max(.2f,fallSeconds));float height=Mathf.Lerp(Mathf.Max(0,hitStart.y-hitLanding.y),0,u)+Mathf.Sin(u*Mathf.PI)*.7f;
   transform.position=hitLanding+Vector3.up*height;
   if(!GroundedAfterHit&&u>=1){GroundedAfterHit=true;GroundImpact?.Invoke();}
  }
  void ReleaseCutter(){var start=RoadAhead(22,out var direction)+Vector3.up*.18f;var obj=new GameObject("Silver psychic cutter");obj.transform.SetPositionAndRotation(start,Quaternion.LookRotation(-direction));var wave=obj.AddComponent<SilverPsychicWave>();wave.Initialize(sonic,energyMaterial,-direction,64,cutterMaterial);spawned.Add(obj);}
 }
 public static class SilverRoadQuery {
  public static bool Project(SilverChaseRun run,Vector3 point,out int segment,out Vector3 road,out Vector3 direction){segment=0;road=point;direction=Vector3.forward;if(!run||run.routePoints==null||run.routePoints.Length<2)return false;float best=float.PositiveInfinity;for(int i=0;i<run.routePoints.Length-1;i++){var delta=run.routePoints[i+1]-run.routePoints[i];float u=Mathf.Clamp01(Vector3.Dot(point-run.routePoints[i],delta)/Mathf.Max(.001f,delta.sqrMagnitude));var p=run.routePoints[i]+u*delta;float distance=(p-point).sqrMagnitude;if(distance<best){best=distance;segment=i;road=p;direction=delta.normalized;}}return true;}
  public static void Advance(SilverChaseRun run,ref int segment,ref Vector3 point,float distance,out Vector3 direction){direction=Vector3.forward;if(!run||run.routePoints==null)return;var points=run.routePoints;for(int i=0;i<40;i++){var delta=points[segment+1]-point;direction=delta.normalized;if(delta.magnitude>=distance){point+=direction*distance;return;}distance-=delta.magnitude;point=points[segment+1];segment++;if(segment>=points.Length-1){if(!run.routeClosed){segment=points.Length-2;return;}segment=0;point=points[0];}}}
 }
}
