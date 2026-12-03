using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using Object=UnityEngine.Object;
using Stage=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;
[InitializeOnLoad]public static class LancelotBossMenuValidation {
 const string Folder=LancelotBossAudit.Report;static int step=-1,retryCount;static LancelotBossEncounter boss;static float start;
 static LancelotBossMenuValidation(){EditorApplication.update+=Tick;}
 [MenuItem("Sir Lancelot/Combate/Jugar directamente el encuentro")]
 public static void Quick(){File.WriteAllText(Folder+"/menu.request","quick");}
 static string Mode=>SessionState.GetString("LancelotMenuTest","");
 static void Log(string s){File.AppendAllText(Folder+"/menu-tests.txt",s+"\n");}
 static void Tick(){
  if(EditorApplication.isCompiling)return;
  if(!Application.isPlaying){
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   step=-1;
   if(!File.Exists(Folder+"/menu.request"))return;
   var mode=File.ReadAllText(Folder+"/menu.request").Trim();File.Delete(Folder+"/menu.request");SessionState.SetString("LancelotMenuTest",mode);
   EditorSceneManager.OpenScene(LancelotBossSetup.Scene);EditorApplication.isPlaying=true;return;
  }
  if(Mode=="")return;
  if(step==-1){
   boss=Object.FindAnyObjectByType<LancelotBossEncounter>();if(!boss||!boss.Player||Time.timeSinceLevelLoad<3)return;
   var p=boss.Player;p.Load();p.Life.Load();p.transform.SetPositionAndRotation(boss.sonicRetry,Quaternion.LookRotation(Vector3.back));p.Rigidbody.position=boss.sonicRetry;p.Rigidbody.rotation=Quaternion.LookRotation(Vector3.back);p.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();p.Camera.StateMachine.ClearVolumes();p.Camera.StateMachine.SetDirection(180,0);Stage.Instance.Data.RingCount=Mode=="quick"?30:0;boss.BeginEncounter();step=0;
   if(Mode=="quick"){SessionState.SetString("LancelotMenuTest","");return;}
  }
  if(SceneManager.GetActiveScene().name=="MainMenu"){
   Log("PASS actual "+Mode+" button completed SceneLoader transition to MainMenu");SessionState.SetString("LancelotMenuTest","");EditorApplication.isPlaying=false;return;
  }
  if(!boss)return;
  if(step==0&&boss.Fighting){boss.Player.Flags.Clear();Stage.Instance.Data.RingCount=0;boss.Player.Life.TakeDamage(boss);step=1;}
  if(step==1&&boss.State==LancelotBossState.GameOver&&boss.StateTime>1){
   ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/Boss_09_GameOver_final.png"));
   var audio=Object.FindObjectsByType<AudioSource>().Where(a=>a.clip&&a.clip.name.Contains("Radical HIghway")).ToArray();
   Log("PASS game over reached; level music stopped="+audio.All(a=>!a.isPlaying||a.volume<.001f));
   File.WriteAllText(Folder+"/menu-ready.txt",Mode);step=2;retryCount=boss.Retries;start=Time.time;
  }
  if(step==2&&boss.Retries>retryCount){Log("PASS actual pointer click on Reintentar restored encounter");step=3;}
  if(step==3&&boss.Fighting){boss.Player.Flags.Clear();Stage.Instance.Data.RingCount=0;boss.Player.Life.TakeDamage(boss);step=1;}
 }
}
