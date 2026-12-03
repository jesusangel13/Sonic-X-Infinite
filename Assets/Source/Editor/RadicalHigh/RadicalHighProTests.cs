using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighProTests
{
 static string Folder=>RadicalHighProAudit.Folder;
 static CharacterBase sonic;static RadicalHighEncounterDirector director;static Rail[] rails;static Spring[] springs;static int phase,index;static float start,lastLog;static bool entered,animation,returned,springState;static int ringsBefore;static Vector3 origin;static List<float> frames=new();static AudioSource music;static float oldMusicTime;static bool wrapped;static RadicalHighAirEncounter[] helis;static int shotsBefore;
 static RadicalHighProTests(){if(File.Exists(Folder+"/pro-tests.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/play-pro.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Field(object o,string name,object value)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(o,value);
 static void Reset(Vector3 p,Vector3 heading,Vector3 velocity){sonic.Flags.Clear();sonic.Life.Load();sonic.Input.PlayerInput.enabled=true;sonic.StateMachine.GetState(out FBoost b);b.Active=false;sonic.Kinematics.IsKinematic=false;sonic.Rigidbody.isKinematic=false;sonic.transform.SetPositionAndRotation(p,Quaternion.LookRotation(heading));sonic.Rigidbody.position=p;sonic.Rigidbody.rotation=sonic.transform.rotation;sonic.Rigidbody.linearVelocity=velocity;sonic.Kinematics.Normal=Vector3.up;sonic.StateMachine.SetState<FStateAir>(true);Physics.SyncTransforms();}
 static void Place(string prefix,float along){var road=director.roads.sectors.First(r=>r.name.StartsWith(prefix));var p=road.Sample(along,out var h)+Vector3.up;Reset(p,h,Vector3.zero);}
 static void BeginRail(){var rail=rails[index];var point=(Vector3)rail.Container.EvaluatePosition(.025f);var tangent=(Vector3)rail.Container.EvaluateTangent(.025f);Reset(point+Vector3.up*1.75f,tangent.normalized,tangent.normalized*38+Vector3.down*6);entered=animation=returned=false;start=Time.time;origin=point;Log("RAIL BEGIN "+rail.name+" length="+rail.Container.CalculateLength());}
 static void BeginSpring(){var spring=springs[index];var forward=Vector3.ProjectOnPlane(spring.Direction,Vector3.up).normalized;Reset(spring.transform.position+Vector3.up,forward,Vector3.zero);spring.OnEnter(sonic.Model.Collision,sonic);springState=sonic.StateMachine.CurrentState is FStateSpring;returned=false;start=Time.time;origin=sonic.Rigidbody.position;Log("SPRING BEGIN "+spring.name+" speed="+spring.Speed+" direction="+spring.Direction);}
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{
 if(phase==0){if(!File.Exists(Folder+"/pro-tests.request"))return;sonic=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!sonic||sonic.StateMachine==null||!director||director.Traffic.Count==0)return;File.Delete(Folder+"/pro-tests.request");RadicalHighDiagnostics.SetValidation(false);Log("INITIAL spawn="+sonic.Rigidbody.position+" dead="+sonic.Life.IsDead+" listeners="+Object.FindObjectsByType<AudioListener>().Length+" targetFPS="+Application.targetFrameRate+" VSync="+QualitySettings.vSyncCount);director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);helis=Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToArray();foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;rails=Object.FindObjectsByType<Rail>().Where(r=>r.name.StartsWith("Rail 0")).OrderBy(r=>r.name).ToArray();springs=Object.FindObjectsByType<Spring>().Where(s=>s.name.StartsWith("Resorte nativo")).OrderBy(s=>s.name).ToArray();index=0;phase=1;BeginRail();return;}
 if(phase==1){entered|=sonic.StateMachine.CurrentState is FStateGrind;animation|=sonic.Animation.StateAnimator.GetCurrentAnimationState().Contains("Grind");returned|=entered&&sonic.StateMachine.CurrentState is FStateGround;
 if(Time.time-start>2&&Time.time-start<2.2f&&index==0)ScreenCapture.CaptureScreenshot(Folder+"/grind-gameplay.png");
 if(Time.time-start<12&&!returned&&!sonic.Life.IsDead)return;Log("RAIL RESULT "+rails[index].name+" naturalEntry="+entered+" animation="+animation+" groundAfter="+returned+" alive="+!sonic.Life.IsDead+" state="+sonic.StateMachine.CurrentState.GetType().Name+" moved="+Vector3.Distance(origin,sonic.Rigidbody.position)+" pos="+sonic.Rigidbody.position);index++;if(index<rails.Length){BeginRail();return;}index=0;phase=2;BeginSpring();return;}
 if(phase==2){springState|=sonic.StateMachine.CurrentState is FStateSpring;returned|=Time.time-start>1&&sonic.StateMachine.CurrentState is FStateGround;if(Time.time-lastLog>.5f){lastLog=Time.time;Log("SPRING SAMPLE "+index+" t="+(Time.time-start)+" pos="+sonic.Rigidbody.position+" velocity="+sonic.Rigidbody.linearVelocity+" state="+sonic.StateMachine.CurrentState.GetType().Name);}
 if(Time.time-start<4&&!returned&&!sonic.Life.IsDead)return;Physics.Raycast(sonic.Rigidbody.position+Vector3.up,Vector3.down,out var hit,5,1,QueryTriggerInteraction.Ignore);Log("SPRING RESULT "+springs[index].name+" nativeState="+springState+" ground="+returned+" floor="+hit.collider?.name+" alive="+!sonic.Life.IsDead);index++;if(index<springs.Length){BeginSpring();return;}Place("S01_",22);start=Time.time;phase=3;music=Object.FindObjectsByType<AudioSource>().First(s=>s.clip&&AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(s.clip))=="f71a104d96e8d874daaf6454db66d80d");music.time=music.clip.length-.7f;oldMusicTime=music.time;return;}
 if(phase==3){wrapped|=music.time<oldMusicTime;oldMusicTime=music.time;if(Time.time-start<1.5f)return;Log("MUSIC wrapped="+wrapped+" loop="+music.loop+" playing="+music.isPlaying);Place("S20_",95);director.enabled=true;Field(director,"nextSpawn",0f);Field(director,"nextAttack",Time.time);foreach(var a in helis){var pos=sonic.Rigidbody.position+Vector3.up*9+Vector3.forward*(a.flank*12);a.transform.position=pos;var rb=a.GetComponent<Rigidbody>();if(rb)rb.position=pos;a.enabled=true;Field(a,"nextAttack",Time.time);}shotsBefore=helis.Sum(a=>a.ShotsFired);start=Time.time;phase=4;return;}
 if(phase==4){frames.Add(Time.unscaledDeltaTime*1000);if(Time.time-start<13)return;frames.Sort();Log("AIR shots="+(helis.Sum(a=>a.ShotsFired)-shotsBefore)+" rotors="+helis.All(a=>a.mainRotor)+" hazardPool="+Object.FindObjectsByType<RadicalHighArcadeHazard>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length);Log("PURSUIT primary="+director.PrimaryPoliceCount+" secondary="+director.SecondaryPoliceCount+" moving="+director.Traffic.Count(c=>c.gameObject.activeSelf&&c.Speed>1));Log("PERFORMANCE medianMs="+frames[frames.Count/2]+" drawCalls="+UnityStats.drawCalls+" triangles="+UnityStats.triangles+" target="+Application.targetFrameRate);ScreenCapture.CaptureScreenshot(Folder+"/city-gameplay.png");Log("END alive="+!sonic.Life.IsDead);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
}
