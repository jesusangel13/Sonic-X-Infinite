using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
namespace SonicXInfinite.Integracion {
 [DefaultExecutionOrder(200)] public sealed class SilverChaseRun:MonoBehaviour {
  public SilverChaseBattle battle;public float runSpeed=50,approachSpeed=50;public Vector3[] routePoints;public float[] routeHalfWidths;public bool routeClosed;public float laneHalfWidth=6.5f,bridgeHalfWidth=3.4f,lateralSpeed=3.5f;
  public float LeadDistance {get;private set;}=30;public bool Running {get;private set;}
  CharacterBase player;Vector3 heading,guidedDirection;int segmentHint=-1;bool started,ccdChanged;float lane,measuredLane,safeWidth;bool stepping;Vector3 roadCenter,roadRight;CollisionDetectionMode previousCcd;readonly Collider[] sweep=new Collider[32];
  public float LaneOffset=>lane;public float ActualLane=>measuredLane;public float SafeWidth=>safeWidth;public Vector3 RoadForward=>heading;
  bool CanRun()=>battle&&player&&!player.Life.IsDead&&!battle.PresentationActive&&battle.State!=SilverChaseBattle.BattleState.Waiting&&battle.State!=SilverChaseBattle.BattleState.Defeated&&Stage.Instance&&Stage.Instance.Data.State==StageState.Playing&&player.Input.PlayerInput.inputIsActive&&Time.timeScale>0&&!player.Flags.HasFlag(FlagType.OutOfControl);
  Vector3 Guide(out Vector3 tangent){
   tangent=heading;var position=player.Rigidbody.position;if(routePoints==null||routePoints.Length<2)return position+heading*12;
   int count=routePoints.Length-1,segment=0;float nearest=float.PositiveInfinity,fraction=0;
   void Consider(int i){var delta=routePoints[i+1]-routePoints[i];float u=Mathf.Clamp01(Vector3.Dot(position-routePoints[i],delta)/Mathf.Max(.001f,delta.sqrMagnitude));float distance=(position-(routePoints[i]+delta*u)).sqrMagnitude;if(distance<nearest){nearest=distance;segment=i;fraction=u;}}
   if(segmentHint<0){for(int i=0;i<count;i++)Consider(i);}else for(int step=-6;step<=36;step++){int i=segmentHint+step;if(routeClosed)i=(i%count+count)%count;if(i>=0&&i<count)Consider(i);}
   if(nearest>900){nearest=float.PositiveInfinity;for(int i=0;i<count;i++)Consider(i);}segmentHint=segment;
   var center=Vector3.Lerp(routePoints[segment],routePoints[segment+1],fraction);float remaining=Mathf.Clamp(player.Rigidbody.linearVelocity.magnitude*.18f,8,14);var ahead=center;int edge=segment;
   for(int step=0;step<40;step++){var end=routePoints[edge+1];float length=Vector3.Distance(ahead,end);if(length>=remaining){ahead=Vector3.MoveTowards(ahead,end,remaining);break;}remaining-=length;ahead=end;edge++;if(edge>=count){if(routeClosed){edge=0;ahead=routePoints[0];}else break;}}
   tangent=(ahead-center).normalized;if(tangent.sqrMagnitude<.01f)tangent=(routePoints[segment+1]-routePoints[segment]).normalized;var right=Vector3.Cross(Vector3.up,tangent).normalized;
   float width=laneHalfWidth;
   if(routeHalfWidths!=null&&routeHalfWidths.Length==routePoints.Length)width=Mathf.Min(width,Mathf.Max(1,Mathf.Min(routeHalfWidths[segment],routeHalfWidths[edge])-.9f));
   if(position.x>-350&&position.x<-235&&Mathf.Abs(position.z+.99f)<10&&Mathf.Abs(center.y)<1)width=Mathf.Min(width,bridgeHalfWidth);
   measuredLane=Vector3.Dot(position-center,right);roadCenter=center;roadRight=right;safeWidth=width;
   bool quick=player.StateMachine.CurrentState is FStateQuickstep;
   if(quick){lane=Mathf.Clamp(measuredLane,-width,width);stepping=true;}
   else{if(stepping){lane=Mathf.Clamp(measuredLane,-width,width);stepping=false;}lane=Mathf.Clamp(lane+player.Input.MoveVector.x*lateralSpeed*Time.deltaTime,-width,width);}
   return ahead+right*lane;
  }
  public bool TrySampleAhead(float distance,out Vector3 point,out Vector3 tangent){
   point=player?player.transform.position:transform.position;tangent=heading;if(!player||routePoints==null||routePoints.Length<2||segmentHint<0)return false;
   int count=routePoints.Length-1,edge=Mathf.Clamp(segmentHint,0,count-1);var delta=routePoints[edge+1]-routePoints[edge];float u=Mathf.Clamp01(Vector3.Dot(player.Rigidbody.position-routePoints[edge],delta)/Mathf.Max(.001f,delta.sqrMagnitude));point=Vector3.Lerp(routePoints[edge],routePoints[edge+1],u);
   for(int step=0;step<100;step++){var end=routePoints[edge+1];float length=Vector3.Distance(point,end);tangent=(end-point).normalized;if(length>=distance){point=Vector3.MoveTowards(point,end,distance);return true;}distance-=length;point=end;edge++;if(edge>=count){if(!routeClosed)return true;edge=0;point=routePoints[0];}}return true;
  }
  public void BeginRunning(CharacterBase value){segmentHint=-1;player=value;heading=Vector3.ProjectOnPlane(player.transform.forward,Vector3.up).normalized;lane=0;var aim=Guide(out heading);var direction=Vector3.ProjectOnPlane(aim-player.Rigidbody.position,Vector3.up).normalized;player.StateMachine.SetState<FStateGround>();guidedDirection=direction;player.Kinematics.SetInputDir(direction);player.Rigidbody.linearVelocity=direction*Mathf.Min(runSpeed,player.Config.topSpeed);started=true;}
  void Update(){if(!player)player=SilverChaseBattle.GameplayPlayer();Running=CanRun();if(!Running){started=false;return;}if(!ccdChanged){previousCcd=player.Rigidbody.collisionDetectionMode;player.Rigidbody.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;ccdChanged=true;}if(!started){heading=Vector3.ProjectOnPlane(player.transform.forward,Vector3.up).normalized;lane=0;started=true;}player.StateMachine.GetState(out FBoost boost);LeadDistance=Mathf.MoveTowards(LeadDistance,boost!=null&&boost.Active?8:Mathf.Lerp(30,11,Mathf.Clamp01(player.Input.MoveVector.z)),Time.deltaTime*10);
   if(player.StateMachine.CurrentState is not (FStateGround or FStateIdle or FStateAir or FStateQuickstep))return;
   var aim=Guide(out heading);var direction=Vector3.ProjectOnPlane(aim-player.Rigidbody.position,player.Kinematics.Normal).normalized;guidedDirection=direction;player.Kinematics.SetInputDir(direction);
   if(player.StateMachine.CurrentState is FStateIdle){player.StateMachine.SetState<FStateGround>();player.Rigidbody.linearVelocity=direction*Mathf.Min(runSpeed,player.Config.topSpeed);}
  }
  void FixedUpdate(){if(!Running||!CanRun())return;player.StateMachine.GetState(out FBoost boost);bool boosted=boost!=null&&boost.Active;
   if(boosted){var velocity=player.Rigidbody.linearVelocity;float reach=velocity.magnitude*Time.fixedDeltaTime+1.4f;int count=Physics.OverlapBoxNonAlloc(player.Rigidbody.position+player.transform.up*.45f+player.transform.forward*(reach*.5f),new Vector3(.8f,1,reach*.5f),sweep,player.transform.rotation,~0,QueryTriggerInteraction.Ignore);for(int i=0;i<count;i++){var car=sweep[i].GetComponentInParent<SilverBoostBreakable>();if(car)car.TakeDamage(player);}}
   if(player.StateMachine.CurrentState is FStateQuickstep){
    var up=player.Kinematics.Normal;var along=Vector3.ProjectOnPlane(heading,up).normalized;var side=Vector3.Cross(up,along).normalized;var velocity=player.Rigidbody.linearVelocity;float lateral=Vector3.Dot(velocity,side);lateral=Mathf.Clamp(lateral,(-safeWidth-measuredLane)/Time.fixedDeltaTime,(safeWidth-measuredLane)/Time.fixedDeltaTime);
    player.Rigidbody.linearVelocity=Vector3.Project(velocity,up)+along*Mathf.Max(runSpeed,Vector3.Dot(velocity,along))+side*lateral;return;
   }
   if(player.StateMachine.CurrentState is not FStateGround)return;
   var normal=player.Kinematics.Normal;var planar=Vector3.ProjectOnPlane(player.Rigidbody.linearVelocity,normal);float target=Mathf.Min(Mathf.Lerp(runSpeed,approachSpeed,Mathf.Clamp01(player.Input.MoveVector.z)),player.Config.topSpeed);var direction=Vector3.ProjectOnPlane(guidedDirection,normal).normalized;
   if(direction.sqrMagnitude>.1f){float speed=boosted?planar.magnitude:Mathf.MoveTowards(planar.magnitude,target,30*Time.fixedDeltaTime);var forward=planar.sqrMagnitude>.1f?planar.normalized:direction;var steering=Vector3.RotateTowards(forward,direction,4*Time.fixedDeltaTime,0);player.Rigidbody.linearVelocity=Vector3.Project(player.Rigidbody.linearVelocity,normal)+steering*speed;}

  }
  void OnDisable(){if(ccdChanged&&player&&player.Rigidbody)player.Rigidbody.collisionDetectionMode=previousCcd;ccdChanged=false;Running=false;}
 }
}

