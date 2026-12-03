using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighRoadAdherenceTest
{
 const string Folder=RadicalHighDynamicSetup.Folder;static RadicalHighEncounterDirector director;static CharacterBase player;static RadicalHighTrafficAgent car;static int[] sectors;static int trial,frames,grounded;static float start,maxTiltError,travel;static Vector3 first;static int phase;
 static RadicalHighRoadAdherenceTest(){if(File.Exists(Folder+"/road-test.request"))EditorApplication.update+=Tick;}
 static void Log(string text)=>File.AppendAllText(Folder+"/road-tests.txt",DateTime.Now.ToString("T")+" "+text+"\n");
 static void Begin()
 {
  int s=sectors[trial];var road=director.roads.sectors[s];float d=Mathf.Min(40,road.Length*.2f);var p=road.Sample(Mathf.Min(road.Length-10,d+65),out var h)+Vector3.up;player.Flags.Clear();player.Life.Load();player.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));player.Rigidbody.position=p;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateIdle>(true);car.Activate(director.roads,player,s,d,-3);car.maximumSpeed=35;first=car.transform.position;start=Time.time;frames=grounded=0;maxTiltError=travel=0;
 }
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(Time.time<1.5f)return;director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();player=director.Player;if(!player)return;director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;car=director.Traffic.First(c=>c.police);sectors=Enumerable.Range(0,director.roads.sectors.Length).Where(i=>director.roads.sectors[i].Length>120).OrderByDescending(i=>director.roads.sectors[i].points.Max(p=>p.y)-director.roads.sectors[i].points.Min(p=>p.y)).Take(4).ToArray();File.Delete(Folder+"/road-test.request");Begin();phase=1;return;
  }
  if(Time.time-start>.3f){frames++;if(car.GroundContact)grounded++;if(Physics.Raycast(car.transform.position+Vector3.up*2,Vector3.down,out var hit,5,1,QueryTriggerInteraction.Ignore))maxTiltError=Mathf.Max(maxTiltError,Vector3.Angle(car.transform.up,hit.normal));travel=Mathf.Max(travel,Vector3.Distance(first,car.transform.position));}
  if(Time.time-start<3)return;Log($"ROAD {director.roads.sectors[sectors[trial]].name} travel={travel:F1} ground={grounded}/{frames} maxTiltError={maxTiltError:F1} active={car.gameObject.activeSelf} crashed={car.Crashed}");car.gameObject.SetActive(false);trial++;if(trial<sectors.Length){Begin();return;}
  var air=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>!a.jet&&a.GetComponent<RadicalHighDestructible>());var d=air.GetComponent<RadicalHighDestructible>();d.ConfigureHealth(2,10);d.BeginAccident();air.gameObject.SetActive(false);air.gameObject.SetActive(true);Log("REUSE helicopter health="+d.Health+" resetRunning="+!air.GetComponent<RadicalHighDestructionSequence>().Running+" targetsRestored="+air.GetComponentsInChildren<SurgeEngine.Source.Code.Gameplay.CommonObjects.HomingTarget>().All(t=>t.enabled));
  Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
 }
}
