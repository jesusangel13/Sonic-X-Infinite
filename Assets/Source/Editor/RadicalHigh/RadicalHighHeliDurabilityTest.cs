using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighHeliDurabilityTest
{
 const string Folder=RadicalHighDynamicSetup.Folder;static CharacterBase player;static RadicalHighAirEncounter air;static RadicalHighDestructionSequence sequence;static RadicalHighDestructible damage;static int phase,hit;static float start,rewardBefore;static Vector3 initial;static bool visibleFall,delayed,flash;static float fallDistance;static int rings;
 static RadicalHighHeliDurabilityTest(){if(File.Exists(Folder+"/heli.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/helicopter-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Strike()
 {
  // Test fixture positions the player in the air; native Homing still flies,
  // collision-sweeps, invokes IDamageable and performs its normal rebound.
  player.Flags.Clear();var p=air.transform.position-air.transform.forward*10;player.transform.SetPositionAndRotation(p,air.transform.rotation);player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateAir>(true);player.StateMachine.SetState<FStateHoming>(true);player.StateMachine.GetState(out FStateHoming homing);homing.SetTarget(air.GetComponentInChildren<HomingTarget>());hit++;start=Time.time;
 }
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(Time.time<1.5f)return;var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();player=director.Player;if(!player)return;director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;
   air=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>!a.jet&&a.GetComponent<RadicalHighDestructible>());damage=air.GetComponent<RadicalHighDestructible>();sequence=air.GetComponent<RadicalHighDestructionSequence>();var road=director.roads.sectors.First(r=>r.name.StartsWith("S01_"));var p=road.Sample(90,out var h)+Vector3.up;player.Flags.Clear();player.Life.Load();player.Input.PlayerInput.enabled=true;player.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.StateMachine.SetState<FStateIdle>(true);air.transform.SetPositionAndRotation(p+h*13+Vector3.Cross(Vector3.up,h).normalized*12+Vector3.up*7,Quaternion.LookRotation(h));air.GetComponent<Rigidbody>().position=air.transform.position;air.enabled=true;Log("AUTHORED health="+damage.Health+" maximum="+damage.MaximumHealth);player.StateMachine.GetState(out FBoost boost);boost.BoostEnergy=20;rewardBefore=20;rings=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage.Instance.Data.RingCount;File.Delete(Folder+"/heli.request");Log("START 3 native Homing attacks; controlled airborne approach");Strike();phase=1;return;
  }
  if(phase==1&&Time.time-start>1.2f)
  {
   Log($"HIT {hit} health={damage.Health} final={damage.IsDestroyed} smoke={sequence.smoke.isPlaying} state={player.StateMachine.CurrentState.GetType().Name}");
   if(hit<3){Strike();return;}initial=air.transform.position;Log($"FINAL building={sequence.HasBuildingTarget} target={sequence.ImpactPoint} attacksStopped={!air.enabled} stillVisible={air.GetComponentsInChildren<Renderer>().Any(r=>r.enabled)}");var safeRoad=Object.FindAnyObjectByType<RadicalHighRoadNetwork>().sectors.First(r=>r.name.StartsWith("S01_"));var safe=safeRoad.Sample(140,out var safeHeading)+Vector3.up;player.Flags.Clear();player.transform.SetPositionAndRotation(safe,Quaternion.LookRotation(safeHeading));player.Rigidbody.position=safe;player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();player.StateMachine.SetState<FStateIdle>(true);phase=2;start=Time.time;
  }
  else if(phase==2)
  {
   fallDistance=Mathf.Max(fallDistance,Vector3.Distance(initial,air.transform.position));visibleFall|=sequence.Running&&!sequence.Exploded&&air.GetComponentsInChildren<Renderer>().Any(r=>r.enabled);delayed|=sequence.Exploded;flash|=sequence.flash&&sequence.flash.enabled;
   if(Time.time-start<6)return;player.StateMachine.GetState(out FBoost boost);var before=boost.BoostEnergy;damage.TakeDamage(player);Log($"FALL visible={visibleFall} moved={fallDistance:F1} delayedExplosion={delayed} flash={flash} retired={!air.gameObject.activeSelf} boostReward={before-rewardBefore:F1} duplicateReward={boost.BoostEnergy-before:F1} ringsUnchanged={rings==SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage.Instance.Data.RingCount} alive={!player.Life.IsDead}");Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
  }
 }
}
