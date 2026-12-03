using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighArcadeValidation
{
 static string Folder=>RadicalHighActionSetup.Folder;static CharacterBase sonic;static RadicalHighEncounterDirector director;static int phase,rings;static float start;static bool warning,projectile;
 static RadicalHighArcadeValidation(){if(File.Exists(Folder+"/arcade.request"))EditorApplication.update+=Tick;}
 static void Log(string s)=>File.AppendAllText(Folder+"/arcade-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Place(float along){var road=director.roads.sectors.First(r=>r.name.StartsWith("S01_"));var p=road.Sample(along,out var h)+Vector3.up;sonic.Flags.Clear();sonic.Life.Load();sonic.Input.PlayerInput.enabled=true;sonic.Rigidbody.position=p;sonic.transform.SetPositionAndRotation(p,Quaternion.LookRotation(h));sonic.Rigidbody.rotation=sonic.transform.rotation;sonic.Rigidbody.linearVelocity=Vector3.zero;sonic.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();sonic.StateMachine.SetState<FStateIdle>(true);}
 static void Launch(){typeof(RadicalHighEncounterDirector).GetField("nextAttack",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(director,0f);Log("launch="+director.TryAttack(sonic.transform.position+Vector3.up*9+Vector3.forward*10,false));start=Time.time;warning=projectile=false;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(phase==0){if(!File.Exists(Folder+"/arcade.request"))return;sonic=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!sonic||sonic.StateMachine==null||director.Traffic.Count==0)return;File.Delete(Folder+"/arcade.request");director.enabled=false;foreach(var c in director.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;Place(30);Stage.Instance.Data.RingCount=80;rings=80;Launch();phase=1;return;}
  foreach(var h in Object.FindObjectsByType<RadicalHighArcadeHazard>()){warning|=h.warning.gameObject.activeInHierarchy;projectile|=h.projectile.gameObject.activeInHierarchy;}
  if(phase==1&&Time.time-start>.4f){sonic.Flags.AddFlag(new AutorunFlag(2,25,.1f));sonic.Kinematics.SetInputDir(Vector3.left);phase=2;}
  else if(phase==2&&Time.time-start>2.7f){Log($"DODGE warning={warning} projectile={projectile} ringsUnchanged={Stage.Instance.Data.RingCount==rings} alive={!sonic.Life.IsDead}");Place(30);Stage.Instance.Data.RingCount=80;Launch();phase=3;}
  else if(phase==3&&Time.time-start>2.7f){Log($"IMPACT warning={warning} projectile={projectile} ringsAfter={Stage.Instance.Data.RingCount} damageApplied={Stage.Instance.Data.RingCount<80} alive={!sonic.Life.IsDead}");Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }
}
