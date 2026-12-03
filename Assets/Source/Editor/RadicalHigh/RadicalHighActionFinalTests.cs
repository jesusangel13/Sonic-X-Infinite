using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighActionFinalTests
{
 static string Folder=>RadicalHighActionSetup.Folder;static CharacterBase sonic;static RadicalHighEncounterDirector director;static RadicalHighTrafficAgent sample;static int phase;static float start,initialAlong,maxTravel;static Vector3 carStart;static int mainPeak,secondaryPeak,crashBefore,minimumMainWithSecondary=99;static bool passed,crashSound;static RadicalHighAirEncounter[] helis;static List<float> frames=new();
 static RadicalHighActionFinalTests(){if(File.Exists(Folder+"/final.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/final-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static int Road(string n)=>Array.FindIndex(director.roads.sectors,r=>r.name.StartsWith(n));
 static void Place(string n,float d,float lane=0){var p=director.roads.sectors[Road(n)].Sample(d,out var h)+Vector3.Cross(Vector3.up,h).normalized*lane+Vector3.up;sonic.Flags.Clear();sonic.Life.Load();sonic.Input.PlayerInput.enabled=true;sonic.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));sonic.Rigidbody.position=p;sonic.Rigidbody.rotation=sonic.transform.rotation;sonic.Rigidbody.linearVelocity=Vector3.zero;sonic.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();sonic.StateMachine.SetState<FStateIdle>(true);}
 static void Guide(float lane=0){int s=director.roads.Nearest(sonic.transform.position,out float a,out _);var aim=director.roads.sectors[s].Sample(a+9,out var h)+Vector3.Cross(Vector3.up,h).normalized*lane;sonic.Kinematics.SetInputDir(Vector3.ProjectOnPlane(aim-sonic.transform.position,sonic.Kinematics.Normal).normalized);}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0){if(!File.Exists(Folder+"/final.request"))return;sonic=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!sonic||sonic.StateMachine==null||director.Traffic.Count==0)return;File.Delete(Folder+"/final.request");foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;director.enabled=false;Place("S20_",190,-3);var cars=director.Traffic.Where(c=>c.police).Take(2).ToArray();for(int i=0;i<2;i++){cars[i].Activate(director.roads,sonic,Road("S20_"),230+i*12,3.6f);cars[i].ConfigureAmbush(242+i*12,i==0);}sonic.Flags.AddFlag(new AutorunFlag(6,28,.2f));sonic.Rigidbody.linearVelocity=sonic.transform.forward*28;start=Time.time;phase=1;return;}
  if(phase==1){Guide(-3);director.roads.sectors[Road("S20_")].Nearest(sonic.transform.position,out float a);passed|=a>275;if(Time.time-start<4)return;Log($"AMBUSH ESCAPE passed={passed} along={a:F1} alive={!sonic.Life.IsDead} activePolice={director.Traffic.Count(c=>c.police&&c.gameObject.activeSelf)}");foreach(var c in director.Traffic)c.gameObject.SetActive(false);Place("S01_",35);sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,sonic,Road("S01_"),45,4.7f);crashBefore=sample.CollisionSoundsPlayed;var rb=sample.GetComponent<Rigidbody>();rb.linearVelocity=Vector3.forward*25;sample.enabled=false;start=Time.time;phase=2;}
  else if(phase==2){crashSound|=sample.CollisionSoundsPlayed>crashBefore;if(Time.time-start<1)return;Log("PHYSICAL CRASH audioObserved="+crashSound+" debounceCount="+(sample.CollisionSoundsPlayed-crashBefore));sample.gameObject.SetActive(false);sample.enabled=true;Place("S24_",65);director.enabled=true;typeof(RadicalHighEncounterDirector).GetField("nextSpawn",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(director,0f);sonic.Flags.AddFlag(new AutorunFlag(30,30,.2f));sonic.Rigidbody.linearVelocity=sonic.transform.forward*30;start=Time.time;phase=3;sample=null;}
  else if(phase==3){Guide();mainPeak=Math.Max(mainPeak,director.PrimaryPoliceCount);secondaryPeak=Math.Max(secondaryPeak,director.SecondaryPoliceCount);if(director.SecondaryPoliceCount>0)minimumMainWithSecondary=Math.Min(minimumMainWithSecondary,director.PrimaryPoliceCount);foreach(var c in director.Traffic)if(c.police&&c.gameObject.activeSelf){if(!sample){sample=c;carStart=c.transform.position;}if(c==sample)maxTravel=Mathf.Max(maxTravel,Vector3.Distance(carStart,c.transform.position));}if(Time.time-start<22)return;Log($"DYNAMIC PURSUIT primaryPeak={mainPeak} secondaryPeak={secondaryPeak} minimumMainWithNissan={minimumMainWithSecondary} carTravel={maxTravel:F1} status={director.SpawnStatus} alive={!sonic.Life.IsDead}");sonic.Flags.Clear();foreach(var c in director.Traffic)c.gameObject.SetActive(false);director.enabled=false;Place("S01_",90);helis=Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToArray();foreach(var h in helis)h.enabled=true;var enemy=helis.FirstOrDefault(a=>a.GetComponent<RadicalHighDestructible>());enemy.name="Military Helicopter Homing Final Trial";foreach(var other in helis)if(other!=enemy){other.enabled=false;foreach(var target in other.GetComponentsInChildren<SurgeEngine.Source.Code.Gameplay.CommonObjects.HomingTarget>())target.enabled=false;}RadicalHighDiagnostics.SetValidation(true);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test-target.txt",enemy.name);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test.request","");start=Time.time;phase=4;}
  else if(phase==4&&Time.time-start>4){Log("HELICOPTER HOMING result recorded in homing-test-results.txt");RadicalHighDiagnostics.SetValidation(false);foreach(var h in helis)if(h)h.enabled=false;Place("S01_",30);UnityEditorInternal.ProfilerDriver.profileEditor=false;UnityEngine.Profiling.Profiler.logFile=Folder+"/ActionProfile.raw";UnityEngine.Profiling.Profiler.enableBinaryLog=true;UnityEngine.Profiling.Profiler.enabled=true;start=Time.time;phase=5;}
  else if(phase==5){if(Time.time-start>1)frames.Add(Time.unscaledDeltaTime*1000);if(Time.time-start<4)return;UnityEngine.Profiling.Profiler.enabled=false;UnityEngine.Profiling.Profiler.enableBinaryLog=false;frames.Sort();Log($"UNITY PROFILER captured ActionProfile.raw; medianMs={frames[frames.Count/2]:F2} draws={UnityStats.drawCalls}");Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }
}




