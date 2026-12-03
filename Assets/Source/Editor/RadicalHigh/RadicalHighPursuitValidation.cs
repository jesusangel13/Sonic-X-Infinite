using System;
using System.IO;
using System.Linq;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighPursuitValidation
{
 static string Folder=>RadicalHighPursuitSetup.Folder;static int phase;static float start,nextLog;static CharacterBase player;static RadicalHighEncounterDirector director;static RadicalHighAirEncounter jet;static float maxPoliceSpeed,maxTravel,maxWheel,closest=999;static bool drift,secondary,normalCivil,yielding;static Vector3 carStart,jetStart,playerStart;static Quaternion wheelStart;static RadicalHighTrafficAgent sample;static int peakFire,peakSmoke;static int rings;static float energy;
 static RadicalHighPursuitValidation(){if(File.Exists(Folder+"/test.request")||File.Exists(Folder+"/combat.request"))EditorApplication.update+=Tick;}
 [MenuItem("Surge Engine/Radical Highway/Validation/Run continuous pursuit test")]
 static void Arm(){File.WriteAllText(Folder+"/test.request","");EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/play-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Place(string sectorName,float along)
 {
  int index=Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith(sectorName));var p=director.roads.sectors[index].Sample(along,out var heading)+Vector3.up;
  player.transform.SetPositionAndRotation(p,Quaternion.LookRotation(heading));player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;player.StateMachine.SetState<FStateIdle>(true);Physics.SyncTransforms();
 }
 static void Tick()
 {
  if(!EditorApplication.isPlaying){phase=0;return;}if(EditorApplication.isPaused)return;
  if(phase==0)
  {
   bool combatOnly=File.Exists(Folder+"/combat.request");if(!combatOnly&&!File.Exists(Folder+"/test.request"))return;player=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!player||!director||director.Traffic.Count==0)return;File.Delete(Folder+"/test.request");
   if(combatOnly){File.Delete(Folder+"/combat.request");director.enabled=false;foreach(var car in director.Traffic)car.gameObject.SetActive(false);foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())air.enabled=false;sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,player,Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S01_")),65,3);sample.name="Lexus Homing Trial";sample.maximumSpeed=8;RadicalHighDiagnostics.SetValidation(true);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test-target.txt","Lexus Homing Trial");File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test.request","");start=Time.time;phase=6;return;}
   Place("S01_",70);Stage.Instance.Data.RingCount=80;player.Kinematics.SetInputDir(Vector3.left);jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);jet.enabled=false;start=Time.time;nextLog=0;phase=1;maxPoliceSpeed=maxTravel=maxWheel=0;drift=secondary=normalCivil=yielding=false;sample=null;closest=999;foreach(var camera in Object.FindObjectsByType<Camera>())Log($"camera={camera.name} enabled={camera.enabled} scene={camera.gameObject.scene.name} type={camera.cameraType}");Log("START integrated gameplay; original controller autorun; no camera changes");
  }
  if(Time.time<nextLog)return;nextLog=Time.time+.25f;
  if(phase==1)
  {
   if(Time.time-start>4)player.Flags.AddFlag(FlagType.Autorun);player.Kinematics.SetInputDir(Vector3.left);
   foreach(var car in director.Traffic.Where(c=>c.gameObject.activeSelf))
   {
    if(car.police){maxPoliceSpeed=Mathf.Max(maxPoliceSpeed,car.Speed);closest=Mathf.Min(closest,Vector3.Distance(car.transform.position,player.transform.position));drift|=car.Drifting;secondary|=car.ChaseTarget;}
    else {normalCivil|=!car.Fleeing;yielding|=car.State==RadicalHighTrafficAgent.DrivingState.Yielding;}
    if(!sample&&car.police){sample=car;carStart=car.transform.position;if(car.wheels.Length>0)wheelStart=car.wheels[0].localRotation;}
   }
   if(sample){maxTravel=Mathf.Max(maxTravel,Vector3.Distance(sample.transform.position,carStart));if(sample.wheels.Length>0)maxWheel=Mathf.Max(maxWheel,Quaternion.Angle(wheelStart,sample.wheels[0].localRotation));}
   if(Time.time-start<7)return;
   Log($"pursuit status={director.SpawnStatus} maxSpeed={maxPoliceSpeed:F1} carTravel={maxTravel:F1} closestToSonic={closest:F1} wheelRotation={maxWheel:F1} physicalBody={(sample&&!sample.GetComponent<Rigidbody>().isKinematic)} activePolice={director.Traffic.Count(c=>c.police&&c.gameObject.activeSelf)} activeCivil={director.Traffic.Count(c=>!c.police&&c.gameObject.activeSelf)} secondary={secondary} normalCivil={normalCivil} yielding={yielding} drift={drift}");
   foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet))Log($"escort flank={air.flank} offset={air.transform.position-player.transform.position} rotor={air.mainRotor.localEulerAngles}");
   player.Flags.RemoveFlag(FlagType.Autorun);Place("S09_",60);foreach(var car in director.Traffic)car.gameObject.SetActive(false);director.enabled=false;
   foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())if(!air.jet)air.enabled=false;
   Stage.Instance.Data.RingCount=80;rings=80;player.StateMachine.GetState(out FBoost boost);boost.BoostEnergy=50;energy=50;playerStart=player.transform.position;
   jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);jet.enabled=true;peakFire=peakSmoke=0;bool began=jet.BeginPass();jetStart=jet.transform.position;Log("jetBegin="+began+" bombDamagePathBlocked="+!director.TryAttack(jetStart,true));phase=2;start=Time.time;
  }
  else if(phase==2)
  {
   peakFire=Mathf.Max(peakFire,jet.buildingEvent.fire.particleCount);peakSmoke=Mathf.Max(peakSmoke,jet.buildingEvent.smoke.particleCount);if(Time.time-start<6.2f)return;
   FinishJet();
  }
  else if(phase==3&&Time.time-start>6)
  {
   Log("crash recycled="+!sample.gameObject.activeSelf);foreach(var car in director.Traffic)car.gameObject.SetActive(false);Place("S03_",55);Stage.Instance.Data.RingCount=80;
   typeof(RadicalHighEncounterDirector).GetField("nextSpawn",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(director,0f);
   start=Time.time;phase=4;maxPoliceSpeed=0;secondary=false;
  }
  else if(phase==4)
  {
   maxPoliceSpeed=Mathf.Max(maxPoliceSpeed,director.Traffic.Count(c=>c.police&&c.gameObject.activeSelf));secondary|=director.Traffic.Any(c=>c.police&&c.gameObject.activeSelf&&c.ChaseTarget);
   if(Time.time-start<9)return;
   Log($"afterLoop peakPolice={maxPoliceSpeed} secondaryChase={secondary} allCarsOutsideLoops={director.Traffic.All(c=>!c.gameObject.activeSelf||!director.roads.sectors[c.Sector].name.Contains("Loop"))}");
   director.enabled=false;foreach(var car in director.Traffic)car.gameObject.SetActive(false);Place("S04_",55);player.Flags.AddFlag(FlagType.Autorun);
   int curve=Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S04_"));sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,player,curve,5,3);
   typeof(RadicalHighTrafficAgent).GetField("speed",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(sample,38f);
   drift=false;start=Time.time;phase=5;
  }
  else if(phase==5)
  {
   int closestRoad=director.roads.Nearest(player.transform.position,out float along,out _);director.roads.sectors[closestRoad].Sample(along+8,out var heading);player.Kinematics.SetInputDir(heading);drift|=sample.Drifting;
   if(Time.time-start<4)return;player.Flags.RemoveFlag(FlagType.Autorun);Log($"curve drift={drift} finalSector={director.roads.sectors[sample.Sector].name} physical={ !sample.GetComponent<Rigidbody>().isKinematic}");
   foreach(var car in director.Traffic)car.gameObject.SetActive(false);foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())air.enabled=false;
   sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,player,Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S01_")),65,3);sample.name="Lexus Homing Trial";sample.maximumSpeed=8;
   RadicalHighDiagnostics.SetValidation(true);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test-target.txt","Lexus Homing Trial");File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/homing-test.request","");start=Time.time;phase=6;
  }
  else if(phase==6&&Time.time-start>4)
  {
   Log("movingCarHoming defeated="+sample.GetComponent<RadicalHighDestructible>().IsDestroyed);
   sample.Activate(director.roads,player,Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S01_")),65,3);sample.maximumSpeed=8;File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/boost-test.request","");start=Time.time;phase=7;
  }
  else if(phase==7&&Time.time-start>4)
  {
   Log("movingCarBoost defeated="+sample.GetComponent<RadicalHighDestructible>().IsDestroyed);
   RadicalHighDiagnostics.SetValidation(true);Place("S01_",5);sample.Activate(director.roads,player,Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S01_")),100,3);sample.maximumSpeed=64;
   typeof(RadicalHighTrafficAgent).GetField("speed",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(sample,50f);
   director.enabled=true;File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/drive-test.request","Atlas");start=Time.time;phase=8;maxTravel=0;
  }
  else if(phase==8)
  {
   if(sample&&sample.gameObject.activeSelf)maxTravel=Mathf.Max(maxTravel,sample.Along);
   if(Time.time-start<15)return;
   Log($"loopApproach carMaxAlong={maxTravel:F1} roadLength={director.roads.sectors[sample.Sector].Length:F1} carSpeed={sample.Speed:F1} carSector={director.roads.sectors[sample.Sector].name}");
   RadicalHighDiagnostics.SetValidation(false);phase=0;EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
  }
 }
 static void FinishJet()
  {
   player.StateMachine.GetState(out FBoost boost);var fx=jet.buildingEvent;
   Log($"jet travel={Vector3.Distance(jetStart,jet.transform.position):F1} explosion={fx.Exploded} fireParticlesPeak={peakFire} smokeParticlesPeak={peakSmoke} safeHorizontalDistance={Vector3.ProjectOnPlane(fx.Impact-player.transform.position,Vector3.up).magnitude:F1} ringsUnchanged={Stage.Instance.Data.RingCount==rings} energyUnchanged={Mathf.Approximately(boost.BoostEnergy,energy)} playerAlive={!player.Life.IsDead} cameraCount={Object.FindObjectsByType<Camera>().Length} frameMs={Time.unscaledDeltaTime*1000:F1} draws={UnityStats.drawCalls}");
   director.enabled=true;foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())air.enabled=true;phase=3;start=Time.time;
   int sector=Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith("S04_"));sample=director.Traffic.First(c=>c.police);sample.Activate(director.roads,player,sector,20,3);sample.Crash(Vector3.right);
  }
}






