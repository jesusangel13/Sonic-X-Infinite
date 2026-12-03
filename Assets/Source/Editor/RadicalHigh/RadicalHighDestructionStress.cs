using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDestructionStress
{
 const string Folder=RadicalHighDynamicSetup.Folder;static CharacterBase player;static RadicalHighEncounterDirector director;static RadicalHighTrafficAgent[] wrecks,drivers;static Vector3[] starts;static float start;static int phase,maxFragments;static bool allExploded,captured;static List<float> frames=new();
 static RadicalHighDestructionStress(){if(File.Exists(Folder+"/stress.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/stress-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(Time.time<1.4f)return;director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();player=director.Player;if(!player)return;File.Delete(Folder+"/stress.request");director.enabled=false;foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);int sector=Array.FindIndex(director.roads.sectors,r=>r.name.StartsWith("S24_"));var p=director.roads.sectors[sector].Sample(110,out var h)+Vector3.up;player.Flags.Clear();player.Life.Load();player.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.Kinematics.Normal=Vector3.up;player.StateMachine.SetState<FStateIdle>(true);Physics.SyncTransforms();
   var cars=director.Traffic.Take(6).ToArray();for(int i=0;i<6;i++)cars[i].Activate(director.roads,player,sector,i<3?135+i*12:70+(i-3)*11,i%2==0?-3:3);
   wrecks=cars.Take(3).ToArray();drivers=cars.Skip(3).ToArray();starts=drivers.Select(c=>c.transform.position).ToArray();player.StateMachine.GetState(out FBoost boost);boost.BoostEnergy=20;player.StateMachine.SetState<FStateHoming>(true);for(int i=0;i<3;i++){var s=wrecks[i].GetComponent<RadicalHighDestructionSequence>();s.accidentStyle=i;wrecks[i].GetComponent<RadicalHighDestructible>().TakeDamage(player);}var reward=boost.BoostEnergy-20;foreach(var c in wrecks)c.GetComponent<RadicalHighDestructible>().TakeDamage(player);Log("WAVE reward="+reward+" duplicatedReward="+(boost.BoostEnergy-20-reward));player.StateMachine.SetState<FStateGround>(true);player.Flags.AddFlag(new AutorunFlag(20,28,.2f));player.Rigidbody.linearVelocity=h*28;
   UnityEditorInternal.ProfilerDriver.profileEditor=false;UnityEngine.Profiling.Profiler.logFile=Folder+"/DestructionProfile.raw";UnityEngine.Profiling.Profiler.enableBinaryLog=true;UnityEngine.Profiling.Profiler.enabled=true;start=Time.time;phase=1;return;
  }
  int sectorNow=director.roads.Nearest(player.transform.position,out float along,out _);var aim=director.roads.sectors[sectorNow].Sample(along+10,out _);player.Kinematics.SetInputDir(Vector3.ProjectOnPlane(aim-player.transform.position,player.Kinematics.Normal).normalized);
  int fragments=wrecks.Sum(c=>c.GetComponent<RadicalHighDestructionSequence>().fragments.Count(f=>f.gameObject.activeInHierarchy));maxFragments=Mathf.Max(maxFragments,fragments);allExploded|=wrecks.All(c=>c.GetComponent<RadicalHighDestructionSequence>().Exploded);
  if(Time.time-start>1&&!captured){captured=true;ScreenCapture.CaptureScreenshot(Folder+"/destruction-gameplay.png");}
  if(Time.time-start>1)frames.Add(Time.unscaledDeltaTime*1000);
  if(phase==1&&Time.time-start>4){UnityEngine.Profiling.Profiler.enabled=false;UnityEngine.Profiling.Profiler.enableBinaryLog=false;phase=2;}
  if(Time.time-start<8)return;
  frames.Sort();Log("WAVE delayedExplosions="+allExploded+" fragmentsPeak="+maxFragments+" remainingFragments="+fragments+" allWrecksRetired="+wrecks.All(c=>!c.gameObject.activeSelf)+" otherCarsTravel="+string.Join(",",drivers.Select((c,i)=>Vector3.Distance(c.transform.position,starts[i]).ToString("F1")))+" alive="+!player.Life.IsDead+" state="+player.StateMachine.CurrentState.GetType().Name+" medianMs="+frames[frames.Count/2].ToString("F2")+" drawCalls="+UnityStats.drawCalls);
  Log("END");player.Flags.Clear();EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
 }
}
