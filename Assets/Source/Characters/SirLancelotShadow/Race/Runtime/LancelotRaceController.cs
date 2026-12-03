using System;
using SurgeEngine.Source.Code.Infrastructure.Config;
using SurgeEngine.Source.Code.Infrastructure.Config.Sonic;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
namespace SirLancelotShadow.Boss {
 public enum LancelotRaceAction{Skating,Boost,SpinDash,Spears,Homing,ChaosControl,Wings,Stagger,QTE,FinalStrike,Exhausted}
 [DisallowMultipleComponent]public sealed class LancelotRaceController:MonoBehaviour {
  public LancelotBossEncounter boss;public LancelotRaceRoute route;public SpinDashController spin;public LancelotRaceQTE qte;
  [Header("Carrera sobre el trazado original")]
  public float startDistance=25,lead=14,cruise=34,acceleration=13,maxSpeed=68,catchupSpeed=52;
  public LancelotRaceIsolation isolation;public LancelotRaceBoostAudio boostAudio;
  public float boostAcceleration=25,boostStartSpeed=50,deceleration=26,normalMaximum=80;
  public float actionCooldown=4,boostCooldown=7,teleportCooldown=20;
  public LancelotRaceAction Action{get;private set;} public float Progress{get;private set;} public float PlayerProgress{get;private set;} public float Speed{get;private set;}
  public int Teleports{get;private set;}public int Spins{get;private set;}public int Panels{get;private set;}public int Homings{get;private set;}
  public bool Vulnerable=>Action==LancelotRaceAction.Skating||Action==LancelotRaceAction.Exhausted;
  public bool TargetAvailable=>Vulnerable&&Vector3.Distance(transform.position,boss.Player.transform.position)<35;
  public string Warning=>Action switch{LancelotRaceAction.Boost=>"BOOST OSCURO · ¡APÁRTATE!",LancelotRaceAction.Exhausted=>"¡ESTÁ AGOTADO! · SALTA Y USA HOMING ATTACK",LancelotRaceAction.QTE=>"",LancelotRaceAction.FinalStrike=>"¡GOLPE FINAL!",LancelotRaceAction.Wings=>"ALAS DOOM · ¡SIGUE CORRIENDO!",LancelotRaceAction.SpinDash=>"SPIN DASH · ¡ESQUIVA!",LancelotRaceAction.Homing=>"HOMING ATTACK · ¡CAMBIA DE CARRIL!",LancelotRaceAction.ChaosControl=>"CHAOS CONTROL",LancelotRaceAction.Spears=>"DOOM SPEARS · ¡ESQUIVA LA LÍNEA DORADA!",LancelotRaceAction.Stagger=>"¡IMPACTO! SHADOW PIERDE VELOCIDAD",_=>"ALCANZA A SHADOW · ATACA EN LOS INTERVALOS"};
  float elapsed,nextDecision,nextBoost,nextTeleport,lane=2.7f,targetLane=2.7f,boostUntil,scan;int shots,turn;bool running,finale;
  Vector3 lockedTarget,returnFrom;float homingStartProgress;Quaternion surfaceRotation;float teleportDistance,teleportLane;Vector3 teleportPosition;Quaternion teleportRotation;bool teleportReady;LancelotDashPanelAdapter[] panels;
  public void Initialize(){
   if(boss.Player){boss.Player.TryGetConfig<PhysicsConfig>(out var physics);boss.Player.TryGetConfig<BoostConfig>(out var boost);
    if(physics){cruise=physics.topSpeed;normalMaximum=physics.maxSpeed;acceleration=physics.accelerationRate;deceleration=physics.maxDecelerationRate;}
    if(boost){maxSpeed=boss.Player.Config.topSpeed*boost.TopSpeedMultiplier;boostAcceleration=boost.Acceleration;boostStartSpeed=boost.StartSpeed;catchupSpeed=maxSpeed;}}
   panels=FindObjectsByType<LancelotDashPanelAdapter>(FindObjectsSortMode.None);ResetRace();}
  public void ResetRace(){
   
   running=false;finale=false;turn=shots=0;Speed=0;Progress=startDistance+lead;PlayerProgress=startDistance;Action=LancelotRaceAction.Skating;nextDecision=4;nextBoost=nextTeleport=0;elapsed=0;lane=targetLane=2.7f;
   if(spin)spin.ResetMeshes();if(qte){qte.Hide();qte.enabled=false;if(qte.panel)qte.panel.SetActive(false);}if(boss.duel)boss.duel.SetOpacity(1);Place();
   route.Sample(startDistance,out var r);boss.sonicRetry=route.Sample(startDistance,out _)+r*Vector3.up*1.05f;boss.entranceForward=r*Vector3.forward;
  }
  public bool CanBegin(){if(!boss.Player)return false;var p=route.Sample(startDistance,out _);return Vector3.Distance(boss.Player.transform.position,p)<18;}
  public void Tick(float dt){
   if(Action==LancelotRaceAction.QTE){StartAction(LancelotRaceAction.Skating);return;}
   if(Action==LancelotRaceAction.Exhausted){Speed=0;return;}
   if(!running){running=true;elapsed=0;nextDecision=4;Speed=0;}
   if(boostAudio)boostAudio.SetActive(Action==LancelotRaceAction.Boost||Time.time<boostUntil);
   
   if(boss.State==LancelotBossState.Hurt&&Action!=LancelotRaceAction.Stagger)StartAction(LancelotRaceAction.Stagger);
   elapsed+=dt;scan-=dt;if(scan<=0){PlayerProgress=route.Nearest(boss.Player.transform.position,PlayerProgress);AlignToPanel();scan=.08f;}
   if(Action==LancelotRaceAction.FinalStrike)return;
   
   if(boss.FinalPhase&&Action==LancelotRaceAction.Skating&&route.Safe(Progress)){StartAction(LancelotRaceAction.Exhausted);return;}
   float gap=Progress-PlayerProgress;
   float target=Mathf.Min(normalMaximum,cruise+Mathf.Clamp((9-gap)*.6f,-22,18));
   float sonicSpeed=boss.Player.Rigidbody.linearVelocity.magnitude;
   if(sonicSpeed<5&&gap>7)target=0;
   if(sonicSpeed>=5||gap<4)target=Mathf.Max(target,Mathf.Min(catchupSpeed,sonicSpeed+Mathf.Clamp((9-gap)*.4f,-18,12)));
   if(gap>18)target=Mathf.Min(target,Mathf.Max(0,sonicSpeed-12));
   if(Progress>=route.Length-70&&gap>7)target=0;
   if(Action==LancelotRaceAction.Boost)target=elapsed<2.1f?maxSpeed:Mathf.Lerp(maxSpeed,cruise,Mathf.Clamp01((elapsed-2.1f)/.7f));
   if(Action==LancelotRaceAction.SpinDash)target=elapsed<1.3f?Mathf.Min(target,14):maxSpeed-4;
   if(Action==LancelotRaceAction.Stagger)target=0;
   if(Action==LancelotRaceAction.ChaosControl)target=0;
   if(Time.time<boostUntil)target=Mathf.Max(target,Mathf.Min(maxSpeed,boostStartSpeed));
   float rate=acceleration;if(Action==LancelotRaceAction.Boost)rate=elapsed<2.1f?boostAcceleration:deceleration;else if(Action==LancelotRaceAction.SpinDash&&elapsed>1.3f)rate=acceleration*4;
   Speed=Mathf.MoveTowards(Speed,target,rate*dt);Progress=Mathf.Min(route.Length-35,Progress+Speed*dt);
   var previous=transform.position;lane=Mathf.MoveTowards(lane,targetLane,dt*4);Place();
   SyncMovementAnimation(dt>0?Vector3.Distance(previous,transform.position)/dt:0);
   if((Action==LancelotRaceAction.Boost&&elapsed>.4f)||(Action==LancelotRaceAction.SpinDash&&elapsed>1.4f)){var segment=transform.position-previous;var p=boss.Player.transform.position;float along=segment.sqrMagnitude>0?Mathf.Clamp01(Vector3.Dot(p-previous,segment)/segment.sqrMagnitude):0;if(Vector3.Distance(previous+segment*along,p)<1.35f&&!boss.Player.Life.IsDead)boss.Player.Life.TakeDamage(this);}
   bool safe=route.Safe(Progress)&&route.Safe(Mathf.Min(route.Length,Progress+100));
   if(Action==LancelotRaceAction.Skating){
    if(Time.time>=nextBoost&&safe&&gap<35&&boss.Player.StateMachine.GetState(out FBoost boost)&&boost.Active){StartAction(LancelotRaceAction.Boost);return;}
    if(elapsed>=nextDecision&&safe){Choose(gap);return;}
   }else switch(Action){
    case LancelotRaceAction.Boost:if(elapsed>=2.8f&&Speed<=cruise+1)StartAction(LancelotRaceAction.Skating);break;
    case LancelotRaceAction.SpinDash:
     // Entry uses an Animation Event at the curled pose, never a replacement bone animation.
     if(elapsed>1.35f&&spin.IsSphere)spin.sphereMesh.transform.localRotation=Quaternion.Euler(elapsed*900,0,0);
     if(elapsed>=3){spin.SwitchToCharacter();StartAction(LancelotRaceAction.Skating);}break;
    case LancelotRaceAction.Spears:
     if(elapsed>.6f+shots*.5f&&shots<3){boss.LaunchSpear(shots++);}
     if(elapsed>2.5f)StartAction(LancelotRaceAction.Skating);break;
    case LancelotRaceAction.Homing:
     if(elapsed<.85f){lockedTarget=boss.Player.transform.position;homingStartProgress=Progress;}
     else if(elapsed<1.55f){float t=(elapsed-.85f)/.7f;var from=route.Sample(homingStartProgress,out var rr)+rr*new Vector3(lane,1,0);transform.position=Vector3.Lerp(from,lockedTarget,t)+Vector3.up*Mathf.Sin(t*Mathf.PI)*1.4f;returnFrom=transform.position;if((transform.position-boss.Player.transform.position).sqrMagnitude<1.5f&&!boss.Player.Life.IsDead)boss.Player.Life.TakeDamage(this);}
     else transform.position=Vector3.Lerp(returnFrom,transform.position,Mathf.SmoothStep(0,1,(elapsed-1.55f)/.8f));
     if(elapsed>=2.35f)StartAction(LancelotRaceAction.Skating);break;
    case LancelotRaceAction.ChaosControl:
     if(boss.duel)boss.duel.SetOpacity(elapsed<.45f?1-Mathf.SmoothStep(0,1,elapsed/.45f):Mathf.SmoothStep(0,1,(elapsed-.65f)/.55f));
     if(elapsed>.5f&&shots==0){shots=1;CommitTeleport();}
     if(elapsed>1.25f){if(boss.duel)boss.duel.SetOpacity(1);StartAction(LancelotRaceAction.Skating);}break;
    case LancelotRaceAction.Wings:
     transform.position+=surfaceRotation*Vector3.up*(Mathf.Sin(Mathf.Clamp01(elapsed/2.6f)*Mathf.PI)*2);
     if(elapsed>1&&shots==0){boss.LaunchSpear(0);shots=1;}
     if(elapsed>=2.6f)StartAction(LancelotRaceAction.Skating);break;
    case LancelotRaceAction.Stagger:if(elapsed>Mathf.Max(boss.hitReactionSeconds,boss.hitInvulnerability))StartAction(boss.FinalPhase&&route.Safe(Progress)?LancelotRaceAction.Exhausted:LancelotRaceAction.Skating);break;
   }
  }
  void SyncMovementAnimation(float actualSpeed){
   if(Action!=LancelotRaceAction.Skating)return;
   if(actualSpeed<.05f){if(boss.AnimationState!="Base Layer.Race.Presentation")boss.PlayRace("Base Layer.Race.Presentation",0);return;}
   float playback=Mathf.Clamp(actualSpeed/Mathf.Max(1,cruise),.15f,1.2f);
   if(boss.AnimationState=="Base Layer.Race.Presentation")boss.PlayRace("Base Layer.Locomotion.shadow patinaje",playback);
   else boss.appearance.animator.SetFloat("PlaybackSpeed",playback);
  }
  void Choose(float gap){
   // Rotate among legal choices; random lanes and cooldowns make the relative positions vary.
   int choice=turn++%6;
   if(choice==0)StartAction(LancelotRaceAction.Spears);
   else if(choice==1&&Time.time>=nextBoost)StartAction(LancelotRaceAction.Boost);
   else if(choice==2)StartAction(LancelotRaceAction.SpinDash);
   else if(choice==3&&Mathf.Abs(gap)<22)StartAction(LancelotRaceAction.Homing);
   else if(choice==4&&Time.time>=nextTeleport&&Mathf.Abs(gap)<45)StartAction(LancelotRaceAction.ChaosControl);
   else if(choice==5&&PlayerProgress>route.Length*.45f)StartAction(LancelotRaceAction.Wings);
   else {elapsed=0;nextDecision=2;}
  }
  public void StartAction(LancelotRaceAction action){
   if(Action==LancelotRaceAction.SpinDash&&action!=Action)spin.ResetMeshes();
   if(action==LancelotRaceAction.QTE||action==LancelotRaceAction.FinalStrike)return;
   if(Action==LancelotRaceAction.ChaosControl&&boss.duel)boss.duel.SetOpacity(1);
   Action=action;elapsed=0;shots=0;targetLane=UnityEngine.Random.value<.5f?-2.7f:2.7f;
   boss.appearance.SetAppearance(action==LancelotRaceAction.Wings,true);boss.weapon.SetHand(action==LancelotRaceAction.Homing);
   var state=action switch{LancelotRaceAction.Boost=>LancelotBossState.Boost,LancelotRaceAction.Spears=>LancelotBossState.Spears,LancelotRaceAction.Homing=>LancelotBossState.AirAttack,LancelotRaceAction.Wings=>LancelotBossState.Wings,LancelotRaceAction.Stagger=>LancelotBossState.Hurt,LancelotRaceAction.Exhausted=>LancelotBossState.Vulnerable,_=>LancelotBossState.Approach};
   boss.ChangeState(state);
   if(boostAudio)boostAudio.SetActive(action==LancelotRaceAction.Boost);
   boss.appearance.SetAppearance(action==LancelotRaceAction.Wings,true);boss.weapon.SetHand(action==LancelotRaceAction.Homing);
   if(boss.appearance.animator.layerCount>1)boss.appearance.animator.SetLayerWeight(1,action==LancelotRaceAction.Spears?1:0);
   switch(action){
    case LancelotRaceAction.SpinDash:Spins++;boss.PlayRace("Base Layer.Race.SpinDash");break;
    case LancelotRaceAction.Homing:Homings++;boss.PlayRace("Base Layer.Sword Combat.homing attack");break;
    case LancelotRaceAction.Spears:boss.PlayRace("Base Layer.Locomotion.shadow patinaje");if(boss.appearance.animator.layerCount>1)boss.appearance.animator.CrossFadeInFixedTime("Doom Upper Body.Lanzamiento original",.15f,1,0);break;
    case LancelotRaceAction.Wings:boss.PlayRace("Base Layer.Doom Wings.Pose Vuelo con las alas");break;
    case LancelotRaceAction.Stagger:boss.PlayRace("Base Layer.Race.HitReaction");break;
    case LancelotRaceAction.Exhausted:Speed=0;boss.ClearSpears();boss.PlayRace("Base Layer.Race.Exhausted");break;
    case LancelotRaceAction.ChaosControl:nextTeleport=Time.time+teleportCooldown;teleportReady=FindTeleport();if(boss.duel)boss.duel.Pulse(false,transform.position);break;
    case LancelotRaceAction.Boost:Speed=Mathf.Max(Speed,boostStartSpeed);nextBoost=Time.time+boostCooldown;break;
    case LancelotRaceAction.Skating:nextDecision=UnityEngine.Random.Range(actionCooldown,actionCooldown+2);break;
   }
  }
  public void PositionIntroduction(){
   PlayerProgress=route.Nearest(boss.Player.transform.position,startDistance);
   var center=route.Sample(PlayerProgress,out var road);
   float playerLane=Vector3.Dot(boss.Player.transform.position-center,road*Vector3.right);
   float offset=Mathf.Clamp(playerLane+(playerLane>0?-2.2f:2.2f),-2.7f,2.7f);
   float d=Mathf.Clamp(PlayerProgress+2.4f,startDistance,route.Length-40);
   if(TryRoadPoint(d,offset,out var p,out var r)){Progress=d;lane=targetLane=offset;transform.SetPositionAndRotation(p,r);}
  }
  public void AlignPresentation(){
   var surface=route.Sample(Progress,out var rotation);var up=rotation*Vector3.up;
   var lanePoint=surface+rotation*Vector3.right*lane;
   if(Physics.Raycast(lanePoint+up*5,-up,out var asphalt,10,1,QueryTriggerInteraction.Ignore)){surface=asphalt.point;up=asphalt.normal;}
   var facing=Vector3.ProjectOnPlane(boss.Player.transform.position-transform.position,up);
   if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(facing,up);
   // Preserve the model's authored ground pivot. CPU BakeMesh coordinates for this
   // imported rig differ from the rendered mesh; never use them to sink the character.
   transform.position=surface+up*.035f;
   if(!asphalt.collider)transform.position+=rotation*Vector3.right*lane;

  }
  void Place(){var p=route.Sample(Progress,out surfaceRotation);transform.SetPositionAndRotation(p+surfaceRotation*new Vector3(lane,.035f,0),surfaceRotation);}
  void AlignToPanel(){if(panels==null)return;float best=10;foreach(var p in panels){if(!p||(p.transform.position-transform.position).sqrMagnitude>1600)continue;float d=route.Nearest(p.transform.position,Progress,8,38);if(d<Progress-3||d>Progress+30)continue;var center=route.Sample(d,out var rot);float offset=Vector3.Dot(p.transform.position-center,rot*Vector3.right);float error=Mathf.Abs(offset-lane);if(Mathf.Abs(offset)>4.7f||error>=best)continue;best=error;targetLane=offset;}}
  public bool TryRoadPoint(float distance,float offset,out Vector3 position,out Quaternion rotation){
   var center=route.Sample(distance,out rotation);var up=rotation*Vector3.up;var expected=center+rotation*Vector3.right*offset;
   position=expected+up*.035f;
   if(!route.Safe(distance))return false;
   if(!Physics.Raycast(expected+up*3,-up,out var ground,6,1,QueryTriggerInteraction.Ignore)||Vector3.Distance(ground.point,expected)>1.5f||Vector3.Dot(ground.normal,up)<.9f)return false;
   position=ground.point+ground.normal*.035f;rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(rotation*Vector3.forward,ground.normal),ground.normal);
   return !Physics.CheckCapsule(position+ground.normal*.65f,position+ground.normal*1.45f,.42f,1,QueryTriggerInteraction.Ignore);
  }
  bool FindTeleport(){
   for(int i=0;i<6;i++){
    float offset=i%2==0?-2.7f:2.7f;float delta=i<2?10:i<4?16:-10;
    float destination=Mathf.Clamp(PlayerProgress+delta,Mathf.Max(startDistance,PlayerProgress-24),Mathf.Min(route.Length-40,PlayerProgress+24));
    if(Mathf.Abs(destination-Progress)>35||!TryRoadPoint(destination,offset,out var p,out var r)||Vector3.Distance(p,boss.Player.transform.position)<7||Vector3.Distance(p,transform.position)<3)continue;
    teleportDistance=destination;teleportLane=offset;teleportPosition=p;teleportRotation=r;return true;
   }return false;
  }
  void CommitTeleport(){
   if(!teleportReady||!TryRoadPoint(teleportDistance,teleportLane,out teleportPosition,out teleportRotation))return;
   if(Vector3.Distance(teleportPosition,boss.Player.transform.position)<6)return;
   Progress=teleportDistance;lane=targetLane=teleportLane;Speed=0;transform.SetPositionAndRotation(teleportPosition,teleportRotation);
   if(boss.duel)boss.duel.Pulse(true,teleportPosition);else boss.Burst(teleportPosition+transform.up);
   Teleports++;teleportReady=false;
  }
  public void ReactToHit(){StartAction(LancelotRaceAction.Stagger);}
  public void ReceiveDashPanel(float speed){if(!boss.Fighting)return;Speed=Mathf.Max(Speed,speed);boostUntil=Time.time+1.4f;Panels++;if(boostAudio)boostAudio.SetActive(true);}
  public void PrepareFinale(float dt){PlayerProgress=route.Nearest(boss.Player.transform.position,PlayerProgress);float destination=Mathf.Min(route.Length-35,PlayerProgress+12);Progress=Mathf.MoveTowards(Progress,Mathf.Max(Progress,destination),maxSpeed*dt);Place();}
  // Compatibility entry point for archived tools. The encounter never invokes a QTE.
  public void ResolveQTE(bool success){if(qte)qte.Hide();}
  public void Stop(){if(boss&&boss.duel)boss.duel.SetOpacity(1);if(boostAudio)boostAudio.SetActive(false);if(spin)spin.ResetMeshes();if(qte)qte.Hide();if(boss){boss.SetFinaleCinematic(false);if(boss.appearance.animator.layerCount>1)boss.appearance.animator.SetLayerWeight(1,0);}running=false;}
  void OnDisable(){Stop();}
 }
}


