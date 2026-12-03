using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;

[InitializeOnLoad]
public static class ProbarSilverJefe
{
 const string Root="Assets/SonicXInfinite/Integracion/Informes/";
 static double next;static double until;static bool running;
 static ProbarSilverJefe(){EditorApplication.update+=Tick;}
 static void Tick(){
  if(!EditorApplication.isPlaying){running=false;return;}
  if(File.Exists("Temp/SilverIntegrationRequests/probar_jefe.request")){File.Delete("Temp/SilverIntegrationRequests/probar_jefe.request");running=true;next=0;until=EditorApplication.timeSinceStartup+65;File.WriteAllText(Root+"Jefe_PlayMode.txt","Live observation, no automatic hits or player modifications.\n");}
  if(!running||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+3;
  var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var sonic=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();
  if(boss&&sonic){var render=boss.GetComponentInChildren<SkinnedMeshRenderer>();File.AppendAllText(Root+"Jefe_PlayMode.txt",$"t={Time.time:F2}; state={boss.State}; HP={boss.RemainingHits}; attacks={boss.CompletedAttacks}; boss={boss.transform.position}; Sonic={sonic.transform.position}; dead={sonic.Life.IsDead}; modelBounds={(render?render.bounds.size:Vector3.zero)}; projectiles={UnityEngine.Object.FindObjectsByType<SilverTelekineticProjectile>(FindObjectsSortMode.None).Length}\n");}
  foreach(var lava in UnityEngine.Object.FindObjectsByType<LavaSurfaceMotion>(FindObjectsSortMode.None)){var block=new MaterialPropertyBlock();lava.GetComponent<Renderer>().GetPropertyBlock(block,0);File.AppendAllText(Root+"Jefe_PlayMode.txt","lavaST="+block.GetVector("_BaseColorMap_ST")+"\n");}
  if(EditorApplication.timeSinceStartup>until)running=false;
 }
}

