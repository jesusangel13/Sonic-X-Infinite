using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighSafetyExtras
{
 static string Folder=>RadicalHighSafetySetup.Folder;static string Requests="Backups/RadicalHigh_20261014_before_repair/";static int phase;static float start;static CharacterBase player;static RadicalHighEncounterDirector director;static RadicalHighTrafficAgent car;static List<float> frames=new();static float maxCar;static int policePeak;
 static RadicalHighSafetyExtras(){if(File.Exists(Folder+"/extras.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/regressions.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static int Sector(string n)=>Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith(n));
 static void Place(string n,float d){var p=director.roads.sectors[Sector(n)].Sample(d,out var h)+Vector3.up;player.Flags.Clear();player.Life.Load();player.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;player.StateMachine.SetState<FStateIdle>(true);Physics.SyncTransforms();}
 static void Loop(string name){RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"drive-test.request",name);start=Time.time;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){phase=0;return;}if(EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(!File.Exists(Folder+"/extras.request"))return;player=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!player||!director||director.Traffic.Count==0)return;File.Delete(Folder+"/extras.request");director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;
   car=director.Traffic.First(c=>c.police);car.Activate(director.roads,player,Sector("S01_"),65,3);car.maximumSpeed=8;car.name="Lexus Guardrail Homing Trial";RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"homing-test-target.txt",car.name);File.WriteAllText(Requests+"homing-test.request","");phase=1;start=Time.time;return;
  }
  if(phase==1&&Time.time-start>4){Log("Homing defeated="+car.GetComponent<RadicalHighDestructible>().IsDestroyed);car.Activate(director.roads,player,Sector("S01_"),65,3);car.maximumSpeed=8;File.WriteAllText(Requests+"boost-test.request","");start=Time.time;phase=2;}
  else if(phase==2&&Time.time-start>4){Log("Boost defeated="+car.GetComponent<RadicalHighDestructible>().IsDestroyed);car.gameObject.SetActive(false);Loop("Orion");phase=3;}
  else if(phase==3&&Time.time-start>15){Log("Orion alive="+!player.Life.IsDead);Loop("Nova");phase=4;}
  else if(phase==4&&Time.time-start>15){Log("Nova alive="+!player.Life.IsDead);Place("S01_",5);car.Activate(director.roads,player,Sector("S01_"),100,3);car.maximumSpeed=64;typeof(RadicalHighTrafficAgent).GetField("speed",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(car,50f);director.enabled=true;maxCar=0;Loop("Atlas");phase=5;}
  else if(phase==5){if(car.gameObject.activeSelf&&car.Sector==Sector("S01_"))maxCar=Mathf.Max(maxCar,car.Along);if(Time.time-start<15)return;Log("Police stop before loop maxAlong="+maxCar+" roadLength="+director.roads.sectors[Sector("S01_")].Length);RadicalHighDiagnostics.SetValidation(false);Place("S03_",55);start=Time.time;phase=6;}
  else if(phase==6){policePeak=Math.Max(policePeak,director.PrimaryPoliceCount);if(Time.time-start<8)return;Log("After loop primary police peak="+policePeak);Place("S01_",80);frames.Clear();start=Time.time;phase=7;foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=true;}
  else if(phase==7){if(Time.time-start>3)frames.Add(Time.unscaledDeltaTime*1000);if(Time.time-start<8)return;frames.Sort();Log("Performance current editor medianFrameMs="+frames[frames.Count/2]+" samples="+frames.Count+" draws="+UnityStats.drawCalls+" setPass="+UnityStats.setPassCalls+" triangles="+UnityStats.triangles);Log("END alive="+!player.Life.IsDead);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }
}
