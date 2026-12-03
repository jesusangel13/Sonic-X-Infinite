using System;
using System.Collections.Generic;
using UnityEngine;
using SirLancelotShadow;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.HUD;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.GoalRing;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Collectables;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Infrastructure.Tools.Managers;
using SurgeEngine.Source.Code.UI;
namespace SirLancelotShadow.Boss {
 public enum LancelotBossState { Dormant,Introduction,Approach,Boost,Sword,Spears,Recovery,Hurt,Wings,AirAttack,Victory,GameOver,Defeated,Complete,Vulnerable }
 [DisallowMultipleComponent]
 public sealed class LancelotBossEncounter : MonoBehaviour,IDamageable {
  [Header("Recursos originales")]
  public LancelotAppearance appearance;
  public LancelotAnimationLibrary library;
  public LancelotSwordSocket weapon;
  public LancelotDoomSpear spearPrefab;
  public LancelotBossHUD hud;
  public GoalRing levelGoal;
  public Camera cinematicCamera;
  public TrailRenderer boostTrail;
  public ParticleSystem[] impactPool;
  public HomingTarget homingTarget;
  public Light cinematicKey;
  public Ring[] arenaRings;
  public LancelotRaceController race;
  public LancelotDuelPresentation duel;
  [Header("Plaza existente: coordenadas globales")]
  public Bounds arena;
  public Vector3 bossSpawn,sonicRetry;
  public Vector3 entranceForward=Vector3.forward;
  [Header("Equilibrio del combate")]
  [Min(3)] public int maxHealth=12;
  [Min(1)] public int damagePerHit=1;
  [Min(1)] public int finalPhaseHealth=2;
  [Range(.3f,2)] public float hitReactionSeconds=.9f;
  [Min(.5f)] public float contactDistance=3;
  public bool FinalPhase {get;private set;}
  public bool FinalHomingConnected {get;private set;}
  [Range(.5f,3)] public float hitInvulnerability=1.2f;
  [Range(1,5)] public float recoverySeconds=2.6f;
  [Range(3,12)] public float skateSpeed=6;
  [Range(10,35)] public float boostSpeed=20;
  [Range(1,4)] public float boostSeconds=2.2f;
  [Range(1,8)] public float swordRange=3;
  [Header("Audio")]
  public SonicXInfinite.Audio.LancelotEncounterMusic encounterMusic;
  public AudioSource cues;
  public AudioClip boostSound,swordSound,spearCharge,spearRelease,wingSound,hitSound,victorySound,defeatSound;
  public LancelotBossState State {get;private set;}=LancelotBossState.Dormant;
  public int Health {get;private set;}
  public bool PhaseTwo {get;private set;}
  public bool Fighting=>State>=LancelotBossState.Approach&&State<=LancelotBossState.AirAttack||State==LancelotBossState.Vulnerable;
  public bool Vulnerable=>Fighting&&(race?race.Vulnerable:(State==LancelotBossState.Recovery||State==LancelotBossState.Hurt||State==LancelotBossState.Approach))&&Time.time>=nextDamage;
  public CharacterBase Player {get;private set;}
  public float StateTime=>timer;
  public int SpearsLaunched {get;private set;}
  public int AcceptedHits {get;private set;}
  public int SwordStrikes {get;private set;}
  public int Boosts {get;private set;}
  public int Retries {get;private set;}
  public int CombatFrames {get;private set;}
  public float CombatSeconds {get;private set;}
  public float WorstFrameMilliseconds {get;private set;}
  public int ActiveSpears {get{int n=0;foreach(var p in spears)if(p&&p.Live)n++;return n;}}
  public string AnimationState {get;private set;}
  public event Action<LancelotBossState> StateChanged;
  readonly List<LancelotDoomSpear> spears=new();
  readonly List<Behaviour> suspended=new();
  readonly List<AudioSource> music=new();readonly List<float> volumes=new();
  readonly Dictionary<Rigidbody,(bool kinematic,Vector3 velocity,Vector3 angular)> heldBodies=new();
  PointMarkerLoadingScreen respawn;bool respawnWasEnabled,goalWasEnabled,playerHeld,leaving;
  Collider[] goalColliders;bool[] goalColliderEnabled;
  Canvas stageHud;bool stageHudWasEnabled,aerialDive;int airCount;Vector3 diveStart,diveEnd;
  float timer,nextDamage,attackDuration,nextShot,fadeTime=-1,outsideTime;
  int sequence,strike,shot;Vector3 boostDirection;Vector3 initialPosition;Quaternion initialRotation;
  int scoreAtEntry;
  Animator Animator=>appearance.animator;
  bool finaleFraming,presentationFitted;
  public void SetFinaleCinematic(bool active){finaleFraming=active;SetCinematic(active);if(active)FrameFinale();}
  void FrameFinale(){if(!cinematicCamera||!Player)return;var up=transform.up;var focus=(transform.position+Player.transform.position)*.5f+up*.8f;float spread=Mathf.Max(8,Vector3.Distance(transform.position,Player.transform.position));var desired=focus-transform.forward*(spread+8)+up*(spread*.4f+4);if(Physics.Linecast(focus,desired,out var obstruction,1,QueryTriggerInteraction.Ignore))desired=obstruction.point+obstruction.normal*.6f;cinematicCamera.transform.position=desired;cinematicCamera.transform.LookAt(focus);}
  void Start(){
   Health=maxHealth;initialPosition=transform.position;initialRotation=transform.rotation;
   Player=FindAnyObjectByType<CharacterBase>();respawn=FindAnyObjectByType<PointMarkerLoadingScreen>();
   var normalHud=FindAnyObjectByType<CharacterStageHUD>();if(normalHud){stageHud=normalHud.GetComponent<Canvas>();stageHudWasEnabled=stageHud.enabled;}
   if(Application.targetFrameRate<=0||Application.targetFrameRate>120)Application.targetFrameRate=120;
   if(levelGoal){goalColliders=levelGoal.GetComponentsInChildren<Collider>(true);goalColliderEnabled=new bool[goalColliders.Length];for(int i=0;i<goalColliders.Length;i++){goalColliderEnabled[i]=goalColliders[i].enabled;goalColliders[i].enabled=false;}}
   if(homingTarget)homingTarget.enabled=false;
   appearance.SetAppearance(false,true);weapon.SetHand(false);
   foreach(var r in appearance.GetComponentsInChildren<Renderer>(true))if(r is SkinnedMeshRenderer sk)sk.updateWhenOffscreen=true;
   Play("Neutral",0);if(hud)hud.Bind(this);if(cinematicCamera)cinematicCamera.enabled=false;if(cinematicKey)cinematicKey.enabled=false;
   if(boostTrail)boostTrail.emitting=false;
   if(race)race.Initialize();if(duel)duel.Initialize();
   // Fixed pool: no projectile Instantiate/Destroy during attacks.
   if(spearPrefab)for(int i=0;i<8;i++){var p=Instantiate(spearPrefab,transform.parent);p.name="Doom Spear Pool "+i;p.gameObject.SetActive(false);spears.Add(p);}
  }
  void OnDestroy(){
   if(encounterMusic)encounterMusic.StopForSceneExit();
   if(Player&&Player.Life!=null)Player.Life.OnDied-=PlayerDied;
   foreach(var p in spears)if(p)Destroy(p.gameObject);
   RestoreSuspended();if(respawn&&respawnWasEnabled)respawn.enabled=true;
   RestoreGoalColliders();SetCinematic(false);
  }
  public bool Contains(Vector3 p,float margin=0){return Mathf.Abs(p.x-arena.center.x)<=arena.extents.x-margin&&Mathf.Abs(p.z-arena.center.z)<=arena.extents.z-margin&&Mathf.Abs(p.y-arena.center.y)<9;}
  public Vector3 Confine(Vector3 p,float margin=2){p.x=Mathf.Clamp(p.x,arena.min.x+margin,arena.max.x-margin);p.z=Mathf.Clamp(p.z,arena.min.z+margin,arena.max.z-margin);return p;}
  void Update(){
   if(!Player||Player.StateMachine==null)return;
   UpdateMusic();
   if(State==LancelotBossState.Dormant){if((race?race.CanBegin():Contains(Player.transform.position,3))&&!Player.Life.IsDead)BeginEncounter();return;}
   timer+=Time.deltaTime;
   if(homingTarget)homingTarget.enabled=Fighting&&(!race||race.TargetAvailable);
   if(Fighting){
    CombatFrames++;CombatSeconds+=Time.unscaledDeltaTime;WorstFrameMilliseconds=Mathf.Max(WorstFrameMilliseconds,Time.unscaledDeltaTime*1000);
    if(Player.Life.IsDead){PlayerDied(Player);return;}
    if(!race&&!Contains(Player.transform.position,-4)){outsideTime+=Time.deltaTime;if(outsideTime>3){ReturnPlayer();outsideTime=0;}}
    else outsideTime=0;
   }
   if(race&&Fighting){race.Tick(Time.deltaTime);return;}
   switch(State){
    case LancelotBossState.Introduction:
     if(duel)duel.TickIntroduction(Time.deltaTime);if(!race)FacePlayer();if(timer>(duel?duel.introductionSeconds:2.8f)){ReleasePlayer();SetCinematic(false);ChangeState(LancelotBossState.Approach);}break;
    case LancelotBossState.Approach:
     FacePlayer();float distance=PlanarDistance();
     if(distance>3.2f)MoveTowards(Player.transform.position,skateSpeed);
     if(timer>1.6f||distance<3.2f)ChooseAttack();break;
    case LancelotBossState.Boost:
     // Explicit state ownership keeps boost animation active through deceleration.
     float deceleration=Mathf.Clamp01((boostSeconds-timer)/.45f);
     MoveGround(transform.position+boostDirection*boostSpeed*deceleration*Time.deltaTime);
     if(timer>.35f&&timer<boostSeconds-.35f&&PlanarDistance()<1.5f)Player.Life.TakeDamage(this);
     if(timer>=boostSeconds)ChangeState(LancelotBossState.Recovery);break;
    case LancelotBossState.Sword:
     if(timer<attackDuration*.22f){FacePlayer();MoveTowards(Player.transform.position,skateSpeed*.65f);}
     if(timer>attackDuration*.12f&&!weapon.InHand){weapon.SetHand(true);PlayCue(swordSound);}
     if(strike<3&&timer>attackDuration*(.3f+strike*.22f)){strike++;SwordStrikes++;Burst(weapon.sword.position);if(PlanarDistance()<swordRange&&Mathf.Abs(Player.transform.position.y-transform.position.y)<2.6f&&Vector3.Dot(transform.forward,(Player.transform.position-transform.position).normalized)>-.1f)Player.Life.TakeDamage(this);}
     if(timer>=attackDuration+.15f)ChangeState(LancelotBossState.Recovery);break;
    case LancelotBossState.Spears:
     FacePlayer();if(timer>=nextShot&&shot<(PhaseTwo?3:1)){LaunchSpear(shot++);nextShot+=.45f;}
     if(timer>=attackDuration+1.6f)ChangeState(LancelotBossState.Recovery);break;
    case LancelotBossState.Recovery:
     FacePlayer();if(timer>=recoverySeconds){if(Health<=maxHealth/2&&!PhaseTwo)ChangeState(LancelotBossState.Wings);else ChangeState(LancelotBossState.Approach);}break;
    case LancelotBossState.Hurt:
     if(timer>.65f)ChangeState(LancelotBossState.Recovery);break;
    case LancelotBossState.Wings:
     if(timer>=2.8f)ChangeState(LancelotBossState.AirAttack);break;
    case LancelotBossState.AirAttack:
     if(!aerialDive){FacePlayer();MoveAir();if(timer>1.1f&&shot<3&&timer>=nextShot){LaunchSpear(shot++);nextShot=timer+.55f;}}
     else {
      if(timer<.9f){FacePlayer();diveStart=transform.position;diveEnd=Confine(Player.transform.position);diveEnd.y=arena.center.y;}
      float dive=Mathf.Clamp01((timer-.9f)/1.4f);var pos=Vector3.Lerp(diveStart,diveEnd,dive);pos.y=arena.center.y+Mathf.Sin(dive*Mathf.PI)*2.8f;transform.position=pos;
      if(timer>1.2f&&timer<2.7f&&Vector3.Distance(Player.transform.position,transform.position+Vector3.up*.8f)<1.7f)Player.Life.TakeDamage(this);
     }
     if(timer>=3.3f){MoveGround(new Vector3(transform.position.x,arena.center.y,transform.position.z));ChangeState(LancelotBossState.Recovery);}break;
    case LancelotBossState.Victory:
     if(duel)duel.TickShadowVictory(Time.deltaTime);else if(timer>1.8f&&strike==0){strike=1;weapon.Toss();PlayCue(swordSound);}
     if(timer>=(duel?1.6f+duel.victoryWalkSeconds+1.2f:6.3f))ChangeState(LancelotBossState.GameOver);break;
    case LancelotBossState.Defeated:
     if(timer>3.2f&&(!duel||duel.SonicHasLanded||timer>5))CompleteLevel();break;
   }
  }
  public void BeginEncounter(){
   if(State!=LancelotBossState.Dormant||!Player)return;
   Health=maxHealth;FinalPhase=FinalHomingConnected=false;AcceptedHits=0;PhaseTwo=false;sequence=0;nextDamage=0;outsideTime=0;
   scoreAtEntry=Stage.Instance?Stage.Instance.Data.Score:0;
   Player.Life.OnDied+=PlayerDied;
   if(respawn){respawnWasEnabled=respawn.enabled;respawn.enabled=false;respawn.StopAllCoroutines();}
   if(levelGoal){goalWasEnabled=levelGoal.enabled;levelGoal.enabled=false;}
   if(race){if(race.isolation)race.isolation.Begin();}else SuspendPursuit();CaptureMusic();
   HoldPlayer();SetCinematic(true);ChangeState(LancelotBossState.Introduction);
  }
  void SuspendPursuit(){
   foreach(var b in FindObjectsByType<MonoBehaviour>()){
    if(b is RadicalHighEncounterDirector||b is RadicalHighTrafficAgent||b is RadicalHighAirEncounter||b is RadicalHighArcadeHazard||b is RadicalHighBuildingEvent){if(b.enabled){suspended.Add(b);b.enabled=false;}var a=b.GetComponentsInChildren<AudioSource>();foreach(var s in a)s.Pause();if((b is RadicalHighTrafficAgent||b is RadicalHighAirEncounter)&&b.TryGetComponent<Rigidbody>(out var rb)&&!heldBodies.ContainsKey(rb)){heldBodies[rb]=(rb.isKinematic,rb.linearVelocity,rb.angularVelocity);rb.isKinematic=true;}}
   }
  }
  void RestoreSuspended(){foreach(var pair in heldBodies)if(pair.Key){pair.Key.isKinematic=pair.Value.kinematic;if(!pair.Key.isKinematic){pair.Key.linearVelocity=pair.Value.velocity;pair.Key.angularVelocity=pair.Value.angular;}}heldBodies.Clear();foreach(var b in suspended)if(b){b.enabled=true;foreach(var a in b.GetComponentsInChildren<AudioSource>())a.UnPause();}suspended.Clear();}
  void ChooseAttack(){
   int turn=sequence++%4;
   if(turn==0){ChangeState(LancelotBossState.Spears);return;}
   if(turn==2){ChangeState(LancelotBossState.Boost);return;}
   if(PhaseTwo&&turn==3){ChangeState(LancelotBossState.AirAttack);return;}
   ChangeState(PlanarDistance()<7?LancelotBossState.Sword:LancelotBossState.Boost);
  }
  public void ChangeState(LancelotBossState state){
   State=state;timer=0;strike=shot=0;
   if(boostTrail){boostTrail.emitting=state==LancelotBossState.Boost;if(!boostTrail.emitting)boostTrail.Clear();}
   switch(state){
    case LancelotBossState.Introduction:
     weapon.SetHand(false);Play("Neutral",0);
     if(race){presentationFitted=false;Animator.Play("Base Layer.Race.Presentation",0,0);Animator.Update(0);race.AlignPresentation();PlayCue(spearCharge);if(duel)duel.BeginIntroduction();}break;
    case LancelotBossState.Approach:weapon.SetHand(false);Play("Patinaje");break;
    case LancelotBossState.Boost:
     weapon.SetHand(false);Play("Boost");if(!race)PlayCue(boostSound);Boosts++;
     var target=Confine(Player.transform.position+Player.transform.right*(sequence%2==0?5:-5));boostDirection=Vector3.ProjectOnPlane(target-transform.position,Vector3.up).normalized;
     if(boostDirection.sqrMagnitude<.1f)boostDirection=transform.forward;transform.rotation=Quaternion.LookRotation(boostDirection);break;
    case LancelotBossState.Sword:weapon.SetHand(false);attackDuration=Length("golpes coonsecutivos espada");Play("Espada");break;
    case LancelotBossState.Spears:weapon.SetHand(false);attackDuration=Length("doom spear");nextShot=.65f;Play("DoomSpears");PlayCue(spearCharge);break;
    case LancelotBossState.Recovery:weapon.SetHand(false);Play("Neutral",0);break;
    case LancelotBossState.Hurt:weapon.SetHand(false);Play("Neutral",0);Burst(transform.position+Vector3.up);PlayCue(hitSound);break;
    case LancelotBossState.Wings:PhaseTwo=true;appearance.SetAppearance(true,true);weapon.SetHand(false);Play("Alas");PlayCue(wingSound);Burst(transform.position+Vector3.up);break;
    case LancelotBossState.AirAttack:appearance.SetAppearance(true,true);aerialDive=airCount++%2==1;weapon.SetHand(aerialDive);nextShot=1.1f;diveStart=transform.position;diveEnd=Confine(Player.transform.position);Play(aerialDive?"Homing":"Vuelo");PlayCue(spearCharge);break;
    case LancelotBossState.Victory:ClearSpears();weapon.SetHand(true);appearance.SetAppearance(false,true);Play("Victoria");PlayCue(victorySound);FadeMusic();SetCinematic(true);if(duel)duel.BeginShadowVictory();break;
    case LancelotBossState.GameOver:if(hud)hud.ShowDefeat();Cursor.visible=true;Cursor.lockState=CursorLockMode.None;PlayCue(defeatSound);break;
    case LancelotBossState.Defeated:ClearSpears();appearance.SetAppearance(false,true);weapon.SetHand(false);Play("Neutral",0);FadeMusic();Burst(transform.position+Vector3.up);Player.Input.PlayerInput.enabled=false;SetCinematic(true);if(duel)duel.BeginSonicVictory();break;
    case LancelotBossState.Vulnerable:ClearSpears();weapon.SetHand(false);appearance.SetAppearance(false,true);PlayRace("Base Layer.Race.Exhausted");Burst(transform.position+transform.up);break;
   }
   StateChanged?.Invoke(state);
  }
  float Length(string label){foreach(var e in library.entries)if(e.label==label)return e.clip.length;return 2;}
  void Play(string alias,float speed=1){
   AnimationState=alias;Animator.speed=1;Animator.SetFloat("PlaybackSpeed",speed);
   string label=alias switch {"Patinaje"=>"shadow patinaje","Boost"=>"boost","Espada"=>"golpes coonsecutivos espada","DoomSpears"=>"doom spear","Alas"=>"shadow alas","Vuelo"=>"Pose Vuelo con las alas","Homing"=>"homing attack","Victoria"=>"pose victoria",_=>null};
   string path="Base Layer.Neutral";if(label!=null)foreach(var e in library.entries)if(e.label==label){path=e.statePath;break;}
   Animator.CrossFadeInFixedTime(path,.16f,0,0);
  }
  float PlanarDistance()=>Vector3.ProjectOnPlane(Player.transform.position-transform.position,Vector3.up).magnitude;
  void FacePlayer(){var d=Vector3.ProjectOnPlane(Player.transform.position-transform.position,Vector3.up);if(d.sqrMagnitude>.01f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),270*Time.deltaTime);}
  void MoveTowards(Vector3 target,float speed){Vector3 delta=Vector3.ProjectOnPlane(target-transform.position,Vector3.up);MoveGround(transform.position+Vector3.ClampMagnitude(delta,speed*Time.deltaTime));}
  void MoveGround(Vector3 p){p=Confine(p);if(Physics.Raycast(new Vector3(p.x,arena.center.y+5,p.z),Vector3.down,out var hit,12,1,QueryTriggerInteraction.Ignore))p.y=hit.point.y;else p.y=arena.center.y;transform.position=p;}
  void MoveAir(){var p=Confine(transform.position);p.y=arena.center.y+Mathf.Sin(Mathf.Clamp01(timer/3.3f)*Mathf.PI)*3.2f;transform.position=p;}
  public void LaunchSpear(int index){
   foreach(var p in spears)if(!p.Live){var from=transform.position+Vector3.up*1.5f+transform.right*((index%2==0?1:-1)*1.25f);p.Prepare(this,from,Player,PhaseTwo?1.05f:1.3f);SpearsLaunched++;return;}
  }
  public void ClearSpears(){foreach(var p in spears)if(p)p.Retire();}
  public void PlayRace(string path,float speed=1){AnimationState=path;Animator.speed=1;Animator.SetFloat("PlaybackSpeed",speed);Animator.CrossFadeInFixedTime(path,.16f,0,0);}
  public void FinishRace(bool success){if(!race||success&&!FinalHomingConnected)return;race.Stop();if(success){Health=0;ChangeState(LancelotBossState.Defeated);}else PlayerDied(Player);}
  public void TakeDamage(Component sender){
   var attacker=sender?sender.GetComponentInParent<CharacterBase>():null;
   if(!attacker||attacker!=Player||!Vulnerable||attacker.Life.IsDead)return;
   var state=attacker.StateMachine.CurrentState;bool boosting=attacker.StateMachine.GetState(out FBoost boost)&&boost.Active;
   bool homing=state is FStateHoming;
   if(!(homing||state is FStateStomp||state is FStateSweepKick||boosting))return;
   // Native homing calls this only on reaching its target; physical attacks must also be in contact.
   var center=homingTarget?homingTarget.transform.position:transform.position+transform.up;
   if(Vector3.Distance(attacker.Rigidbody.position,center)>contactDistance)return;
   if(FinalPhase){
    if(State!=LancelotBossState.Vulnerable||!homing)return;
    FinalHomingConnected=true;Health=0;AcceptedHits++;nextDamage=Time.time+hitInvulnerability;
    PlayCue(hitSound);if(race)FinishRace(true);else ChangeState(LancelotBossState.Defeated);return;
   }
   int threshold=Mathf.Clamp(finalPhaseHealth,1,maxHealth-1);
   Health=Mathf.Max(threshold,Health-damagePerHit);AcceptedHits++;nextDamage=Time.time+hitInvulnerability;
   FinalPhase=Health<=threshold;PhaseTwo=Health<=maxHealth/2;
   if(Stage.Instance)Stage.Instance.Data.AddScore(1000);
   if(race)race.ReactToHit();else ChangeState(LancelotBossState.Hurt);
  }
  void OnTriggerStay(Collider other){var p=other.GetComponentInParent<CharacterBase>();if(p==Player&&Vulnerable)TakeDamage(p);}
  void PlayerDied(CharacterBase p){
   if(!Fighting&&State!=LancelotBossState.Introduction)return;
   if(race)race.Stop();
   if(Stage.Instance)Stage.Instance.Data.State=StageState.Start;
   Player.Input.PlayerInput.enabled=false;var pause=FindAnyObjectByType<PauseHandler>();if(pause&&pause.enabled){pause.enabled=false;suspended.Add(pause);}
   ChangeState(LancelotBossState.Victory);
  }
  void HoldPlayer(){
   if(!Player)return;playerHeld=true;Player.Input.PlayerInput.enabled=false;
   if(Player.StateMachine.GetState(out FBoost boost))boost.Active=false;
   if(!Player.Rigidbody.isKinematic){Player.Rigidbody.linearVelocity=Vector3.zero;Player.Rigidbody.angularVelocity=Vector3.zero;}
   // Keep the authored damage pose for defeat; neutral state for the intro/result.
   if(!Player.Life.IsDead)Player.StateMachine.SetState<FStateIdle>();
   Player.enabled=false;Player.Rigidbody.isKinematic=true;
  }
  void ReleasePlayer(){if(!Player||!playerHeld)return;playerHeld=false;Player.Rigidbody.isKinematic=false;Player.enabled=true;Player.Input.PlayerInput.enabled=true;
   // PlayerInput may rebuild its action instance after the intro. Reconnect through
   // the existing component lifecycle so Sonic retains his original button handlers.
   Player.Input.enabled=false;Player.Input.enabled=true;
  }
  public void Retry(){
   if(State!=LancelotBossState.GameOver)return;
   Retries++;if(duel)duel.ResetPlayerAnimation();FinalPhase=FinalHomingConnected=false;AcceptedHits=0;ClearSpears();SetCinematic(false);if(hud)hud.HideDefeat();
   Player.Life.Load();Player.Flags.Clear();Player.Kinematics.IsKinematic=false;Player.Rigidbody.isKinematic=false;Player.enabled=true;playerHeld=false;
   if(race)race.ResetRace();ReturnPlayer();Player.Load();Player.Life.Load();if(Stage.Instance){Stage.Instance.Data.State=StageState.Playing;Stage.Instance.Data.Score=scoreAtEntry;Stage.Instance.Data.RingCount=0;}
   if(!race&&arenaRings!=null)foreach(var ring in arenaRings)if(ring)ring.Load();
   if(!race)transform.SetPositionAndRotation(initialPosition,initialRotation);Health=maxHealth;PhaseTwo=false;sequence=airCount=0;nextDamage=0;
   appearance.SetAppearance(false,true);weapon.SetHand(false);Animator.Rebind();Animator.Update(0);
   RestoreMusic();Cursor.visible=false;Cursor.lockState=CursorLockMode.Locked;
   // Pursuit remains suspended inside this fight; only restore the pause handler.
   for(int i=suspended.Count-1;i>=0;i--)if(suspended[i] is PauseHandler){suspended[i].enabled=true;suspended.RemoveAt(i);}
   ChangeState(LancelotBossState.Introduction);HoldPlayer();SetCinematic(true);
  }
  void ReturnPlayer(){Player.Rigidbody.position=sonicRetry;Player.Rigidbody.rotation=Quaternion.LookRotation(entranceForward);Player.transform.SetPositionAndRotation(sonicRetry,Quaternion.LookRotation(entranceForward));Player.Rigidbody.linearVelocity=Vector3.zero;Player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();Player.Camera.StateMachine.ClearVolumes();Player.Camera.StateMachine.SetDirection(Player.Rigidbody.rotation.eulerAngles.y,0);foreach(var volume in SurgeEngine.Source.Code.Infrastructure.Custom.Utility.GetVolumesInBounds(sonicRetry))Player.Camera.StateMachine.RegisterVolume(volume);}
  void CompleteLevel(){
   if(State!=LancelotBossState.Defeated)return;State=LancelotBossState.Complete;
   if(homingTarget)homingTarget.enabled=false;
   Player.Life.OnDied-=PlayerDied;SetCinematic(false);ReleasePlayer();
   if(levelGoal){RestoreGoalColliders();levelGoal.enabled=true;levelGoal.OnEnter(Player.Model.Collision,Player);}
   else Debug.LogError("Lancelot: falta la meta original del nivel.");
  }
  public void Leave(bool mainMenu){
   if(leaving)return;leaving=true;if(encounterMusic)encounterMusic.StopForSceneExit();if(race)race.Stop();ClearSpears();Time.timeScale=1;RestoreSuspended();
   if(respawn)respawn.enabled=respawnWasEnabled;if(levelGoal)levelGoal.enabled=goalWasEnabled;
   RestoreGoalColliders();SetCinematic(false);SceneLoader.LoadGameScene("MainMenu","");
  }
  void RestoreGoalColliders(){if(goalColliders==null)return;for(int i=0;i<goalColliders.Length;i++)if(goalColliders[i])goalColliders[i].enabled=goalColliderEnabled[i];}
  public void PlayCue(AudioClip clip){if(cues&&clip)cues.PlayOneShot(clip,.65f);}
  public void Burst(Vector3 at){if(impactPool==null)return;foreach(var p in impactPool)if(p&&!p.IsAlive(true)){p.transform.position=at;p.Play(true);return;}}
  void CaptureMusic(){
   if(encounterMusic&&encounterMusic.isActiveAndEnabled&&encounterMusic.HasTrack){music.Clear();volumes.Clear();fadeTime=-1;encounterMusic.BeginEncounter();return;}
   music.Clear();volumes.Clear();foreach(var a in FindObjectsByType<AudioSource>())if(a.isPlaying&&a.loop&&a.clip&&a.spatialBlend<.1f){music.Add(a);volumes.Add(a.volume);}
  }
  void FadeMusic(){if(encounterMusic&&encounterMusic.HasTrack){fadeTime=-1;encounterMusic.EndEncounter();return;}fadeTime=0;var stage=Stage.Instance;if(stage&&stage.BackgroundMusicEmitter){stage.BackgroundMusicEmitter.AllowFadeout=true;stage.BackgroundMusicEmitter.Stop();}}
  void UpdateMusic(){if(fadeTime<0)return;fadeTime+=Time.unscaledDeltaTime;for(int i=0;i<music.Count;i++)if(music[i]){music[i].volume=volumes[i]*(1-Mathf.Clamp01(fadeTime/1.1f));if(fadeTime>=1.1f)music[i].Stop();}}
  void RestoreMusic(){if(encounterMusic&&encounterMusic.isActiveAndEnabled&&encounterMusic.HasTrack){fadeTime=-1;encounterMusic.RestartEncounter();return;}fadeTime=-1;for(int i=0;i<music.Count;i++)if(music[i]){music[i].volume=volumes[i];music[i].Play();}var stage=Stage.Instance;if(stage&&stage.BackgroundMusicEmitter)stage.BackgroundMusicEmitter.Play();}
  void SetCinematic(bool active){if(cinematicCamera){if(active&&!cinematicCamera.enabled){var focus=transform.position+Vector3.up*.9f;cinematicCamera.transform.position=focus+transform.right*3+transform.forward*5.3f+Vector3.up*1.1f;cinematicCamera.transform.LookAt(focus);cinematicCamera.transform.LookAt(focus-cinematicCamera.transform.right*1.25f);}cinematicCamera.enabled=active;}if(cinematicKey)cinematicKey.enabled=active;if(stageHud)stageHud.enabled=!active&&stageHudWasEnabled;}
  void LateUpdate(){
   if(State==LancelotBossState.Introduction&&race&&!presentationFitted){race.AlignPresentation();presentationFitted=true;}
   if(!duel&&(State==LancelotBossState.Victory||State==LancelotBossState.Defeated)&&!playerHeld)HoldPlayer();
   if(duel&&duel.UpdateCamera())return;
   if(!cinematicCamera||!cinematicCamera.enabled||Time.timeScale==0)return;
   if(finaleFraming){FrameFinale();return;}
   var focus=transform.position+Vector3.up*.9f;
   var offset=transform.right*3+transform.forward*5.3f+Vector3.up*1.1f;
   cinematicCamera.transform.position=Vector3.Lerp(cinematicCamera.transform.position,focus+offset,1-Mathf.Exp(-Time.unscaledDeltaTime*4));
   cinematicCamera.transform.LookAt(focus);
   cinematicCamera.transform.LookAt(focus-cinematicCamera.transform.right*1.25f);
  }
 }
}

