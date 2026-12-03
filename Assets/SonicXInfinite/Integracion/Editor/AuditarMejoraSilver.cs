using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
[InitializeOnLoad] public static class AuditarMejoraSilver {
 const string R="Assets/SonicXInfinite/Integracion/Informes/";const string Q="Temp/SilverIntegrationRequests/mejora_test.request";static bool active;static double began,next;static int frame;static float[] captures={1,4,7,10,16,25,40,60};
 static AuditarMejoraSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(!EditorApplication.isPlaying){active=false;return;}if(File.Exists(Q)){File.Delete(Q);active=true;began=EditorApplication.timeSinceStartup;next=began;frame=0;File.WriteAllText(R+"Mejora_PlayMode.txt","Automatic observation of real running scene. No teleport or direct damage.\n");}if(!active||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.5;
  try{var b=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var p=SilverChaseBattle.GameplayPlayer();if(!b||!p)return;p.StateMachine.GetState(out FBoost boost);var a=b.GetComponent<SilverPowerAudio>();float t=(float)(EditorApplication.timeSinceStartup-began);var c=Camera.allCameras.FirstOrDefault(c=>c.enabled&&c.cameraType==CameraType.Game);
   File.AppendAllText(R+"Mejora_PlayMode.txt",$"t={t:F2}; state={b.State}; intro={b.PresentationActive}; completed={b.presentation?.Completed}; boost={boost?.BoostEnergy:F2}/{boost?.MaxBoostEnergy:F2}; input={p.Input.PlayerInput.inputIsActive}; player={p.transform.position}; velocity={p.Rigidbody.linearVelocity.magnitude:F2}; dead={p.Life.IsDead}; HP={b.RemainingHits}; rings={Stage.Instance?.Data.RingCount}; camera={c?.name}; sfx={a?.CuesPlayed}; particles={UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Count(x=>x.isPlaying)}\n");
   if(frame<captures.Length&&t>=captures[frame]){ScreenCapture.CaptureScreenshot(R+"Mejora_Game_"+captures[frame]+"s.png");frame++;}if(t>65)active=false;
  }catch(Exception e){File.AppendAllText(R+"Mejora_PlayMode.txt",e+"\n");active=false;}
 }
}
