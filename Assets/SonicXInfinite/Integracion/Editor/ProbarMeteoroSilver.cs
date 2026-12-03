using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;

[InitializeOnLoad]
public static class ProbarMeteoroSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/Informes/";const string Request="Temp/SilverIntegrationRequests/meteor_test.request";static bool active;static double capture;
 static ProbarMeteoroSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(!EditorApplication.isPlaying){active=false;return;}
  var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();if(!boss||!player)return;
  if(File.Exists(Request)){
   if(Time.timeSinceLevelLoad<1)return;
   try{File.Delete(Request);}catch(IOException){return;}
   var change=typeof(SilverChaseBattle).GetMethod("Change",BindingFlags.NonPublic|BindingFlags.Instance);while(boss.RemainingHits>1){change.Invoke(boss,new object[]{SilverChaseBattle.BattleState.Vulnerable});boss.TakeDamage(player);}change.Invoke(boss,new object[]{SilverChaseBattle.BattleState.Telegraph});active=true;capture=EditorApplication.timeSinceStartup+2.3;
   File.WriteAllText(Root+"Silver_meteoro_PlayMode.txt","Arranged last-hit phase through reflection, original player unchanged. Visual sample at ~0.8 seconds after warning.\n");
  }
  if(!active||EditorApplication.timeSinceStartup<capture)return;active=false;
  var formations=UnityEngine.Object.FindObjectsByType<SilverAnimatedFormation>(FindObjectsSortMode.None);var log="state="+boss.State+"; HP="+boss.RemainingHits+"; formations="+formations.Length+"\n";
  foreach(var formation in formations){bool finite=true;var mesh=new Mesh();foreach(var renderer in formation.GetComponentsInChildren<SkinnedMeshRenderer>()){renderer.BakeMesh(mesh);foreach(var v in mesh.vertices)if(float.IsNaN(v.x)||float.IsNaN(v.y)||float.IsNaN(v.z)||float.IsInfinity(v.x)||float.IsInfinity(v.y)||float.IsInfinity(v.z))finite=false;log+="renderer="+renderer.name+"; bounds="+renderer.bounds+"; finite="+finite+"\n";}UnityEngine.Object.DestroyImmediate(mesh);}
  File.AppendAllText(Root+"Silver_meteoro_PlayMode.txt",log);EditorApplication.isPaused=true;
 }
}
