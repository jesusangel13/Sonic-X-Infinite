using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Infrastructure.DI;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;

namespace SonicXInfinite.Integracion
{
 // Original encounter implementation. Does not write Stage.Data, rings, boost or HUD.
 public sealed partial class SilverChaseBattle : MonoBehaviour, IDamageable
 {
  public enum BattleState { Waiting, Introduction, Pursuit, Telegraph, Throw, Platforms, Vulnerable, Hit, Defeated, TeleportStart, TeleportEnd, AttackRecovery }
  public Animator body; public AnimationClip[] actions;
  public GameObject[] debrisPrefabs; public Material energyMaterial;
  public GameObject openingVehicle; public bool OpeningAttack=>CompletedAttacks==0&&wave==0;
  public GameObject victoryGoal;
  public GameObject meteorFormation;
  public int hitPoints=3; public float warningSeconds=1.5f, pursuitSeconds=8, vulnerabilitySeconds=6;
  public BattleState State {get;private set;} public int RemainingHits {get;private set;}
  public int CompletedAttacks {get;private set;}
  public float StateSeconds=>elapsed;
  public event Action Defeated;
  public event Action Released;
  public string CurrentAction => animationName; public float ActionTime => clip.IsValid()?(float)clip.GetTime():0;
  [Range(.1f,.95f)] public float releaseNormalized=.28f;
  public float HeldHeight=1.6f;
  public float formationLead=20,platformStart=4,platformSpacing=5;
  int releases; bool releasedGesture;Transform phaseAnchor;
  public float FormationSpeed {get {if(sonic&&State==BattleState.Vulnerable&&(sonic.Kinematics.InAir||sonic.StateMachine.CurrentState is SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.FStateHoming)){sonic.TryGetConfig(out SurgeEngine.Source.Code.Infrastructure.Config.Sonic.HomingConfig config);if(config)return Mathf.Min(50,config.speed*.4f);}return 50;}}
  public int ReleasedVehicles {get;private set;}
  public Vector3 RoadAhead(float distance,out Vector3 tangent){if(chaseRun&&chaseRun.TrySampleAhead(distance,out var point,out tangent))return point; tangent=forward;return sonic?sonic.transform.position+forward*distance:transform.position;}
  public Bounds FormationBounds(){var bounds=new Bounds(sonic?sonic.transform.position+Vector3.up:transform.position,Vector3.one*2);bounds.Encapsulate(new Bounds(transform.position+Vector3.up,Vector3.one*2));var center=bounds.center;foreach(var obj in spawned)if(obj&&obj.GetComponent<SilverSuspendedProp>()&&(obj.transform.position-center).sqrMagnitude<18*18)bounds.Encapsulate(new Bounds(obj.transform.position+Vector3.up,new Vector3(3,3,5)));return bounds;}
  public event Action<BattleState> StateChanged;
  public SilverEncounterPresentation presentation;
  public SilverChaseRun chaseRun;
  public bool PresentationActive => presentation && presentation.IsRunning;
  public void PlayPresentationAction(string suffix,bool repeat=false){Animate(suffix,repeat);}
  CharacterBase sonic; CharacterLife subscribedLife; HomingTarget target;
  readonly Queue<GameObject> lifted=new();
  readonly List<GameObject> spawned=new(); PlayableGraph graph; AnimationClipPlayable clip,previousClip; AnimationMixerPlayable mixer;float animationBlend;
  float elapsed; int wave; Vector3 forward=Vector3.forward,origin; Quaternion initialRotation;
  Vector3 lockedAim; bool initialized; string animationName; bool loop;
  bool meteorLaunched;
  public bool GroundedAfterHit {get;private set;}
  Vector3 hitStart,hitLanding,hitVelocity,bodyRestPosition;bool groundFound,recoveryStarted;float damageDuration=5.05f;
  Mesh groundProbeMesh;
  readonly List<Vector3> groundVertices=new(14000);
  SkinnedMeshRenderer[] bodyRenderers;
  void Awake(){origin=transform.position;initialRotation=transform.rotation;target=GetComponentInChildren<HomingTarget>(true);if(body){body.cullingMode=AnimatorCullingMode.AlwaysAnimate;bodyRestPosition=body.transform.localPosition;bodyRenderers=body.GetComponentsInChildren<SkinnedMeshRenderer>();}}
  void OnEnable(){ResetEncounter();}
  public void ResetEncounter(){if(presentation)presentation.Cancel();Clean();if(body)body.transform.localPosition=bodyRestPosition;if(victoryGoal)victoryGoal.SetActive(false);RemainingHits=hitPoints;ReleasedVehicles=0;wave=0;CompletedAttacks=0;GroundedAfterHit=false;transform.SetPositionAndRotation(origin,initialRotation);initialized=false;ResetMotion();Change(BattleState.Waiting);}
  void Bind(CharacterBase player){if(subscribedLife)subscribedLife.OnDied-=OnPlayerDied;sonic=player;subscribedLife=sonic?sonic.Life:null;if(subscribedLife)subscribedLife.OnDied+=OnPlayerDied;}
  void OnPlayerDied(CharacterBase player){ResetEncounter();foreach(var car in FindObjectsByType<SilverBoostBreakable>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(car.transform.parent&&car.transform.parent.GetComponent<SilverTrackVisibility>()){car.ResetVehicle();car.gameObject.SetActive(true);}}
  public static CharacterBase GameplayPlayer(){var context=FindAnyObjectByType<GameplaySceneContext>();if(!context)return null;var sceneContext=context.GetComponent<Zenject.SceneContext>();return sceneContext&&sceneContext.Container!=null?sceneContext.Container.TryResolve<CharacterBase>():null;}
  void Update(){
   if(!sonic){Bind(GameplayPlayer());if(!sonic)return;}
   if(sonic.Life.IsDead)return;
   if(!initialized){if(!sonic.Camera||sonic.Camera.StateMachine==null||!sonic.Camera.GetCamera())return;forward=Vector3.ProjectOnPlane(sonic.transform.forward,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=transform.forward;initialized=true;sonic.StateMachine.GetState(out FBoost initialBoost);if(initialBoost!=null)initialBoost.BoostEnergy=initialBoost.MaxBoostEnergy;transform.position=sonic.transform.position+forward*10+Vector3.up*1.4f;Change(BattleState.Introduction);if(presentation)presentation.Begin(sonic);}
   if(PresentationActive)return;
   elapsed+=Time.deltaTime; UpdateAnimationBlend();
   if(graph.IsValid()&&loop&&clip.IsValid()&&clip.GetTime()>clip.GetAnimationClip().length)clip.SetTime(0);
   var velocity=sonic.Rigidbody?sonic.Rigidbody.linearVelocity:Vector3.zero;
   var heading=Vector3.ProjectOnPlane(velocity,Vector3.up);
   if(heading.magnitude>5)forward=Vector3.Slerp(forward,heading.normalized,Time.deltaTime*2).normalized;
   if(State!=BattleState.Hit&&State!=BattleState.Defeated&&State!=BattleState.TeleportStart){
    var destination=RoadAhead(State==BattleState.Platforms||State==BattleState.Vulnerable?14:24,out var roadForward)+Vector3.up*(State==BattleState.Platforms||State==BattleState.Vulnerable?2.6f:4.0f);
    if(State==BattleState.TeleportEnd)destination=RoadAhead(16,out roadForward)+Vector3.up*teleportHoverHeight;
    if((State==BattleState.Platforms||State==BattleState.Vulnerable)&&phaseAnchor)destination=phaseAnchor.position;
    transform.position=Vector3.Lerp(transform.position,destination,1-Mathf.Exp(-Time.deltaTime*10));
   }
   if(State!=BattleState.Defeated&&State!=BattleState.Hit&&State!=BattleState.TeleportStart&&State!=BattleState.TeleportEnd){var look=Vector3.ProjectOnPlane(sonic.transform.position-transform.position,Vector3.up);if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(look);}
   switch(State){
    case BattleState.Introduction:if(elapsed>(presentation ? .25f : 4f))Change(BattleState.Telegraph);break;
    case BattleState.Pursuit:if(Time.time>=nextTeleportAt&&elapsed>1.2f)StartTeleport(BattleState.Pursuit);else if(elapsed>pursuitSeconds)Change(BattleState.Telegraph);break;
    case BattleState.Telegraph:if(clip.IsValid()&&ActionTime>=clip.GetAnimationClip().length-.02f)Animate(RemainingHits==1?"sv_smash_charge_loop":CutterAttack?"sv_cutter_charge_loop":wave%2==0?"sv_blast_charge_loop":"sv_press_charge_loop",true);if(elapsed>warningSeconds)Change(BattleState.Throw);break;
    case BattleState.Throw:
     float length=clip.IsValid()?clip.GetAnimationClip().length:1;
     if(!releasedGesture&&ActionTime>=length*(CutterAttack?cutterReleaseNormalized:releaseNormalized)){releasedGesture=true;if(CutterAttack)ReleaseCutter();else ThrowDebris();releases++;ReleasedVehicles++;Released?.Invoke();}
     if(ActionTime>=length-.025f){if(releases>=(OpeningAttack||RemainingHits==1||CutterAttack?1:3)){CompletedAttacks++;Change(BattleState.AttackRecovery);}else{releasedGesture=false;Animate(wave%2==0?"sv_blast_e":"sv_press_e",false,true);}}
     break;
    case BattleState.AttackRecovery:if(elapsed>.22f)Change(BattleState.Platforms);break;
    case BattleState.TeleportStart:TickTeleportStart();break;
    case BattleState.TeleportEnd:if(elapsed>=CurrentClipLength+.06f){nextTeleportAt=Time.time+teleportInterval;Change(teleportResume);}break;
    case BattleState.Platforms:if(elapsed>1.25f)Change(BattleState.Vulnerable);break;
    case BattleState.Vulnerable:if(elapsed>vulnerabilitySeconds){Clean();wave++;StartTeleport(BattleState.Pursuit);}break;
    case BattleState.Hit:
     UpdateKnockdown();
     if(elapsed>.45f&&!recoveryStarted){recoveryStarted=true;Animate("sv_damage_warp",false);}
     if(elapsed>.45f+damageDuration&&GroundedAfterHit){if(RemainingHits<=0)Change(BattleState.Defeated);else{wave++;StartTeleport(BattleState.Pursuit);}}break;
   }
  }
  void Change(BattleState next){State=next;StateChanged?.Invoke(next);elapsed=0;meteorLaunched=false;if(target)target.gameObject.SetActive(next==BattleState.Vulnerable);
   var collider=GetComponent<Collider>();if(collider)collider.enabled=next!=BattleState.Defeated&&next!=BattleState.Hit&&next!=BattleState.TeleportStart&&next!=BattleState.TeleportEnd;
   switch(next){
    case BattleState.Waiting:Animate("sv_idle_loop",true);break;
    case BattleState.Introduction:Animate("sv_warp_appear",false);break;
    case BattleState.Pursuit:if(body)body.transform.localPosition=bodyRestPosition;Animate("sv_move_b_big_loop",true);break;
    case BattleState.TeleportStart:teleportHidden=false;Animate("sv_move_b_warp",false,true);TeleportFlash?.Invoke(transform.position+Vector3.up*.7f,false);break;
    case BattleState.TeleportEnd:SetBodyVisible(true);Animate("sv_warp_appear",false,true);TeleportFlash?.Invoke(transform.position+Vector3.up*.7f,true);break;
    case BattleState.Telegraph:
     lockedAim=sonic.transform.position+Vector3.up*.7f+(sonic.Rigidbody?sonic.Rigidbody.linearVelocity*.4f:Vector3.zero);WarningMarker();if(!CutterAttack)PrepareLift();Animate(RemainingHits==1?"sv_smash_charge_s":CutterAttack?"sv_cutter_charge_s":wave%2==0?"sv_blast_charge_s":"sv_press_charge_s",false);break;
    case BattleState.Throw:releases=0;releasedGesture=false;Animate(RemainingHits==1?"sv_smash_e":CutterAttack?"sv_cutter_e":wave%2==0?"sv_blast_e":"sv_press_e",false,true);break;
    case BattleState.Platforms:
     Clean();transform.position=sonic.transform.position+forward*12+Vector3.up*2.5f;CreatePlatforms();Animate("sv_press_charge_loop",true);break;
    case BattleState.Vulnerable:Animate("sv_idle_loop",true);break;
    case BattleState.Hit:BeginKnockdown();Animate("sv_damage_clash",false);break;
    case BattleState.Defeated:Clean();Animate("sv_dead",false);if(victoryGoal&&sonic){victoryGoal.transform.position=sonic.transform.position+forward*8+Vector3.up*.5f;victoryGoal.SetActive(true);}Defeated?.Invoke();break;
   }
  }
  void BeginKnockdown(){StartRoadKnockdown();}
  void UpdateKnockdown(){TickRoadKnockdown();}
  void LateUpdate(){
   if(PresentationActive)return;
   if(!body||bodyRenderers==null||bodyRenderers.Length==0)return;
   // The extracted clips contain world travel. Keep the pose but let this encounter
   // own translation, including the falling arc and contact with the real road.
   if(!groundProbeMesh)groundProbeMesh=new Mesh();var minimum=Vector3.one*float.PositiveInfinity;var maximum=Vector3.one*float.NegativeInfinity;
   foreach(var renderer in bodyRenderers){renderer.BakeMesh(groundProbeMesh,true);renderer.localBounds=groundProbeMesh.bounds;groundProbeMesh.GetVertices(groundVertices);var matrix=renderer.localToWorldMatrix;foreach(var vertex in groundVertices){var p=matrix.MultiplyPoint3x4(vertex);minimum=Vector3.Min(minimum,p);maximum=Vector3.Max(maximum,p);}}
   if(float.IsInfinity(minimum.y)||float.IsNaN(minimum.y))return;var center=(minimum+maximum)*.5f;float floor=State==BattleState.Hit&&GroundedAfterHit?hitLanding.y:transform.position.y;
   body.transform.position+=new Vector3(transform.position.x-center.x,floor-minimum.y,transform.position.z-center.z);
  }
  void Animate(string suffix,bool repeat,bool restart=false){
   loop=repeat;if(!restart&&animationName==suffix&&graph.IsValid())return;animationName=suffix;
   AnimationClip selected=null;foreach(var action in actions??Array.Empty<AnimationClip>())if(action&&action.name.EndsWith(suffix,StringComparison.Ordinal)){selected=action;break;}
   if(!selected||!body)return;body.applyRootMotion=false;
   if(!graph.IsValid()){graph=PlayableGraph.Create("Silver battle");mixer=AnimationMixerPlayable.Create(graph,2);var output=AnimationPlayableOutput.Create(graph,"Silver body",body);output.SetSourcePlayable(mixer);graph.Play();}
   if(previousClip.IsValid())graph.DestroyPlayable(previousClip);graph.Disconnect(mixer,0);graph.Disconnect(mixer,1);previousClip=clip;
   if(previousClip.IsValid())graph.Connect(previousClip,0,mixer,0);
   clip=AnimationClipPlayable.Create(graph,selected);clip.SetApplyFootIK(false);graph.Connect(clip,0,mixer,1);animationBlend=previousClip.IsValid()?0:1;mixer.SetInputWeight(0,1-animationBlend);mixer.SetInputWeight(1,animationBlend);
  }
  void UpdateAnimationBlend(){if(!mixer.IsValid())return;animationBlend=Mathf.MoveTowards(animationBlend,1,Time.deltaTime/.1f);mixer.SetInputWeight(0,1-animationBlend);mixer.SetInputWeight(1,animationBlend);}

  GameObject Spawn(Vector3 position,Quaternion rotation,GameObject preferred=null){
   if(debrisPrefabs==null||debrisPrefabs.Length==0)return null;
   var obj=new GameObject("Telekinetic original prop");obj.transform.SetPositionAndRotation(position,rotation);
   var visual=Instantiate(preferred?preferred:debrisPrefabs[UnityEngine.Random.Range(0,debrisPrefabs.Length)],obj.transform,false);
   var renderer=visual.GetComponent<Renderer>();if(renderer&&renderer.bounds.size.y>Mathf.Max(renderer.bounds.size.x,renderer.bounds.size.z))visual.transform.localRotation=Quaternion.Euler(90,0,0)*visual.transform.localRotation;
   obj.AddComponent<SilverBoostBreakable>();var powers=GetComponent<SilverPsychicEffects>();if(powers)powers.Outline(obj,true);spawned.Add(obj);return obj;
  }
  void ThrowDebris(){
   if(RemainingHits==1&&meteorFormation){if(meteorLaunched)return;meteorLaunched=true;var meteorStart=RoadAhead(30,out var meteorForward)+Vector3.up*4;var formation=Instantiate(meteorFormation,meteorStart,Quaternion.LookRotation(forward));spawned.Add(formation);var meteorProjectile=formation.AddComponent<SilverTelekineticProjectile>();meteorProjectile.collisionRadius=3;meteorProjectile.Initialize((sonic.transform.position+sonic.Rigidbody.linearVelocity*.2f-meteorStart).normalized*65,sonic,6);return;}
   var right=Vector3.Cross(Vector3.up,forward);int lane=releases%3-1;
   var start=wave%2==0?transform.position+right*lane*3+Vector3.up:lockedAim+right*lane*3+Vector3.up*14;
   var obj=lifted.Count>0?lifted.Dequeue():Spawn(start,Quaternion.LookRotation(forward));if(!obj)return;var lift=obj.GetComponent<SilverSuspendedProp>();if(lift){lift.enabled=false;Destroy(lift);}
   // Aim is locked before release; moving aside remains a valid dodge.
   start=obj.transform.position; lockedAim=sonic.transform.position+Vector3.up*.7f+(sonic.Rigidbody?sonic.Rigidbody.linearVelocity*.22f:Vector3.zero);
   var projectile=obj.AddComponent<SilverTelekineticProjectile>();projectile.Initialize((lockedAim-obj.transform.position).normalized*72,sonic,4);
  }
  void PrepareLift(){if(RemainingHits==1)return;for(int i=OpeningAttack?0:-1;i<=(OpeningAttack?0:1);i++){var point=RoadAhead(21,out var tangent)+Vector3.Cross(Vector3.up,tangent)*i*3+Vector3.up*.05f;var prop=Spawn(point,Quaternion.LookRotation(tangent),OpeningAttack?openingVehicle:null);if(prop){foreach(var c in prop.GetComponentsInChildren<Collider>())c.enabled=false;var lift=prop.AddComponent<SilverSuspendedProp>();lift.battle=this;lift.ahead=21;lift.lane=i*3;lift.height=HeldHeight;lift.duration=warningSeconds;lifted.Enqueue(prop);}}}
  void WarningMarker(){if(!energyMaterial)return;var obj=new GameObject("Telekinetic impact warning");var point=lockedAim-Vector3.up*.6f;var normal=Vector3.up;
   if(sonic&&Physics.Raycast(lockedAim+Vector3.up*10,Vector3.down,out var hit,30,sonic.Config.castLayer,QueryTriggerInteraction.Ignore)){point=hit.point+hit.normal*.035f;normal=hit.normal;}
   obj.transform.SetPositionAndRotation(point,Quaternion.FromToRotation(Vector3.up,normal));spawned.Add(obj);var line=obj.AddComponent<LineRenderer>();line.sharedMaterial=energyMaterial;line.useWorldSpace=false;line.loop=true;line.widthMultiplier=.025f;line.positionCount=40;float radius=RemainingHits==1?3:1.2f;for(int i=0;i<40;i++){float angle=i*Mathf.PI*2/40;line.SetPosition(i,new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*radius);}}
  void CreatePlatforms(){
   var guide=new GameObject("Telekinetic phase route");guide.transform.position=RoadAhead(formationLead,out var phaseForward);var leader=guide.AddComponent<SilverSuspendedProp>();leader.battle=this;leader.height=4.4f;leader.duration=.1f;leader.independentTravel=true;leader.travelSpeed=Mathf.Max(50,sonic.Rigidbody.linearVelocity.magnitude);phaseAnchor=guide.transform;spawned.Add(guide);
   for(int i=0;i<3;i++){
    var pos=sonic.transform.position+forward*(platformStart+i*platformSpacing)+Vector3.up*(.4f+i*.85f);
    var obj=Spawn(pos,Quaternion.LookRotation(forward));if(!obj)continue;
    foreach(var c in obj.GetComponentsInChildren<Collider>())c.enabled=false;
    var bounds=new Bounds();bool first=true;
    foreach(var mesh in obj.GetComponentsInChildren<MeshFilter>()){
     var b=mesh.sharedMesh.bounds;for(int corner=0;corner<8;corner++){var p=b.center+Vector3.Scale(b.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1));p=obj.transform.InverseTransformPoint(mesh.transform.TransformPoint(p));if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);}}
    var box=obj.AddComponent<BoxCollider>();box.center=bounds.center+Vector3.up*(bounds.extents.y-.1f);box.size=new Vector3(Mathf.Max(.5f,bounds.size.x),.2f,Mathf.Max(.5f,bounds.size.z));obj.layer=0;
    var lift=obj.AddComponent<SilverSuspendedProp>();lift.battle=this;lift.ahead=platformStart+i*platformSpacing;lift.lane=0;lift.height=.5f+i*.65f;lift.duration=.35f;lift.independentTravel=true;lift.travelSpeed=Mathf.Max(50,sonic.Rigidbody.linearVelocity.magnitude);
    var mark=new GameObject("Active homing platform");mark.layer=LayerMask.NameToLayer("Homing");if(mark.layer<0)mark.layer=10;mark.transform.SetParent(obj.transform,false);mark.transform.localPosition=bounds.center+Vector3.up*(bounds.extents.y+1.1f);var sphere=mark.AddComponent<SphereCollider>();sphere.radius=.65f;sphere.isTrigger=true;var homing=mark.AddComponent<HomingTarget>();homing.SetDistanceThreshold(.35f);homing.OnTargetReached.AddListener(player=>{mark.SetActive(false);player.StateMachine.SetState<SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.FStateAfterHoming>();player.Rigidbody.linearVelocity+=Vector3.ProjectOnPlane(obj.transform.forward,Vector3.up).normalized*50;});
   }
  }
  public void TakeDamage(Component sender){if(State!=BattleState.Vulnerable||sender is not CharacterBase attacker||attacker.StateMachine.CurrentState is not SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.FStateHoming)return;RemainingHits--;Clean();Change(BattleState.Hit);}
  void Clean(){lifted.Clear();foreach(var obj in spawned)if(obj)Destroy(obj);spawned.Clear();}
  void OnDisable(){ResetMotion();if(presentation)presentation.Cancel();if(subscribedLife)subscribedLife.OnDied-=OnPlayerDied;subscribedLife=null;sonic=null;Clean();if(graph.IsValid())graph.Destroy();animationName=null;}
  void OnDestroy(){if(groundProbeMesh)Destroy(groundProbeMesh);}
 }

