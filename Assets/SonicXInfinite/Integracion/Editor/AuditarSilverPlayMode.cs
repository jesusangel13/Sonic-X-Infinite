using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class AuditarSilverPlayMode
{
 const string Root="Assets/SonicXInfinite/Integracion/Informes/";
 static AuditarSilverPlayMode(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||EditorApplication.isCompiling||!File.Exists(Root+"auditar_silver.request"))return;
  var player=UnityEngine.Object.FindAnyObjectByType<AnimationStudyPlayer>();
  if(!player||!player.target||player.clips.Length!=44)return;
  File.Delete(Root+"auditar_silver.request");
  var log=new StringBuilder("PLAY MODE: 5 samples per action; finite vertices and bounds only. Does not certify animation fidelity or gameplay.\n");
  var mesh=new Mesh();int failures=0;
  try{
   for(int i=0;i<player.clips.Length;i++){
    player.Play(i);bool finite=true;float largest=0;
    for(int sample=0;sample<5;sample++){
     player.Sample(player.clips[i].length*sample/4f);
     foreach(var renderer in player.target.GetComponentsInChildren<SkinnedMeshRenderer>()){
      renderer.BakeMesh(mesh);
      foreach(var v in mesh.vertices)if(float.IsNaN(v.x)||float.IsNaN(v.y)||float.IsNaN(v.z)||float.IsInfinity(v.x)||float.IsInfinity(v.y)||float.IsInfinity(v.z))finite=false;
      largest=Mathf.Max(largest,mesh.bounds.size.magnitude);
     }
    }
    if(!finite)failures++;
    log.AppendLine($"{player.clips[i].name}; seconds={player.clips[i].length:F4}; fps={player.clips[i].frameRate}; finite={finite}; maxLocalBoundsMagnitude={largest:F4}");
   }
   log.AppendLine("Nonfinite actions="+failures);player.Play(0);
  }catch(Exception e){log.AppendLine(e.ToString());}
  finally{UnityEngine.Object.DestroyImmediate(mesh);File.WriteAllText(Root+"Silver_muestreo_PlayMode.txt",log.ToString());}
 }
}
