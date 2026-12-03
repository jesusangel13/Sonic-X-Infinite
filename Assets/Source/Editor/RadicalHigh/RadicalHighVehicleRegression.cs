using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
[InitializeOnLoad]
public static class RadicalHighVehicleRegression
{
 static string Folder=>RadicalHighActionSetup.Folder;
 const string Requests="Backups/RadicalHigh_20261014_before_repair/";
 static int phase;static float start;static RadicalHighTrafficAgent car;
 static RadicalHighVehicleRegression(){if(File.Exists(Folder+"/vehicle.request"))EditorApplication.update+=Tick;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0){if(Time.time<1.2f)return;var player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();var director=UnityEngine.Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!player||!director||director.Traffic.Count==0)return;File.Delete(Folder+"/vehicle.request");director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in UnityEngine.Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;int sector=Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S20_"));car=director.Traffic.First(c=>c.police);car.Activate(director.roads,player,sector,100,-3);car.maximumSpeed=8;car.name="Lexus Moving Homing Regression";var pos=director.roads.sectors[sector].Sample(88,out var heading)+Vector3.up;player.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(heading));player.Rigidbody.position=pos;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateIdle>(true);player.Flags.Clear();player.Life.Load();player.Input.PlayerInput.enabled=true;RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"homing-test-target.txt",car.name);File.WriteAllText(Requests+"homing-test.request","");phase=1;start=Time.time;}
  else if(phase==1&&Time.time-start>4){File.AppendAllText(Folder+"/vehicle-regression.txt",DateTime.Now.ToString("T")+" movingPoliceHomingDestroyed="+car.GetComponent<RadicalHighDestructible>().IsDestroyed+"\n");RadicalHighDiagnostics.SetValidation(false);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }
}

