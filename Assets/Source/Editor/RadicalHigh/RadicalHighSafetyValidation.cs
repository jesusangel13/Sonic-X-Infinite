using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighSafetyValidation
{
 static string Folder=>RadicalHighSafetySetup.Folder;static CharacterBase player;static RadicalHighEncounterDirector director;static int phase,trial;static float start,maxSide,minMain=99,maxSecondary,maxSpeed;static Vector3 roadPoint,side,spawn;static bool sawDead,sawAnimation,sawDisabled,quota;static PointMarker marker;
 static string[] sectors={"S01_","S03_","S05_","S08_","S09_","S11_","S33_","S38_"};
 static RadicalHighSafetyValidation(){if(File.Exists(Folder+"/test.request"))EditorApplication.update+=Tick;}
 static void Log(string text)=>File.AppendAllText(Folder+"/play-tests.txt",DateTime.Now.ToString("T")+" "+text+"\n");
 static void Place(Vector3 point,Vector3 heading)
 {
  player.Flags.Clear();player.Life.Load();player.Input.PlayerInput.enabled=true;player.Kinematics.IsKinematic=false;player.Rigidbody.isKinematic=false;player.StateMachine.GetState(out FBoost boost);boost.Active=false;player.transform.SetPositionAndRotation(point,Quaternion.LookRotation(heading));player.Rigidbody.position=point;player.Rigidbody.rotation=player.transform.rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.angularVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateIdle>(true);
 }
 static int Road(string prefix)=>Array.FindIndex(director.roads.sectors,s=>s.name.StartsWith(prefix));
 static void BarrierTrial()
 {
  var road=director.roads.sectors[Road(sectors[trial])];roadPoint=road.Sample(road.Length*.45f,out var heading);side=Vector3.Cross(Vector3.up,heading).normalized*(trial%2==0?1:-1);Place(roadPoint+side*3+Vector3.up,side);player.Kinematics.SetInputDir(side);player.Flags.AddFlag(FlagType.Autorun);player.StateMachine.SetState<FStateGround>();player.Rigidbody.linearVelocity=side*90;player.StateMachine.GetState(out FBoost boost);boost.BoostEnergy=70;boost.Active=true;start=Time.time;maxSide=3;maxSpeed=0;
 }
 static void Fall(){Place(new Vector3(spawn.x,-.5f,spawn.z+35),Vector3.left);player.StateMachine.SetState<FStateAir>();player.Rigidbody.linearVelocity=Vector3.down*25;start=Time.time;sawDead=sawAnimation=sawDisabled=false;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){phase=0;return;}if(EditorApplication.isPaused)return;
  if(phase==0)
  {
   if(!File.Exists(Folder+"/test.request"))return;player=Object.FindAnyObjectByType<CharacterBase>();director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!player||player.StateMachine==null||director.Traffic.Count==0)return;File.Delete(Folder+"/test.request");spawn=player.Rigidbody.position;director.enabled=false;foreach(var car in director.Traffic)car.gameObject.SetActive(false);foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>())air.enabled=false;
   Log("START safety validation spawn="+spawn+" CCD="+player.Rigidbody.collisionDetectionMode+" playerLayer="+player.gameObject.layer+" vsDefault="+!Physics.GetIgnoreLayerCollision(player.gameObject.layer,0)+" colliderExclude="+player.Model.Collision.excludeLayers.value);
   int probes=0,misses=0;foreach(var f in GameObject.Find("Radical_Highway_Master").GetComponentsInChildren<MeshFilter>().Where(f=>f.name.Contains("Baranda")||f.name.Contains("Borde")))
   {
    var col=f.GetComponent<MeshCollider>();if(!col){Log("MISSING "+f.name);continue;}var m=col.sharedMesh;var v=m.vertices;var t=m.triangles;for(int i=0;i<t.Length;i+=Math.Max(3,(t.Length/24/3)*3)){var a=f.transform.TransformPoint(v[t[i]]);var b=f.transform.TransformPoint(v[t[i+1]]);var c=f.transform.TransformPoint(v[t[i+2]]);var n=Vector3.Cross(b-a,c-a).normalized;if(n.sqrMagnitude<.5f)continue;var center=(a+b+c)/3;probes++;if(!col.Raycast(new Ray(center+n*.2f,-n),out _,.4f)){misses++;Log("PROBE MISS "+f.name+" at="+center);}}
   }
   Log("static rail probes="+probes+" misses="+misses+" checkpointCount="+Object.FindObjectsByType<PointMarker>().Length);trial=0;phase=1;BarrierTrial();return;
  }
  if(phase==1)
  {
   maxSide=Mathf.Max(maxSide,Vector3.Dot(player.Rigidbody.position-roadPoint,side));maxSpeed=Mathf.Max(maxSpeed,player.Rigidbody.linearVelocity.magnitude);
   if(Time.time-start<.8f)return;Log($"BOOST BARRIER {sectors[trial]} maxLateral={maxSide:F3} peakSpeed={maxSpeed:F2} yDelta={player.transform.position.y-roadPoint.y:F2} contained={maxSide<6.35f&&maxSide>3.5f} dead={player.Life.IsDead}");player.StateMachine.GetState(out FBoost boost);boost.Active=false;trial++;if(trial<sectors.Length){BarrierTrial();return;}phase=2;Fall();return;
  }
  if(phase==2||phase==3)
  {
   sawDead|=player.Life.IsDead;sawDisabled|=!player.Input.PlayerInput.enabled;sawAnimation|=player.Animation.StateAnimator.Animator.GetCurrentAnimatorStateInfo(0).IsName("FallDamage");
   if(Time.time-start<7)return;
   var expected=phase==2?spawn:marker.transform.position+Vector3.up;Log($"VOID {(phase==2?"initial":"checkpoint")} deadObserved={sawDead} FallDamageAnimation={sawAnimation} inputDisabled={sawDisabled} alive={!player.Life.IsDead} inputRestored={player.Input.PlayerInput.enabled} distanceToRespawn={Vector3.Distance(expected,player.Rigidbody.position):F2} state={player.StateMachine.CurrentState.GetType().Name}");
   if(phase==2)
   {
    // Exercise the original checkpoint prefab in Play Mode only; it is not saved.
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/PointMarker.prefab");var go=Object.Instantiate(prefab);marker=go.GetComponent<PointMarker>();typeof(PointMarker).GetField("_character",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(marker,player);go.transform.position=director.roads.sectors[Road("S03_")].Sample(35,out var forward);go.transform.rotation=Quaternion.LookRotation(forward);marker.OnEnter(player.Model.Collision,player);phase=3;Fall();return;
   }
   director.enabled=true;Place(director.roads.sectors[Road("S01_")].Sample(100,out var heading)+Vector3.up,heading);start=Time.time;phase=4;return;
  }
  if(phase==4)
  {
   maxSecondary=Mathf.Max(maxSecondary,director.SecondaryPoliceCount);if(director.SecondaryPoliceCount>0){quota=true;minMain=Mathf.Min(minMain,director.PrimaryPoliceCount);}maxSpeed=Mathf.Max(maxSpeed,director.Traffic.Where(c=>c.police&&c.gameObject.activeSelf).Select(c=>c.Speed).DefaultIfEmpty().Max());
   if(Time.time-start<14)return;
   Log($"GROUPS primaryNow={director.PrimaryPoliceCount} secondaryPeak={maxSecondary} primaryMinimumDuringSecondary={minMain} concurrent={quota} policeSpeed={maxSpeed:F2}");
   var main=director.Traffic.FirstOrDefault(c=>c.police&&c.gameObject.activeSelf&&!c.ChaseTarget);if(main)main.gameObject.SetActive(false);start=Time.time;phase=5;return;
  }
  if(phase==5&&Time.time-start>1)
  {
   Log($"GROUP REBALANCE primary={director.PrimaryPoliceCount} secondary={director.SecondaryPoliceCount}");director.enabled=false;foreach(var car in director.Traffic)car.gameObject.SetActive(false);Place(spawn,Vector3.left);RadicalHighDiagnostics.SetValidation(true);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/jump-test.request","");start=Time.time;phase=6;
  }
  else if(phase==6&&Time.time-start>3)
  {
   Place(spawn,Vector3.left);File.WriteAllText("Backups/RadicalHigh_20261014_before_repair/drive-test.request","Atlas");start=Time.time;phase=7;
  }
  else if(phase==7&&Time.time-start>15)
  {
   Log("END regressions alive="+!player.Life.IsDead);RadicalHighDiagnostics.SetValidation(false);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
  }
 }
}
