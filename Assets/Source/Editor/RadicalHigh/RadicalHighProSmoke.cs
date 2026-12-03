using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighProSmoke
{
 static string Folder=>RadicalHighProAudit.Folder;static int phase;static float start;static RadicalHighEncounterDirector d;static CharacterBase p;static RadicalHighAirEncounter[] airs;static int shots;
 static RadicalHighProSmoke(){if(File.Exists(Folder+"/smoke.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/smoke-test.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Field(object o,string n,object v)=>o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(o,v);
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{if(phase==0){d=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!d||!d.Player||Time.time<2)return;p=d.Player;File.Delete(Folder+"/smoke.request");RadicalHighDiagnostics.SetValidation(false);d.enabled=false;foreach(var car in d.Traffic)car.gameObject.SetActive(false);var rail=Object.FindObjectsByType<Rail>().First(r=>r.name.StartsWith("Rail 01"));p.transform.position=(Vector3)rail.Container.EvaluatePosition(.3f)+Vector3.up;p.Rigidbody.position=p.transform.position;rail.TryAttachToRail(p);bool railBlocked=!d.TryAttack(p.transform.position+Vector3.up*10,false);Log("Grind attack blocked="+railBlocked);var r=d.roads.sectors.First(r=>r.name.StartsWith("S01_"));var point=r.Sample(18,out var h)+Vector3.up;p.Flags.Clear();p.Life.Load();p.transform.SetPositionAndRotation(point,Quaternion.LookRotation(h));p.Rigidbody.position=point;p.Rigidbody.rotation=p.transform.rotation;p.Rigidbody.linearVelocity=Vector3.zero;p.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();p.StateMachine.SetState<FStateIdle>(true);SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage.Instance.Data.RingCount=100;airs=Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToArray();foreach(var a in airs){var position=point+h*13+p.transform.right*a.flank*12+Vector3.up*8;a.transform.SetPositionAndRotation(position,Quaternion.LookRotation(h));a.GetComponent<Rigidbody>().position=position;a.enabled=true;Field(a,"nextAttack",Time.time+1);}Field(d,"nextAttack",Time.time);shots=airs.Sum(a=>a.ShotsFired);start=Time.time;phase=1;return;}
 if(phase==1){if(Time.time-start<7)return;Log("Burst shots="+(airs.Sum(a=>a.ShotsFired)-shots)+" playerAlive="+!p.Life.IsDead+" FPS cap="+Application.targetFrameRate+" VSync="+QualitySettings.vSyncCount);ScreenCapture.CaptureScreenshot(Folder+"/final-gameplay.png");start=Time.time;phase=2;return;}
 if(phase==2&&Time.time-start>1){EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
 catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
}
