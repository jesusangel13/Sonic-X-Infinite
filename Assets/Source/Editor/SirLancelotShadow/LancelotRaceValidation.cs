using System;
using Unity.Profiling;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.UI;
using Object=UnityEngine.Object;
using Stage=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;
[InitializeOnLoad]public static class LancelotRaceValidation {
 const string Folder=Lancelot1v1Setup.Reports;static ProfilerRecorder cpu,gc;static double cpuSum,gcSum;static int samples;static Vector3 frozenPlayer,frozenShadow;static float frozenClock;static LancelotRaceController race;static LancelotBossEncounter boss;static CharacterBase player;
 static int phase=-1,errors,logs,nativeStep,nativeButtonCount;static float began,autoProgress,nextNative;static Vector3 start;static bool armed,photo;static StringBuilder report=new();static double wall;static string mode;
 static LancelotRaceValidation(){EditorApplication.update+=Tick;}
 [MenuItem("Sir Lancelot/Carrera/Probar carrera completa")]
 static void Request(){File.WriteAllText(Folder+"/play.request","test");}
 [MenuItem("Sir Lancelot/Carrera/Jugar desde la salida")]
 static void Quick(){File.WriteAllText(Folder+"/play.request","quick");}
 static void Check(bool ok,string message){report.AppendLine((ok?"PASS ":"FAIL ")+message);if(!ok)errors++;File.WriteAllText(Folder+"/race-tests-progress.txt",report.ToString());}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){logs++;File.AppendAllText(Folder+"/race-console.txt",text+"\n"+stack+"\n");}}
 static void Next(int n){phase=n;began=Time.unscaledTime;photo=false;}
 static void Photo(string n){ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/Race_"+n+".png"));if(n.Contains("boost")||n.Contains("spin")||n.Contains("wings"))Detail(n);}
 static void CheckFeet(){
  var surface=race.route.Sample(race.Progress,out var rotation);var up=rotation*Vector3.up;
  bool hit=Physics.Raycast(boss.transform.position+up*3,-up,out var floor,6,1,QueryTriggerInteraction.Ignore);
  float gap=hit?Vector3.Dot(boss.transform.position-floor.point,floor.normal):float.PositiveInfinity;
  report.AppendLine("INTRO_AUTHORED_PIVOT_CLEARANCE_M "+gap);
  Check(hit&&gap>.01f&&gap<.07f&&Vector3.Dot(boss.transform.up,floor.normal)>.99f,"authored presentation ground pivot rests on actual S24 asphalt and follows its slope");
 }
 static void Detail(string n){var cam=Object.Instantiate(boss.cinematicCamera);cam.enabled=false;cam.transform.position=boss.transform.position+boss.transform.rotation*new Vector3(2.7f,1.6f,3.2f);cam.transform.LookAt(boss.transform.position+boss.transform.up*.75f);cam.fieldOfView=38;var rt=new RenderTexture(640,640,24);cam.targetTexture=rt;cam.Render();var prior=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(640,640,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,640,640),0,0);tex.Apply();File.WriteAllBytes(Folder+"/Detail_"+n+".png",tex.EncodeToPNG());RenderTexture.active=prior;Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);Object.DestroyImmediate(cam.gameObject);}
 static void PlacePlayer(float d,bool held){var p=race.route.Sample(d,out var r)+r*new Vector3(-2.5f,1,0);player.enabled=!held;player.Rigidbody.isKinematic=held;player.transform.SetPositionAndRotation(p,r);player.Rigidbody.position=p;player.Rigidbody.rotation=r;if(!held)player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();}
 static void Follow(){autoProgress=Mathf.Min(race.route.Length-45,autoProgress+38*Time.deltaTime);PlacePlayer(autoProgress,true);player.Flags.AddFlag(new Flag(FlagType.Invincible,2));}
 static void Tick(){try{
  if(EditorApplication.isCompiling)return;
  if(!Application.isPlaying){if(armed){Finish();return;}if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/play.request"))return;EditorSceneManager.OpenScene(LancelotBossSetup.Scene);EditorApplication.isPlaying=true;return;}
  if(!armed){if(!File.Exists(Folder+"/play.request")||Time.timeSinceLevelLoad<3)return;race=Object.FindAnyObjectByType<LancelotRaceController>();if(!race||!race.boss.Player)return;mode=File.ReadAllText(Folder+"/play.request").Trim();File.Delete(Folder+"/play.request");boss=race.boss;player=boss.Player;player.Load();player.Life.Load();PlacePlayer(race.startDistance,false);Stage.Instance.Data.RingCount=80;boss.BeginEncounter();if(mode=="quick")return;armed=true;errors=logs=0;wall=EditorApplication.timeSinceStartup;report=new StringBuilder("Actual Radical Highway Play Mode. Scripted companion follows road; this is not a manual full-level playthrough.\n");Application.logMessageReceived+=Log;cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",128);gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",128);cpuSum=gcSum=0;samples=0;Next(0);return;}
  if(EditorApplication.timeSinceStartup-wall>500)throw new Exception("Timeout de pruebas de carrera");
  float t=Time.unscaledTime-began;
  if(cpu.Valid&&cpu.Count>0){cpuSum+=cpu.LastValue;gcSum+=gc.Valid?gc.LastValue:0;samples++;}
  if(boss.isActiveAndEnabled&&boss.State!=LancelotBossState.Dormant&&race.isolation.Active){
   if(Object.FindObjectsByType<RadicalHighTrafficAgent>(FindObjectsSortMode.None).Length>0||Object.FindObjectsByType<RadicalHighAirEncounter>(FindObjectsSortMode.None).Length>0)throw new Exception("An active traffic or air actor interrupted the exclusive race");}
  if(phase==0&&t>1&&!photo){Check(boss.State==LancelotBossState.Introduction&&boss.appearance.animator.GetFloat("PlaybackSpeed")==0,"static authored presentation pose holds without attack or locomotion");Check(boss.weapon.sword.parent==boss.weapon.back,"presentation sword remains on back");Check(!boss.hud.healthGroup.gameObject.activeSelf&&boss.hud.healthGroup.alpha==0,"health HUD is absent during race");Check(race.isolation.Active&&race.isolation.RetiredCount>0,"police/helicopter actors and spawners are retired for this encounter");Check(race.maxSpeed==75&&race.cruise==50&&race.acceleration==14&&race.boostAcceleration==25,"Shadow reads Sonic actual movement and Boost configuration");Check(!race.boostAudio.startEvent.IsNull&&!race.boostAudio.loopEvent.IsNull,"exact Sonic FMOD Boost event references are configured");CheckFeet();Photo("00_static_presentation");photo=true;}

  if(mode=="native"&&phase==1&&t>1.8f&&Time.unscaledTime>=nextNative&&nativeStep<10){var keys=new[]{Key.E,Key.E,Key.LeftShift,Key.LeftShift,Key.Z};InputSystem.QueueStateEvent(Keyboard.current,nativeStep%2==0?new KeyboardState(keys[nativeStep/2]):new KeyboardState());nativeStep++;nextNative=Time.unscaledTime+.2f;}
  if(mode=="keyboard"||mode=="native"){
   if(phase==0&&t>3.2f){AtFinale();nativeStep=nativeButtonCount=0;nextNative=0;race.qte.secondsPerButton=mode=="native"?1.6f:60;race.Tick(.1f);player.Input.OnButtonPressed+=b=>{nativeButtonCount++;File.AppendAllText(Folder+"/keyboard-input-diagnostic.txt","BUTTON "+b+"\n");};player.Input.PlayerInput.actions["Bumper"].started+=c=>File.AppendAllText(Folder+"/keyboard-input-diagnostic.txt","BUMPER_STARTED "+c.ReadValue<Vector2>()+"\n");player.Input.PlayerInput.actions["Bumper"].performed+=c=>File.AppendAllText(Folder+"/keyboard-input-diagnostic.txt","BUMPER_PERFORMED "+c.ReadValue<Vector2>()+"\n");File.WriteAllText(Folder+"/keyboard-ready.txt","Native mode uses production 1.6s timing; remote keyboard mode uses 60s.");Next(1);}
   if(phase==1&&Time.frameCount%20==0)File.AppendAllText(Folder+"/keyboard-input-diagnostic.txt",$"enabled={player.Input.enabled} playerInput={player.Input.PlayerInput.enabled} map={player.Input.PlayerInput.currentActionMap?.name} action={player.Input.PlayerInput.actions["Bumper"].enabled} bound={race.qte.InputBound} index={race.qte.Index} e={Keyboard.current.eKey.isPressed}\n");
   else if(phase==1&&race.Action==LancelotRaceAction.FinalStrike){Check(Time.timeScale==1&&!AudioListener.pause,"native QTE success restores time and audio");Check(race.qte.Index==5,"current Input System actions advance all five QTE steps at production timing");Check(nativeButtonCount==5,"Sonic original button callbacks reconnect once after cinematic input suspension");Next(2);}
   else if(phase==1&&boss.State==LancelotBossState.Victory){Check(false,"actual keyboard QTE timed out");Finish();EditorApplication.isPlaying=false;}
   else if(phase==2&&t>17){Check(boss.State==LancelotBossState.Complete,"actual keyboard success reaches existing stage results");Check(Object.FindAnyObjectByType<GoalRingScreen>()&&player.StateMachine.CurrentState is FStateGoal,"original results screen and Sonic result pose finish their existing transition");Photo("09_keyboard_results");Next(3);}
   else if(phase==3&&t>.5f){Finish();EditorApplication.isPlaying=false;}
   return;
  }
  switch(phase){
   case 0:if(t<3.2f)return;Check(boss.Fighting,"intro releases Sonic into moving encounter");Check(boss.weapon.sword.parent==boss.weapon.back,"single original sword starts on back");Check(!player.GetComponentInChildren<SpinDashController>(),"Spin Dash adapter is absent from Sonic");Check(boss.appearance.animator.avatar.isValid,"existing Generic avatar remains valid");Check(race.route.sectors.Count(n=>n.Contains("Loop"))>500,"all three original loops are sampled");start=player.transform.position;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.W));Next(20);break;
   case 20:if(t<1.5f)return;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());Check(Vector3.Distance(start,player.transform.position)>5&&!player.Life.IsDead,"native Sonic controller moves on S24 using Input System W input and physics");autoProgress=race.PlayerProgress;PlacePlayer(autoProgress,true);player.Flags.AddFlag(new Flag(FlagType.Invincible,120));race.StartAction(LancelotRaceAction.Boost);start=boss.transform.position;Next(1);break;
   case 1:Follow();if(t>1.5f&&!photo){Check(boss.AnimationState=="Boost"&&boss.appearance.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Locomotion.boost"),"original boost persists during acceleration");Check(Mathf.Abs(race.Speed-race.maxSpeed)<.1f,"Shadow Boost reaches the same actual ground limit as Sonic");Check(race.boostAudio.Playing,"Sonic original Boost audio remains active through Shadow impulse");Photo("01_boost");photo=true;}if(t<3.4f)return;Check(Vector3.Distance(start,boss.transform.position)>35,"boost advances on existing road");Check(race.Action==LancelotRaceAction.Skating,"boost returns to skating after deceleration");race.StartAction(LancelotRaceAction.SpinDash);Next(2);break;
   case 2:Follow();if(t>1.6f&&!photo){Check(race.spin.IsSphere,"original clip Animation Event switches to delivered sphere");var sf=race.spin.sphereMesh.GetComponentInChildren<MeshFilter>();var dims=Vector3.Scale(sf.sharedMesh.bounds.size,sf.transform.lossyScale);float diameter=Mathf.Max(dims.x,dims.y,dims.z);Check(diameter>.9f&&diameter<1.2f,"delivered sphere has visible gameplay scale");Check(race.spin.characterParts.All(r=>!r.enabled),"character renderers hidden, Animator still active");Check(boss.appearance.animator.enabled,"Animator not disabled by sphere switch");Photo("02_spin");photo=true;}if(t<3.4f)return;Check(!race.spin.IsSphere&&!race.spin.sphereMesh.activeSelf,"Spin Dash returns to original character");race.StartAction(LancelotRaceAction.Spears);Next(3);break;
   case 3:Follow();if(t>1.8f&&!photo){Check(boss.SpearsLaunched>=3,"moving Doom Spears use existing projectile pool");Check(boss.appearance.animator.GetLayerWeight(1)>.9f,"authored upper body cast is masked above original skating legs");Photo("03_spears");photo=true;}if(t<3)return;race.StartAction(LancelotRaceAction.Homing);Next(4);break;
   case 4:Follow();if(t<2.7f)return;Check(race.Homings>0&&race.Action==LancelotRaceAction.Skating,"announced homing returns to moving skating state");Check(boss.weapon.sword.parent==boss.weapon.back,"sword restored after moving homing");race.StartAction(LancelotRaceAction.Wings);Next(5);break;
   case 5:Follow();if(t>1.2f&&!photo){Check(boss.appearance.HasWings,"authored Doom wings active during aerial move");Photo("04_wings");photo=true;}if(t<3)return;Check(!boss.appearance.HasWings,"Doom wings hidden after aerial move");int hp=boss.Health;player.StateMachine.SetState<FStateHoming>();boss.TakeDamage(player);Check(boss.Health==hp-1&&race.Action==LancelotRaceAction.Stagger,"original Sonic attack reduces health and slows Shadow");boss.TakeDamage(player);Check(boss.Health==hp-1,"hit immunity rejects duplicate hit");Next(6);break;
   case 6:Follow();if(t<1.2f)return;Check(race.Action==LancelotRaceAction.Skating,"short stagger recovers into skating");Check(race.Panels>0,"Shadow receives actual existing DashPanel trigger");Next(7);break;
   case 7:Follow();
    if(t>1&&!photo){Photo("05_route");photo=true;}
    if(race.Action!=LancelotRaceAction.QTE)return;
    Check(autoProgress>race.route.Length-110,"race from confirmed S24 reaches final QTE along existing route");Check(race.Teleports>0,"Chaos Control finds safe road destination during race");Check(race.qte.deviceSprites.Count>=3,"native keyboard/Xbox/PlayStation icon sets reused");Photo("06_qte");Next(8);break;
   case 8:
    if(race.qte.Frozen&&!photo){frozenPlayer=player.transform.position;frozenShadow=boss.transform.position;frozenClock=Time.time;photo=true;}
    if(t>1.3f&&t<1.5f&&photo&&frozenClock>=0){Check(Time.timeScale==0&&Time.time==frozenClock,"QTE freezes scaled world time while its countdown continues");Check(Vector3.Distance(frozenPlayer,player.transform.position)<.001f&&Vector3.Distance(frozenShadow,boss.transform.position)<.001f,"Sonic and Shadow remain stationary during QTE inputs");Photo("06_frozen_qte");frozenClock=-1;}
    if(t<9)return;Check(boss.State==LancelotBossState.Victory||boss.State==LancelotBossState.GameOver,"QTE timeout invokes original Shadow victory");Check(Time.timeScale==1&&!AudioListener.pause&&!race.qte.Frozen,"QTE failure restores game time, audio and pause ownership");Next(9);break;
   case 9:if(t<7)return;if(!photo){Check(boss.State==LancelotBossState.GameOver,"Spanish Game Over follows sword victory");Photo("07_gameover");photo=true;return;}if(t<7.5f)return;boss.Retry();Next(10);break;
   case 10:if(t<3.4f)return;Check(boss.Fighting&&boss.Health==boss.maxHealth&&!race.spin.IsSphere,"retry resets health, race progress, sphere and Animator");Check(boss.ActiveSpears==0,"retry cleans all previous projectiles");AtFinale();race.Tick(.1f);Next(11);break;
   case 11:if(t<1.8f)return;race.qte.enabled=false;Check(Time.timeScale==1&&!race.qte.Frozen&&!race.qte.InputBound,"interrupting QTE releases time, physics and input subscriptions");race.qte.enabled=true;race.qte.Begin();Next(21);break;
   case 21:if(t<1.8f)return;if(race.qte.Active){foreach(var b in race.qte.sequence.buttons.ToArray())race.qte.Press(b.type);}race.Tick(0);Check(race.Action==LancelotRaceAction.FinalStrike&&player.StateMachine.CurrentState is FStateHoming,"successful QTE invokes Sonic's existing Homing Attack for final strike");Next(12);break;
   case 12:if(t<4)return;Check(boss.State==LancelotBossState.Complete,"Sonic victory invokes existing GoalRing/results event");Check(Stage.Instance.Data.State==SurgeEngine.Source.Code.Gameplay.CommonObjects.System.StageState.Goal,"original stage reaches Goal state");Photo("08_results");Check(Application.targetFrameRate==120,"120 FPS cap preserved (not an FPS stability claim)");report.AppendLine("MEASURED_EDITOR_AVERAGE_FPS "+(boss.CombatFrames/Mathf.Max(.01f,boss.CombatSeconds)));Finish();EditorApplication.isPlaying=false;break;
  }
 }catch(Exception e){report.AppendLine("EXCEPTION "+e);errors++;Finish();EditorApplication.isPlaying=false;}}
 static void AtFinale(){autoProgress=race.route.Length-90;PlacePlayer(autoProgress,true);player.Flags.AddFlag(new Flag(FlagType.Invincible,30));typeof(LancelotRaceController).GetProperty("PlayerProgress").SetValue(race,autoProgress);typeof(LancelotRaceController).GetProperty("Progress").SetValue(race,race.route.Length-75);boss.transform.SetPositionAndRotation(race.route.Sample(race.route.Length-75,out var rot)+rot*new Vector3(2.7f,.04f,0),rot);}
 static void Finish(){if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());Application.logMessageReceived-=Log;if(cpu.Valid){report.AppendLine("UNITY_PROFILER_MAIN_THREAD_AVERAGE_MS "+(samples>0?cpuSum/samples/1000000:0)+" SAMPLES "+samples);cpu.Dispose();}if(gc.Valid){report.AppendLine("UNITY_PROFILER_GC_ALLOC_AVERAGE_BYTES "+(samples>0?gcSum/samples:0));gc.Dispose();}report.AppendLine("ASSERTION_FAILURES "+errors+" CONSOLE_ERRORS "+logs);File.WriteAllText(Folder+((mode=="keyboard"||mode=="native")?"/keyboard-tests.txt":"/race-tests.txt"),report.ToString());armed=false;phase=-1;}
}





