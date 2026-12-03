using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighActionValidation
{
 static string Folder=>RadicalHighActionSetup.Folder;static CharacterBase sonic;static RadicalHighEncounterDirector director;static int phase;static bool railOnly;static float start,maxStep,previousAlong;static Vector3 previous;static bool grind,anim,ground,ringCrossed,jumped,boosted;static float maxIK;static AudioSource music;static float oldTime;static bool wrapped;static RadicalHighTrafficAgent sample;static int collisionCount;static float carTravel;static Vector3 carStart;static List<float> frames=new();static bool prepared,braked,held;static int primaryMin=99,secondaryMax;static int heliShots;static float rotorRotation;static Quaternion rotorStart;static RadicalHighAirEncounter[] helis;
 static RadicalHighActionValidation(){if(File.Exists(Folder+"/test.request")||File.Exists(Folder+"/rail-only.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/play-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Field(object o,string n,object v)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
 static int Road(string prefix)=>Array.FindIndex(director.roads.sectors,r=>r.name.StartsWith(prefix));
 static void Place(string sector,float along,float lateral=0)
 {
  var p=director.roads.sectors[Road(sector)].Sample(along,out var h)+Vector3.Cross(Vector3.up,h).normalized*lateral+Vector3.up;
  sonic.Flags.Clear();sonic.Life.Load();sonic.Input.PlayerInput.enabled=true;sonic.StateMachine.GetState(out FBoost b);b.Active=false;sonic.Kinematics.IsKinematic=false;sonic.Rigidbody.isKinematic=false;sonic.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));sonic.Rigidbody.position=p;sonic.Rigidbody.rotation=sonic.transform.rotation;sonic.Rigidbody.linearVelocity=Vector3.zero;sonic.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();sonic.StateMachine.SetState<FStateIdle>(true);previous=p;
 }
 static void Key(params Key[] keys){if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(keys));}
 static void Tick()
 {
  if(!EditorApplication.isPlaying)return;if(EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(!File.Exists(Folder+"/test.request")&&!File.Exists(Folder+"/rail-only.request"))return;railOnly=File.Exists(Folder+"/rail-only.request");sonic=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!sonic||sonic.StateMachine==null||director.Traffic.Count==0)return;File.Delete(Folder+"/test.request");File.Delete(Folder+"/rail-only.request");director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);helis=Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToArray();foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;Place("S01_",54,4.4f);start=Time.time;phase=1;Log("START action validation");return;
  }
  if(phase==1&&Time.time-start>2)
  {
   foreach(var ik in sonic.GetComponentsInChildren<TwoBoneIKConstraint>())Log("Idle foot "+ik.name+" y="+ik.data.tip.position.y+" weight="+ik.weight);
   ScreenCapture.CaptureScreenshot(Folder+"/corrected-idle.png");sonic.Flags.AddFlag(FlagType.Autorun);sonic.Kinematics.SetInputDir(Vector3.left);sonic.Rigidbody.linearVelocity=Vector3.left*22;Key(UnityEngine.InputSystem.Key.Space);start=Time.time;phase=2;previous=sonic.Rigidbody.position;
  }
  else if(phase==2)
  {
   if(Time.time-start>.22f)Key();grind|=sonic.StateMachine.CurrentState is FStateGrind;anim|=sonic.Animation.StateAnimator.GetCurrentAnimationState().Contains("Grind");ground|=grind&&sonic.StateMachine.CurrentState is FStateGround;
   foreach(var ik in sonic.GetComponentsInChildren<TwoBoneIKConstraint>())if(sonic.StateMachine.CurrentState is not FStateIdle)maxIK=Mathf.Max(maxIK,ik.weight);
   maxStep=Mathf.Max(maxStep,Vector3.Distance(previous,sonic.Rigidbody.position));previous=sonic.Rigidbody.position;
   var center=GameObject.Find("Giant Ring - Optional Grind Entrance").GetComponent<Renderer>().bounds.center;float along=Vector3.Dot(sonic.transform.position-center,Vector3.left);if(previousAlong<0&&along>=0&&Vector3.ProjectOnPlane(sonic.transform.position-center,Vector3.left).magnitude<2)ringCrossed=true;previousAlong=along;
   if(Time.time-start<5)return;
   Log($"RAIL natural entry={grind} animation={anim} returnedRoad={ground} throughRing={ringCrossed} maxStep={maxStep:F2} nonIdleFootIK={maxIK:F3} finalState={sonic.StateMachine.CurrentState.GetType().Name} position={sonic.transform.position}");
   sonic.Flags.Clear();Place("S01_",85,4.4f);var rail=Object.FindAnyObjectByType<Rail>();var pos=(Vector3)rail.Container.EvaluatePosition(.35f)+Vector3.up*1.8f;sonic.transform.position=pos;sonic.Rigidbody.position=pos;sonic.StateMachine.SetState<FStateAir>();sonic.Rigidbody.linearVelocity=Vector3.left*20+Vector3.down*6;Physics.SyncTransforms();start=Time.time;phase=3;
  }
  else if(phase==3)
  {
   if(sonic.StateMachine.CurrentState is FStateGrind){sonic.StateMachine.GetState(out FBoost b);b.BoostEnergy=60;Key(UnityEngine.InputSystem.Key.LeftShift);boosted|=b.Active;if(boosted)Key(UnityEngine.InputSystem.Key.Space);}
   jumped|=sonic.StateMachine.CurrentState is FStateGrindJump;
   if(Time.time-start<2.5f)return;Key();Log("RAIL Boost="+boosted+" jumpOff="+jumped);if(railOnly){EditorApplication.update-=Tick;EditorApplication.isPlaying=false;return;}Place("S01_",85);
   music=Object.FindObjectsByType<AudioSource>().First(s=>s.clip&&AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(s.clip))=="f71a104d96e8d874daaf6454db66d80d");music.time=music.clip.length-.8f;oldTime=music.time;start=Time.time;phase=4;
  }
  else if(phase==4)
  {
   wrapped|=music.time<oldTime;oldTime=music.time;if(Time.time-start<1.7f)return;
   Log($"MUSIC loop={music.loop} wrappedAtEnd={wrapped} playing={music.isPlaying} currentTime={music.time:F2} clip={music.clip.name}");
   sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,sonic,Road("S01_"),55,3);collisionCount=sample.CollisionSoundsPlayed;for(int i=0;i<12;i++)sample.PlayCollisionSound(25);Log("COLLISION debounce sounds="+(sample.CollisionSoundsPlayed-collisionCount)+" playing="+sample.collisionAudio.isPlaying+" spatial="+sample.collisionAudio.spatialBlend);sample.gameObject.SetActive(false);
   Place("S20_",90);foreach(var c in director.Traffic)c.gameObject.SetActive(false);start=Time.time;phase=5;
  }
  else if(phase==5)
  {
   if(Time.time-start<2)return;sonic.Rigidbody.linearVelocity=sonic.transform.forward*32;prepared=director.TryPrepareAmbush();Log("AMBUSH actual visibility check prepared="+prepared+" status="+director.SpawnStatus);if(!prepared){Place("S24_",70);start=Time.time;phase=9;return;}start=Time.time;phase=6;
  }
  else if(phase==9)
  {
   if(Time.time-start<2)return;sonic.Rigidbody.linearVelocity=sonic.transform.forward*32;prepared=director.TryPrepareAmbush();Log("AMBUSH second sector prepared="+prepared);start=Time.time;phase=6;
  }
  else if(phase==6)
  {
   foreach(var c in director.Traffic){braked|=c.State==RadicalHighTrafficAgent.DrivingState.AmbushBraking;held|=c.State==RadicalHighTrafficAgent.DrivingState.AmbushHold;}
   if(Time.time-start<8)return;Log($"AMBUSH prepared={prepared} braking={braked} hold={held} survivingCars={director.Traffic.Count(c=>c.gameObject.activeSelf)} leftLaneOpen=authoredRightSideOnly");
   foreach(var c in director.Traffic)c.gameObject.SetActive(false);Place("S01_",100);director.enabled=true;start=Time.time;phase=7;Field(director,"nextSpawn",0f);foreach(var a in helis){a.enabled=true;Field(a,"nextAttack",Time.time);}Field(director,"nextAttack",Time.time);Stage.Instance.Data.RingCount=100;rotorStart=helis[0].mainRotor.localRotation;
  }
  else if(phase==7)
  {
   secondaryMax=Math.Max(secondaryMax,director.SecondaryPoliceCount);if(director.SecondaryPoliceCount>0)primaryMin=Math.Min(primaryMin,director.PrimaryPoliceCount);foreach(var a in helis)heliShots=Math.Max(heliShots,a.ShotsFired);rotorRotation=Mathf.Max(rotorRotation,Quaternion.Angle(rotorStart,helis[0].mainRotor.localRotation));
   if(Time.time-start<14)return;Log("SPAWN status="+director.SpawnStatus+" input="+sonic.Kinematics.InAir+" pos="+sonic.Rigidbody.position+" normal="+sonic.Kinematics.Normal+" error="+director.roads.Nearest(sonic.transform.position,out _,out var error)+":"+error);Log($"PURSUIT mainMinimumWithNissan={primaryMin} secondaryPeak={secondaryMax} activeCars={director.Traffic.Count(c=>c.gameObject.activeSelf)}");foreach(var a in helis)Log($"HELI flank={a.flank} shots={a.ShotsFired} rotorAngle={rotorRotation:F1} offset={a.transform.position-sonic.transform.position} audio3D={a.engine?.spatialBlend} rotorPlaying={a.engine?.isPlaying} near={a.engine?.minDistance} far={a.engine?.maxDistance}");start=Time.time;phase=8;
  }
  else if(phase==8)
  {
   frames.Add(Time.unscaledDeltaTime*1000);if(Time.time-start<5)return;frames.Sort();Log($"PERFORMANCE medianMs={frames[frames.Count/2]:F2} drawCalls={UnityStats.drawCalls} triangles={UnityStats.triangles}");Log("END alive="+!sonic.Life.IsDead);Key();EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
  }
 }
}


