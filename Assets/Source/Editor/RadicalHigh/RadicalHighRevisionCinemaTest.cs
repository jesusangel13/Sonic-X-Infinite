using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class RadicalHighRevisionCinemaTest {
 const string Folder=RadicalHighRevisionAudit.Folder;static int phase,index;static float start;static RadicalHighAirEncounter jet;static RadicalHighEncounterDirector d;static Camera camera;static int visible,fire;static bool captured,explosionFrame,damaged;static string[] sectors={"S01_","S20_","S20_"};static AudioSource music;static bool faded;static int rings;static Vector3 previous;static float peakSpeed;
 static RadicalHighRevisionCinemaTest(){if(File.Exists(Folder+"/cinema.request")){EditorApplication.update+=Tick;EditorApplication.delayCall+=()=>EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;}}
 static void Log(string s)=>File.AppendAllText(Folder+"/cinema-tests.txt",DateTime.Now.ToString("T")+" "+s+"\n");
 static void Place(){var r=d.roads.sectors.First(r=>r.name.StartsWith(sectors[index]));var p=d.Player;var at=r.Sample(index==0?15:100,out var h)+Vector3.up;p.Flags.Clear();p.Life.Load();p.Rigidbody.isKinematic=false;p.Kinematics.IsKinematic=false;p.transform.SetPositionAndRotation(at,Quaternion.LookRotation(h));p.Rigidbody.position=at;p.Rigidbody.rotation=p.transform.rotation;p.Rigidbody.linearVelocity=index==2?h*32:Vector3.zero;if(index==2)p.Flags.AddFlag(SurgeEngine.Source.Code.Core.Character.System.FlagType.Autorun);p.Kinematics.Normal=Vector3.up;p.StateMachine.SetState<FStateAir>(true);Physics.SyncTransforms();start=Time.time;phase=1;}
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{
 if(index==2&&d&&d.Player){int si=d.roads.Nearest(d.Player.Rigidbody.position,out var distance,out _);if(si>=0){d.roads.sectors[si].Sample(distance+6,out var heading);d.Player.Kinematics.SetInputDir(Vector3.ProjectOnPlane(heading,d.Player.Kinematics.Normal).normalized);}}
 if(phase==0){d=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!d||!d.Player||Time.time<3)return;File.Delete(Folder+"/cinema.request");if(File.Exists(Folder+"/moving-only.request")){index=2;File.Delete(Folder+"/moving-only.request");}d.enabled=false;foreach(var c in d.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);jet.enabled=true;camera=d.Player.Camera.GetCamera();RadicalHighRevisionResultsTests.Resolution(1920,1080);Place();return;}
 if(phase==1){if(Time.time-start<2)return;visible=fire=0;captured=explosionFrame=damaged=false;peakSpeed=0;rings=Stage.Instance.Data.RingCount;if(!jet.BeginPass()){Log("No eligible facade "+sectors[index]);Next();return;}previous=jet.transform.position;start=Time.time;phase=2;return;}
 if(phase==2){damaged|=d.Player.StateMachine.CurrentState is FStateDamage;var uv=camera.WorldToViewportPoint(jet.transform.position);bool inFrame=jet.InPass&&uv.z>0&&uv.x>0&&uv.x<1&&uv.y>0&&uv.y<1;if(inFrame){visible++;if(!captured&&Time.time-start>.3f){ScreenCapture.CaptureScreenshot(Folder+"/flyover-"+index+".png");captured=true;}}peakSpeed=Mathf.Max(peakSpeed,Vector3.Distance(previous,jet.transform.position)/Mathf.Max(.0001f,Time.deltaTime));previous=jet.transform.position;var fx=jet.buildingEvent;fire=Math.Max(fire,fx.fire.particleCount);if(fx.Exploded&&!explosionFrame&&Time.time-start>3.5f){explosionFrame=true;ScreenCapture.CaptureScreenshot(Folder+"/facade-blast-"+index+".png");var point=camera.WorldToViewportPoint(fx.Impact);Log("Impact "+sectors[index]+" viewport="+point+" safeDistance="+Vector3.Distance(fx.Impact,d.Player.Rigidbody.position));}if(Time.time-start<15)return;Log("PASS "+sectors[index]+" moving="+(index==2)+" playerSpeed="+d.Player.Kinematics.Speed+" jetVisibleFrames="+visible+" retired="+!jet.InPass+" maxSampleMps="+peakSpeed+" fire="+fire+" effectRetired="+!fx.gameObject.activeSelf+" alive="+!d.Player.Life.IsDead+" ringsPreserved="+(Stage.Instance.Data.RingCount>=rings)+" ringDelta="+(Stage.Instance.Data.RingCount-rings)+" damageState="+damaged);Next();return;}
 if(phase==4){if(music&&music.volume>0&&music.volume<.69f)faded=true;if(Time.time-start<12)return;Log("GOAL after moving encounter fade="+faded+" musicStopped="+!music.isPlaying+" activePolice="+Object.FindObjectsByType<RadicalHighTrafficAgent>().Length+" activeAir="+Object.FindObjectsByType<RadicalHighAirEncounter>().Length+" activeHazards="+Object.FindObjectsByType<RadicalHighArcadeHazard>().Length+" alive="+!d.Player.Life.IsDead);ScreenCapture.CaptureScreenshot(Folder+"/final-results.png");start=Time.time;phase=3;return;}
 if(phase==3){if(Time.time-start<1)return;Log("END");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
 static void Next(){if(++index<sectors.Length){Place();return;}if(File.Exists(Folder+"/goal-end.request")){File.Delete(Folder+"/goal-end.request");music=Object.FindObjectsByType<AudioSource>().First(a=>a.clip&&a.clip.name.Contains("Fusion Remix"));int si=d.roads.Nearest(d.Player.Rigidbody.position,out float along,out _);d.Traffic.First(c=>c.police).Activate(d.roads,d.Player,si,Mathf.Max(0,along-18),2);var goal=Object.FindAnyObjectByType<SurgeEngine.Source.Code.Gameplay.CommonObjects.GoalRing.GoalRing>();goal.OnEnter(d.Player.Model.Collision,d.Player);start=Time.time;phase=4;return;}start=Time.time;phase=3;}
}





