using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;

[InitializeOnLoad]
public static class ProbarDerriboSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/Informes/";const string Request="Temp/SilverIntegrationRequests/knockdown.request";
 static Rigidbody heldBody;static RigidbodyConstraints oldConstraints;static bool homing,active,paused,captureRequested;static float begin,next;
 static ProbarDerriboSilver(){EditorApplication.update+=Tick;}
 static void Tick(){
  const string resume="Temp/SilverIntegrationRequests/resume.request",stop="Temp/SilverIntegrationRequests/stop.request";
  if(File.Exists(stop)){try{File.Delete(stop);}catch(IOException){return;}if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();return;}
  if(File.Exists(resume)){try{File.Delete(resume);}catch(IOException){return;}EditorApplication.isPaused=false;}
  if(!EditorApplication.isPlaying){active=false;if(File.Exists(Request)&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path=="Assets/Source/Scenes/Stages/jefe.unity"&&!SceneManager.GetActiveScene().isDirty)EditorApplication.EnterPlaymode();return;}
  if(captureRequested&&!paused&&File.Exists(Root+"Silver_derribado_Game.png")){paused=true;EditorApplication.isPaused=true;}
  var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var player=SilverChaseBattle.GameplayPlayer();if(!boss||!player)return;
  if(File.Exists(Request)&&Time.timeSinceLevelLoad>5){homing=File.ReadAllText(Request).Trim()=="homing";try{File.Delete(Request);}catch(IOException){return;}heldBody=player.Rigidbody;oldConstraints=heldBody.constraints;heldBody.linearVelocity=Vector3.zero;if(!homing)heldBody.constraints=RigidbodyConstraints.FreezeAll;boss.transform.position=player.transform.position+player.transform.forward*2+player.transform.right*2+Vector3.up*2.5f;typeof(SilverChaseBattle).GetMethod("Change",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(boss,new object[]{SilverChaseBattle.BattleState.Vulnerable});if(homing){player.Rigidbody.position+=Vector3.up*2;player.StateMachine.SetState<FStateHoming>(true);player.StateMachine.GetState<FStateHoming>().SetTarget(boss.GetComponentInChildren<HomingTarget>());}else boss.TakeDamage(player);active=true;paused=false;captureRequested=false;begin=Time.time;next=0;if(File.Exists(Root+"Silver_derribado_Game.png"))File.Delete(Root+"Silver_derribado_Game.png");File.WriteAllText(Root+"Silver_derribo_PlayMode.txt","Prepared vulnerable encounter; request homing executes original FStateHoming and target. Other mode calls damage directly. Player constraints held temporarily after impact for capture; restored after seven seconds.\n");}
  if(active&&homing&&boss.State==SilverChaseBattle.BattleState.Hit)heldBody.constraints=RigidbodyConstraints.FreezeAll;if(!active||Time.time-begin<next)return;float elapsed=Time.time-begin;next=elapsed+.2f;
  if(next==0)foreach(var actor in UnityEngine.Object.FindObjectsByType<CharacterBase>(FindObjectsSortMode.None))File.AppendAllText(Root+"Silver_derribo_PlayMode.txt",$"actor={actor.name}; scene={actor.gameObject.scene.path}; position={actor.transform.position}; camera={Camera.main?.transform.position}\n");float minY=float.PositiveInfinity;var mesh=new Mesh();foreach(var r in boss.GetComponentsInChildren<SkinnedMeshRenderer>()){r.BakeMesh(mesh,true);foreach(var v in mesh.vertices)minY=Mathf.Min(minY,r.transform.TransformPoint(v).y);}UnityEngine.Object.DestroyImmediate(mesh);
  File.AppendAllText(Root+"Silver_derribo_PlayMode.txt",$"t={elapsed:F3}; state={boss.State}; hp={boss.RemainingHits}; sonicState={player.StateMachine.CurrentState.GetType().Name}; grounded={boss.GroundedAfterHit}; player={player.transform.position}; camera={Camera.main?.transform.position}; rootY={boss.transform.position.y:F4}; visualMinY={minY:F4}; auraObjects={boss.transform.Find("Telekinesis aura")!=null}\n");
  if(elapsed>1.5f&&!captureRequested){captureRequested=true;foreach(var rend in boss.GetComponentsInChildren<SkinnedMeshRenderer>())File.AppendAllText(Root+"Silver_derribo_PlayMode.txt",$"renderer={rend.name}; enabled={rend.enabled}; bounds={rend.bounds}; localBounds={rend.localBounds}; bodyPos={boss.body.transform.position}; scale={rend.transform.lossyScale}\n");ScreenCapture.CaptureScreenshot(Path.GetFullPath(Root+"Silver_derribado_Game.png"));}
  if(elapsed>7){active=false;if(heldBody)heldBody.constraints=oldConstraints;}
 }
}







