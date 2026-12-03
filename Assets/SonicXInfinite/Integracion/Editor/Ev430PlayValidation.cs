using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.System;
[InitializeOnLoad] public static class Ev430PlayValidation {
 const string Q="Logs/SilverIntro3D_20261113/";
 static double next;static int run,lastShot=-2;static bool tracking;static float completeAt=-1;static int sample;static bool restartSent;static Keyboard testKeys;static float releaseAt;static bool flashCaptured;static bool boostTested;static bool visualOnly;
 static Ev430PlayValidation(){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}
 static void Log(string message,string stack,LogType type){if(tracking&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))File.AppendAllText(Q+"play_errors.txt",type+": "+message+"\n"+stack+"\n");}
 static void Tick(){try{
  if(File.Exists(Q+"play.request")&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating){var command=File.ReadAllText(Q+"play.request").Trim();File.Delete(Q+"play.request");
   if(command=="start"||command=="visual"){visualOnly=command=="visual";tracking=true;run=0;lastShot=-2;next=0;completeAt=-1;restartSent=false;sample=-1;flashCaptured=false;boostTested=false;File.WriteAllText(Q+"play_samples.jsonl","");File.WriteAllText(Q+"play_errors.txt","");EditorApplication.isPlaying=true;}
   if(command=="stop"){File.AppendAllText(Q+"play_events.txt","Stopped at "+DateTime.Now+"\n");tracking=false;EditorApplication.isPlaying=false;}
   if(command=="boost"){var player=SilverChaseBattle.GameplayPlayer();if(player){testKeys=InputSystem.AddDevice<Keyboard>("Ev430Validation");player.Input.PlayerInput.actions.devices=new InputDevice[]{testKeys,Mouse.current};InputSystem.QueueStateEvent(testKeys,new KeyboardState(Key.LeftShift,Key.W));releaseAt=Time.time+1;File.AppendAllText(Q+"play_events.txt","Native keyboard boost test at "+Time.time+" bindings="+player.Input.PlayerInput.actions["XAction"].ToString()+"\n");}}
   if(command=="restart"){var player=SilverChaseBattle.GameplayPlayer();if(player){player.Life.DieFromFall();File.AppendAllText(Q+"play_events.txt","Native Life.DieFromFall requested at "+Time.time+"\n");restartSent=true;}}
  }
  if(!tracking||!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(testKeys!=null&&Time.time>releaseAt){InputSystem.QueueStateEvent(testKeys,new KeyboardState());InputSystem.RemoveDevice(testKeys);testKeys=null;var player=SilverChaseBattle.GameplayPlayer();if(player)player.Input.PlayerInput.actions.devices=null;}
  var b=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var p=SilverChaseBattle.GameplayPlayer();if(!b||!p||!b.presentation||!b.presentation.sequence3D)return;var s=b.presentation.sequence3D;
  if(s.IsRunning&&!flashCaptured&&s.TimeSeconds>2.65f){ScreenCapture.CaptureScreenshot(Q+"hand_flash.png");flashCaptured=true;}
  if(s.IsRunning&&s.CurrentShot!=lastShot){if(s.CurrentShot==0){run++;completeAt=-1;flashCaptured=false;sample=-1;boostTested=false;}lastShot=s.CurrentShot;ScreenCapture.CaptureScreenshot(Q+$"play_{run}_shot_{lastShot+1}.png");}
  if(!s.IsRunning&&lastShot>=0&&completeAt<0){completeAt=Time.time;ScreenCapture.CaptureScreenshot(Q+$"play_{run}_handoff.png");File.AppendAllText(Q+"play_events.txt",$"Intro {run} complete at {Time.time}; completed={s.Completed}; director={s.director.time}; restartSent={restartSent}\n");lastShot=-1;}
  if(s.IsRunning&&(int)s.TimeSeconds!=sample){sample=(int)s.TimeSeconds;ScreenCapture.CaptureScreenshot(Q+$"mid_{run}_{sample:00}.png");}
  if(!visualOnly&&!s.IsRunning&&completeAt>=0&&!boostTested&&Time.time-completeAt>.5f){boostTested=true;File.WriteAllText(Q+"play.request","boost");}
  if(!s.IsRunning&&completeAt>=0&&Time.time-completeAt>6f){if(!visualOnly&&run==1&&!restartSent)File.WriteAllText(Q+"play.request","restart");if(run>=2||visualOnly)File.WriteAllText(Q+"play.request","stop");}
  if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.5;p.StateMachine.GetState(out FBoost boost);var m=b.GetComponent<SilverBattleMusic>();var a=s.effects;float rms=0;if(a&&a.isPlaying){var samples=new float[256];a.GetOutputData(samples,0);rms=Mathf.Sqrt(samples.Sum(v=>v*v)/samples.Length);}
  var row=new {run,t=Time.time,frame=Time.frameCount,intro=s.IsRunning,shot=s.CurrentShot,clipTime=s.TimeSeconds,input=p.Input.PlayerInput.inputIsActive,dead=p.Life.IsDead,invincible=p.Flags.HasFlag(FlagType.Invincible),constraints=p.Rigidbody.constraints.ToString(),boost=boost?.BoostEnergy,maxBoost=boost?.MaxBoostEnergy,gameCamera=p.Camera.GetCamera().enabled,cinemaCamera=s.outputCamera.enabled,state=b.State.ToString(),hits=b.RemainingHits,musicStarts=m?m.Starts:0,music=m&&m.Playing,musicTime=m&&m.source?m.source.time:0,effects=a&&a.isPlaying,effectsTime=s.IsRunning?s.TimeSeconds:0,rms,video=UnityEngine.Object.FindObjectsByType<VideoPlayer>(FindObjectsSortMode.None).Count(v=>v.isPlaying),cinemaActive=s.contentPivot.gameObject.activeInHierarchy,nativeSonicVisible=p.GetComponentsInChildren<Renderer>().Count(r=>r.enabled&&!r.forceRenderingOff),nativeSilverVisible=b.body.GetComponentsInChildren<Renderer>().Count(r=>r.enabled&&!r.forceRenderingOff),x=p.transform.position.x,y=p.transform.position.y,z=p.transform.position.z};
  File.AppendAllText(Q+"play_samples.jsonl",Newtonsoft.Json.JsonConvert.SerializeObject(row)+"\n");
 }catch(Exception e){File.AppendAllText(Q+"play_probe_errors.txt",e+"\n");tracking=false;}}
}







