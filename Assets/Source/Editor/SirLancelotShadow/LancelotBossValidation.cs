using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using SurgeEngine.Source.Code.Gameplay.UI;
using Object=UnityEngine.Object;
using Stage=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;
[InitializeOnLoad]public static class LancelotBossValidation {
 const string Folder=LancelotBossAudit.Report;
 static LancelotBossEncounter boss;static CharacterBase player;
 static int phase=-1;static float began;static double wallStart;static int initialRings;static Vector3 boostStart,lockedDirection;
 static bool captured,armed;static StringBuilder report=new();static List<string> errors=new();
 static readonly HashSet<LancelotBossState> naturalStates=new();static int naturalFrames;static float naturalSeconds;static int lastFrame=-1;
 static LancelotBossValidation(){EditorApplication.update+=Tick;}
 [MenuItem("Sir Lancelot/Combate/Probar combate completo")]
 public static void Request(){File.WriteAllText(Folder+"/play.request","run");}
 static void Check(bool ok,string message){report.AppendLine((ok?"PASS ":"FAIL ")+message);if(!ok)errors.Add(message);File.WriteAllText(Folder+"/combat-progress.txt",report.ToString());}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(text+"\n"+stack);}
 static void Next(int n){phase=n;began=Time.time;captured=false;}
 static void Photo(string name){ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/Boss_"+name+".png"));}
 static void PositionPlayer(Vector3 p){player.Rigidbody.isKinematic=false;player.Rigidbody.position=p;player.transform.position=p;player.Rigidbody.linearVelocity=Vector3.zero;player.StateMachine.SetState<FStateIdle>();Physics.SyncTransforms();}
 static void Tick(){try{
  if(EditorApplication.isCompiling)return;
  if(!Application.isPlaying){
   if(armed){Finish(false);return;}
   if(!File.Exists(Folder+"/play.request")||EditorApplication.isPlayingOrWillChangePlaymode)return;
   EditorSceneManager.OpenScene(LancelotBossSetup.Scene);LancelotBossSetup.Polish();EditorApplication.isPlaying=true;return;
  }
  if(!armed){
   if(!File.Exists(Folder+"/play.request"))return;
   boss=Object.FindAnyObjectByType<LancelotBossEncounter>();player=Object.FindAnyObjectByType<CharacterBase>();
   if(!boss||!player||player.StateMachine==null||!boss.Player||Time.timeSinceLevelLoad<3)return;
   File.Delete(Folder+"/play.request");armed=true;phase=-1;wallStart=EditorApplication.timeSinceStartup;Application.logMessageReceived+=Log;
   report=new StringBuilder("Sir Lancelot boss — actual Radical Highway Play Mode\n");errors.Clear();
   Check(boss.appearance.animator.avatar.isValid&&!boss.appearance.animator.applyRootMotion,"existing Generic avatar valid, Root Motion off");
   Check(boss.appearance.GetComponentsInChildren<Animator>(true).Length==1,"one character Animator");
   Check(boss.library.entries.Length==11,"all eleven verified original clips reused");
   Check(boss.levelGoal&&boss.levelGoal.GetComponentsInChildren<Collider>().All(c=>!c.enabled),"original goal gated before fight");
   player.Load();player.Life.Load();PositionPlayer(boss.sonicRetry);Stage.Instance.Data.RingCount=50;
   boss.BeginEncounter();Next(0);return;
  }
  if(EditorApplication.timeSinceStartup-wallStart>180)throw new Exception("Play Mode test timed out");
  float t=Time.time-began;
  switch(phase){
   case 0:
    if(t<.5f)return;
    if(!captured){Photo("01_entrada");captured=true;}
    if(t<3.2f)return;
    Check(boss.Fighting,"entrance transitions into combat");Check(boss.weapon.sword.parent==boss.weapon.back,"sword initially on back");
    Check(Object.FindObjectsByType<LancelotBossEncounter>().Length==1,"one boss instance");
    Check(!Object.FindAnyObjectByType<SurgeEngine.Source.Code.UI.PointMarkerLoadingScreen>().enabled,"automatic respawn suspended only for boss");
    boostStart=boss.transform.position;boss.ChangeState(LancelotBossState.Boost);Next(1);break;
   case 1:
    if(t>.35f&&t<boss.boostSeconds-.05f){Check(boss.State==LancelotBossState.Boost&&boss.AnimationState=="Boost"&&boss.appearance.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Locomotion.boost"),"boost owns original clip throughout impulse");if(!captured){Photo("02_boost");captured=true;}}
    if(t<boss.boostSeconds+.12f)return;
    Check(Vector3.Distance(boostStart,boss.transform.position)>1,"boost moves the boss on existing asphalt");Check(boss.State==LancelotBossState.Recovery,"boost decelerates into recovery");
    PositionPlayer(boss.transform.position+boss.transform.forward*2+Vector3.up);boss.ChangeState(LancelotBossState.Sword);Next(2);break;
   case 2:
    if(t>.65f&&!captured){Check(boss.weapon.InHand&&boss.weapon.sword.parent==boss.weapon.hand,"single sword equipped on original right hand");Check(boss.GetComponentsInChildren<MeshRenderer>(true).Count(r=>r.name=="Sword")==1,"no duplicate swords");Photo("03_espada");captured=true;}
    if(t<3.4f)return;Check(boss.weapon.sword.parent==boss.weapon.back,"sword returns to back after combo");Check(boss.SwordStrikes==3,"three timed original sword strike windows");
    PositionPlayer(boss.sonicRetry);boss.ChangeState(LancelotBossState.Spears);Next(3);break;
   case 3:
    if(t<1.73f)return;
    var spear=Object.FindObjectsByType<LancelotDoomSpear>().FirstOrDefault(p=>p.Live);
    if(!captured&&spear){lockedDirection=spear.LockedDirection;Check(Vector3.Dot(lockedDirection,(player.transform.position+Vector3.up*.15f-spear.transform.position).normalized)>.98f,"spear warning aims at current Sonic position");Photo("04_doom_spear");PositionPlayer(player.transform.position+Vector3.right*5);captured=true;}
    if(t<2.15f)return;
    if(spear)Check(Vector3.Dot(lockedDirection,spear.LockedDirection)>.999f,"projectile direction stays locked after Sonic dodges");
    Check(boss.SpearsLaunched>0,"actual pool launched Doom Spear");boss.ClearSpears();boss.ChangeState(LancelotBossState.Recovery);
    PositionPlayer(boss.sonicRetry);player.Flags.Clear();Stage.Instance.Data.RingCount=20;initialRings=20;
    var direct=Object.FindObjectsByType<LancelotDoomSpear>(FindObjectsInactive.Include).First();direct.Prepare(boss,player.transform.position+Vector3.forward*7,player,.5f);Next(4);break;
   case 4:
    if(t<1.2f)return;Check(Stage.Instance.Data.RingCount<initialRings&&!player.Life.IsDead,"Doom Spear uses original ring loss, no second Sonic health");boss.ClearSpears();
    boss.ChangeState(LancelotBossState.Wings);Next(5);break;
   case 5:
    if(t>1&&!captured){Check(boss.appearance.HasWings&&boss.appearance.wingRenderers.All(r=>r.enabled),"Doom wings activate on shared rig");Photo("05_alas");captured=true;}
    if(t<3.3f)return;Check(boss.State==LancelotBossState.AirAttack,"wing phase enters original flight pose");
    boss.ChangeState(LancelotBossState.AirAttack);Next(51);break;
   case 51:
    if(t>1&&!captured){Check(boss.AnimationState=="Homing"&&boss.weapon.InHand,"second aerial attack uses original homing animation and equipped sword");captured=true;Photo("05b_homing_aereo");}
    if(t<3.5f)return;
    boss.ChangeState(LancelotBossState.Recovery);PositionPlayer(boss.sonicRetry);player.Flags.Clear();Stage.Instance.Data.RingCount=0;player.Life.TakeDamage(boss);Next(6);break;
   case 6:
    if(t<2)return;
    if(!captured){Check(boss.State==LancelotBossState.Victory,"zero rings triggers Shadow victory through real CharacterLife");Check(boss.weapon.Tossing,"victory sword is thrown, not hidden");Check(boss.ActiveSpears==0,"all projectiles cleaned on defeat");Photo("06_victoria");captured=true;}
    if(t>3.6f&&t<3.7f)Check(Vector3.Distance(boss.weapon.sword.lossyScale,boss.weapon.hand.lossyScale*boss.weapon.handScale.x)<.05f,"thrown sword preserves original world scale");
    if(t<6.8f)return;Check(boss.State==LancelotBossState.GameOver&&boss.hud.defeatGroup.gameObject.activeSelf,"Spanish Game Over after original victory pose");
    Check(boss.cinematicCamera.enabled,"independent camera shows actual Radical Highway");
    Next(60);break;
   case 60:
    if(t<1.3f)return;if(!captured){Photo("07_fin_del_juego");captured=true;}
    if(t<2)return;boss.hud.retry.onClick.Invoke();Next(7);break;
   case 7:
    if(t<3.2f)return;Check(boss.Health==boss.maxHealth&&!player.Life.IsDead&&boss.Retries==1,"retry button restores health and Sonic");
    Check(!boss.PhaseTwo&&!boss.appearance.HasWings&&boss.weapon.sword.parent==boss.weapon.back,"retry restores wings and back sword");Check(boss.ActiveSpears==0&&Object.FindObjectsByType<LancelotBossEncounter>().Length==1,"retry has no old projectiles or duplicate boss");
    Check(boss.arenaRings.Length==12&&boss.arenaRings.All(r=>r.gameObject.activeSelf),"retry restores twelve original ring pickups");
    Stage.Instance.Data.RingCount=99;boss.ChangeState(LancelotBossState.Recovery);PositionPlayer(boss.transform.position+boss.transform.forward*4+Vector3.up);
    player.StateMachine.SetState<FStateHoming>().SetTarget(boss.homingTarget);Next(81);break;
   case 81:
    if(t<1)return;Check(boss.Health==boss.maxHealth-1,"original homing target and physical ReachTarget damage the boss");PositionPlayer(boss.sonicRetry);player.Flags.AddFlag(new Flag(FlagType.Invincible,30));naturalStates.Clear();naturalFrames=0;naturalSeconds=0;Next(82);break;
   case 82:
    naturalStates.Add(boss.State);if(Time.frameCount!=lastFrame){lastFrame=Time.frameCount;naturalFrames++;naturalSeconds+=Time.unscaledDeltaTime;}
    if(t<24)return;
    Check(naturalStates.Contains(LancelotBossState.Boost)&&naturalStates.Contains(LancelotBossState.Spears)&&naturalStates.Contains(LancelotBossState.Recovery),"natural AI chooses attacks and counterattack pauses without forced states");
    Check(boss.Contains(boss.transform.position,1),"natural AI remains inside existing plaza");
    report.AppendLine($"PERFORMANCE actual Editor Game View: frames={naturalFrames} seconds={naturalSeconds:F2} meanFPS={naturalFrames/Mathf.Max(.001f,naturalSeconds):F1} cap={Application.targetFrameRate}; includes editor overhead; no stable 120 FPS claim.");
    player.Flags.Clear();PositionPlayer(boss.sonicRetry);Next(8);break;
   case 8:
    if(t<1.3f)return;
    boss.ClearSpears();boss.ChangeState(LancelotBossState.Recovery);
    player.StateMachine.SetState<FStateHoming>();int hp=boss.Health;boss.TakeDamage(player);boss.TakeDamage(player);player.StateMachine.SetState<FStateIdle>();
    Check(boss.Health==hp-1,"valid homing hit reduces one HP; duplicate same-frame hit rejected");
    if(boss.Health==boss.maxHealth/2&&!boss.PhaseTwo){PositionPlayer(boss.sonicRetry);Next(83);}
    else if(boss.Health>0){PositionPlayer(boss.sonicRetry);Next(8);}
    else {Check(boss.State==LancelotBossState.Defeated,"twelve separate valid hits defeat Shadow");Next(9);}break;
   case 83:
    if(t<4)return;Check(boss.PhaseTwo&&boss.appearance.HasWings,"half health automatically starts Doom wing phase");Next(8);break;
   case 9:
    if(t<9)return;
    Check(boss.State==LancelotBossState.Complete&&Stage.Instance.Data.State==StageState.Goal,"boss death finishes original stage");
    Check(Object.FindAnyObjectByType<GoalRingScreen>()!=null,"existing Sonic results screen created");Check(boss.ActiveSpears==0,"no projectiles after Sonic victory");Photo("08_resultados_sonic");Next(10);break;
   case 10:if(t<1)return;Finish(true);break;
  }
 }catch(Exception e){errors.Add(e.ToString());Finish(true);}}
 static void Finish(bool stop){
  report.AppendLine("ERRORS "+errors.Count+"\n"+string.Join("\n",errors));File.WriteAllText(Folder+"/combat-tests.txt",report.ToString());
  Application.logMessageReceived-=Log;armed=false;phase=-1;if(stop)EditorApplication.isPlaying=false;
 }
}