 public sealed class SilverTelekineticProjectile:MonoBehaviour
 {
  public float collisionRadius=1.05f;
  Vector3 velocity;CharacterBase target;float life;bool initialized;
  public void Initialize(Vector3 speed,CharacterBase player,float duration){velocity=speed;target=player;life=duration;initialized=true;foreach(var c in GetComponentsInChildren<Collider>())c.enabled=false;}
  void FixedUpdate(){if(!initialized)return;float dt=Time.fixedDeltaTime;var start=transform.position;var end=start+velocity*dt;
   if(target&&!target.Life.IsDead){var center=target.transform.position+Vector3.up*.65f;var segment=end-start;float t=segment.sqrMagnitude>.00001f?Mathf.Clamp01(Vector3.Dot(center-start,segment)/segment.sqrMagnitude):0;
    if(Vector3.Distance(start+segment*t,center)<collisionRadius){if(SilverBoostBreakable.IsBoosting(target)){var breakable=GetComponent<SilverBoostBreakable>();if(breakable){breakable.TakeDamage(target);enabled=false;}else Destroy(gameObject);return;}target.Life.TakeDamage(this);Destroy(gameObject);return;}}
   transform.position=end;transform.Rotate(0,60*dt,20*dt);life-=dt;if(life<=0)Destroy(gameObject);
  }
 }
}







