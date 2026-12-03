using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Collectables;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDynamicValidation
{
 const string Folder=RadicalHighDynamicSetup.Folder;
 const string Requests="Backups/RadicalHigh_20261014_before_repair/";
 static CharacterBase sonic;static RadicalHighEncounterDirector director;static RadicalHighTrafficAgent car;static RadicalHighAirEncounter heli;static RadicalHighDestructionSequence sequence;static RadicalHighDestructible barrier;
 static int phase,hits,policePeak,secondaryPeak;static float start,phaseStart,lastSample,reward,carTravel,groundMin=100,groundMax;static Vector3 carStart;static Quaternion wheelStart,bodyStart;static bool wheelsMoved,steered,preExplosion,bodyMoved,lateExplosion,fragmentsMoved;static List<float> frames=new();
 static RadicalHighDynamicValidation(){if(File.Exists(Folder+"/test.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/play-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static int Road(string n)=>Array.FindIndex(director.roads.sectors,r=>r.name.StartsWith(n));
 static void Place(string n,float d,float lane=0){var p=director.roads.sectors[Road(n)].Sample(d,out var h)+Vector3.Cross(Vector3.up,h).normalized*lane+Vector3.up;sonic.Flags.Clear();sonic.Life.Load();sonic.Input.PlayerInput.enabled=true;sonic.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));sonic.Rigidbody.position=p;sonic.Rigidbody.rotation=sonic.transform.rotation;sonic.Rigidbody.linearVelocity=Vector3.zero;sonic.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();sonic.StateMachine.SetState<FStateIdle>(true);}
 static void Homing(string name){RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"homing-test-target.txt",name);File.WriteAllText(Requests+"homing-test.request","");phaseStart=Time.time;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0){if(Time.time<1.3f)return;sonic=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!sonic||director.Traffic.Count==0)return;File.Delete(Folder+"/test.request");Log("START");director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;Place("S20_",80);car=director.Traffic.First(c=>c.police);car.Activate(director.roads,sonic,Road("S20_"),100,-3);car.maximumSpeed=8;car.name="Lexus Cinematic Homing Trial";sequence=car.GetComponent<RadicalHighDestructionSequence>();bodyStart=car.transform.rotation;carStart=car.transform.position;Homing(car.name);phase=1;return;}
  if(phase==1)
  {
   preExplosion|=sequence.Running&&!sequence.Exploded&&car.GetComponentsInChildren<Renderer>().Any(r=>r.enabled);bodyMoved|=sequence.Running&&Quaternion.Angle(bodyStart,car.transform.rotation)>30;lateExplosion|=sequence.Exploded;
   if(Time.time-phaseStart<9)return;Log($"CAR HOMING reactedVisible={preExplosion} rotated={bodyMoved} delayedExplosion={lateExplosion} retired={!car.gameObject.activeSelf}");RadicalHighDiagnostics.SetValidation(false);Place("S20_",80);car=director.Traffic.First(c=>!c.police);car.Activate(director.roads,sonic,Road("S20_"),100,-3);car.maximumSpeed=8;car.name="Lexus Named Nissan Boost Trial";sequence=car.GetComponent<RadicalHighDestructionSequence>();preExplosion=bodyMoved=lateExplosion=false;bodyStart=car.transform.rotation;RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"boost-test.request","");phaseStart=Time.time;phase=2;
  }
  else if(phase==2)
  {
   preExplosion|=sequence.Running&&!sequence.Exploded;bodyMoved|=sequence.Running&&Quaternion.Angle(bodyStart,car.transform.rotation)>25;lateExplosion|=sequence.Exploded;if(Time.time-phaseStart<9)return;Log($"NISSAN BOOST visibleReaction={preExplosion} rotation={bodyMoved} delayedExplosion={lateExplosion} retired={!car.gameObject.activeSelf}");RadicalHighDiagnostics.SetValidation(false);Place("S20_",140);heli=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>!a.jet&&a.GetComponent<RadicalHighDestructible>());heli.name="Military Helicopter Three Hit Trial";foreach(var other in Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>a!=heli&&!a.jet))foreach(var target in other.GetComponentsInChildren<SurgeEngine.Source.Code.Gameplay.CommonObjects.HomingTarget>())target.enabled=false;heli.enabled=true;sequence=heli.GetComponent<RadicalHighDestructionSequence>();phaseStart=Time.time;phase=3;
  }
  else if(phase==3&&Time.time-phaseStart>1.5f){Homing(heli.name);hits=1;phase=4;}
  else if(phase==4)
  {
   if(Time.time-phaseStart<3.5f)return;var d=heli.GetComponent<RadicalHighDestructible>();Log($"HELI hit={hits} remainingHealth={d.Health} sequence={sequence.Running} smoke={sequence.smoke.isPlaying}");
   if(hits<3){hits++;Homing(heli.name);}else{RadicalHighDiagnostics.SetValidation(false);Log($"HELI buildingTarget={sequence.HasBuildingTarget} impact={sequence.ImpactPoint} finalState={d.IsDestroyed} stoppedAttacks={!heli.enabled}");phaseStart=Time.time;phase=5;}
  }
  else if(phase==5&&Time.time-phaseStart>4)
  {
   Log("HELI retired="+!heli.gameObject.activeSelf+" exploded="+sequence.Exploded);Place("S20_",160);barrier=Object.FindObjectsByType<RadicalHighDestructible>().First(d=>d.GetComponent<RadicalHighDestructionSequence>()&&d.GetComponent<RadicalHighDestructionSequence>().kind==RadicalHighDestructionSequence.DestructionKind.Barricade);barrier.transform.SetPositionAndRotation(sonic.transform.position+sonic.transform.forward*12-Vector3.up,sonic.transform.rotation);barrier.name="Lexus Named Barricade Boost Trial";sequence=barrier.GetComponent<RadicalHighDestructionSequence>();RadicalHighDiagnostics.SetValidation(true);File.WriteAllText(Requests+"boost-test.request","");phaseStart=Time.time;phase=6;
  }
  else if(phase==6)
  {
   if(sequence.Running)fragmentsMoved|=sequence.fragments.Count(f=>f.gameObject.activeSelf&&!f.isKinematic&&f.linearVelocity.sqrMagnitude>1)>=3;if(Time.time-phaseStart<9)return;Log($"BARRIER broken={barrier.IsDestroyed} pieces={sequence.fragments.Length} dynamicPiecesMoved={fragmentsMoved} retired={!barrier.gameObject.activeSelf}");RadicalHighDiagnostics.SetValidation(false);Place("S20_",180);var group=GameObject.Find("Native Ring Triplets").transform.Cast<Transform>().First(t=>t.name.StartsWith("S20_"));int before=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage.Instance.Data.RingCount;foreach(var ring in group.GetComponentsInChildren<Ring>())ring.Collect(1);Log("NATIVE RINGS groupSize="+group.childCount+" collected="+(SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage.Instance.Data.RingCount-before));
   Place("S24_",65);director.enabled=true;sonic.Flags.AddFlag(new AutorunFlag(25,30,.2f));sonic.Rigidbody.linearVelocity=sonic.transform.forward*30;phaseStart=Time.time;phase=7;car=null;
  }
  else if(phase==7)
  {
   int sector=director.roads.Nearest(sonic.transform.position,out float along,out _);var aim=director.roads.sectors[sector].Sample(along+10,out _);sonic.Kinematics.SetInputDir(Vector3.ProjectOnPlane(aim-sonic.transform.position,sonic.Kinematics.Normal).normalized);policePeak=Mathf.Max(policePeak,director.PrimaryPoliceCount);secondaryPeak=Mathf.Max(secondaryPeak,director.SecondaryPoliceCount);
   foreach(var c in director.Traffic.Where(c=>c.gameObject.activeSelf&&!c.Crashed))
   {if(!car){car=c;carStart=c.transform.position;wheelStart=c.wheels[0].localRotation;}if(c==car){carTravel=Mathf.Max(carTravel,Vector3.Distance(carStart,c.transform.position));wheelsMoved|=Quaternion.Angle(wheelStart,c.wheels[0].localRotation)>25;if(c.GroundContact){groundMin=Mathf.Min(groundMin,c.GroundClearance);groundMax=Mathf.Max(groundMax,c.GroundClearance);}}}
   if(Time.time-phaseStart>4)frames.Add(Time.unscaledDeltaTime*1000);
   if(Time.time-phaseStart<20)return;frames.Sort();Log($"PURSUIT mainPeak={policePeak} secondaryPeak={secondaryPeak} travel={carTravel:F1} wheelMotion={wheelsMoved} groundClearance={groundMin:F3}..{groundMax:F3} alive={!sonic.Life.IsDead} medianMs={frames[frames.Count/2]:F2} draws={UnityStats.drawCalls}");sonic.Flags.Clear();Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
  }
 }
}
// Integration Play validation request
